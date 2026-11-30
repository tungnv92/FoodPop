using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

namespace FoodPop
{
    // EN: Owns customer queues, order progress and dispatch priority, delegating serving visuals to each lane's independent ServingFood.
    // VI: Quản lý hàng khách, tiến độ order và ưu tiên phục vụ, giao hiển thị phục vụ cho ServingFood độc lập của từng làn.
    [DisallowMultipleComponent]
    public class CustomerManager : MonoBehaviour
    {
        // EN: A dish the AutoComplete booster will finish: its tray, its slot index and the ingredients it still needed (now reserved, in recipe order, base first).
        // VI: Món mà booster AutoComplete sẽ hoàn thành: khay, chỉ số ô và các nguyên liệu nó còn thiếu (đã được giữ chỗ, theo thứ tự công thức, đế trước).
        public sealed class AutoCompleteJob
        {
            public ServingFood serving;
            public int dish;
            public readonly List<FoodType> ingredients = new List<FoodType>();
        }

        // EN: How the waiting row is placed when laid out: Snap = jump to spots, Advance = the head just left so everyone walks one spot forward, Walk = keep positions and walk to spots.
        // VI: Cách đặt hàng chờ khi bố trí: Snap = nhảy ngay vào chỗ, Advance = người đầu vừa rời nên cả hàng đi lên một chỗ, Walk = giữ vị trí và đi tới chỗ.
        private enum QueueMove { Snap, Advance, Walk }

        // EN: The spine character drawn for one customer portrait (same character as the picture).
        // VI: Nhân vật spine ứng với một ảnh khách (cùng nhân vật với ảnh).
        [Serializable]
        private struct PortraitSpine
        {
            [Tooltip("Ảnh khách (char_N trong Art/Sprites/Customers).")]
            public Sprite portrait;
            [Tooltip("SkeletonData của cùng nhân vật (Assets/Spines/Chars/char_N).")]
            public SkeletonDataAsset spine;
        }

        private const string ShipperPortraitName = "char_13";
        // Head height of the portrait, as a fraction of its half height / Độ cao đầu khách theo tỉ lệ nửa chiều cao ảnh.
        private const float HappyEffectHeight = 0.6f;

        // EN: Returns the scene singleton, resolving it once when Awake has not run yet.
        // VI: Trả về singleton trong scene, tìm một lần nếu Awake chưa chạy.
        public static CustomerManager Instance
        {
            get
            {
                if (instance == null)
                    instance = FindFirstObjectByType<CustomerManager>();
                return instance;
            }
        }

        // EN: Counts all loaded customers not yet fully departed from the counter.
        // VI: Đếm mọi khách đã nạp chưa hoàn tất rời quầy.
        public int RemainingCustomers => customerQueue.Count - completedCustomers;

        // EN: True after one customer's complete order has been delivered in the current level.
        // VI: Đúng sau khi đã giao đủ toàn bộ order của một khách trong màn hiện tại.
        public bool HasCompletedOrder { get; private set; }

        // EN: Announces a valid customer ready to order, using its zero-based queue position.
        // VI: Báo khách hợp lệ sẵn sàng gọi món, dùng vị trí hàng chờ bắt đầu từ không.
        public event System.Action<int, OrderView> CustomerArrived;

        public bool BoosterPaused { get; set; }

        // EN: True as soon as the last customer of the level has received every dish (before the happy animation and walk-out).
        // VI: True ngay khi khách cuối của level nhận đủ mọi món (trước animation vui và lúc đi ra).
        public bool AllServed { get; private set; }

        // EN: True once every customer of the level has walked out of the camera view (or immediately for a level without customers).
        // VI: True khi mọi khách của level đã đi ra khỏi khung camera (hoặc ngay lập tức với level không có khách).
        public bool AllCustomersGone { get; private set; }

        // EN: True while a timed customer (Boss, Shipper) is still ordering with no serving time left.
        // VI: Đúng khi có khách tính giờ (Boss, Shipper) vẫn đang chờ món mà đã hết thời gian phục vụ.
        public bool ServeTimeExpired
        {
            get
            {
                foreach (Lane lane in lanes)
                    if (IsServeTimeExpired(lane))
                        return true;
                return false;
            }
        }

        public event Action<int> RemainingCustomersChanged;

        [Header("Tham chiếu")]
        [Tooltip("Băng chuyền chứa các slot món.")]
        [SerializeField] private ConveyorChefMovement conveyor;
        [Tooltip("Làn trái (phần tử 0) và làn phải (phần tử 1).")]
        [SerializeField] private Lane[] lanes = new Lane[2];
        [Tooltip("Bật: khách Shipper được phục vụ một mình, đứng giữa màn hình với một khay phục vụ. Tắt: Shipper phục vụ bình thường theo lượt như khách khác.")]
        [SerializeField] private bool OnlyServeOneShipper = true;
        [Tooltip("Mẫu khách chờ đặt sẵn trong scene (ẩn), gồm sprite và spine con; nhân bản cho khách trong hàng chờ và khách đang bước lên quầy.")]
        [SerializeField] private SpriteRenderer waitingFigureTemplate;
        [Tooltip("Spine theo từng ảnh khách: khách Normal và Shipper được ảnh nào thì hiện spine của nhân vật đó; ảnh không có trong danh sách thì hiện ảnh tĩnh.")]
        [SerializeField] private PortraitSpine[] portraitSpines = new PortraitSpine[0];

        [Header("Phục vụ")]
        [Tooltip("Thời gian (giây) món phải nằm trên đĩa sau khi đáp xuống rồi mới được bay vào order.")]
        [SerializeField, Min(0f)] private float serveDelayAfterLanding = 0.2f;

        private static CustomerManager instance;

        private long arrivalCounter;
        private List<CustomerOrder> customerQueue = new List<CustomerOrder>();
        private int nextCustomer;
        private int completedCustomers;
        private int servedCustomers;
        private int goneCustomers;
        private Lane waitingLane;
        private Coroutine queueWalk;
        // EN: Portrait picked for each customer in the shared queue (index = queue position), so the same customer keeps one look.
        // VI: Ảnh đã chọn cho từng khách trong hàng chung (chỉ số = vị trí hàng), để một khách luôn giữ một ảnh.
        private readonly Dictionary<int, Sprite> portraitByCustomer = new Dictionary<int, Sprite>();
        private readonly Dictionary<Transform, Vector3> cardHomes = new Dictionary<Transform, Vector3>();
        private readonly Dictionary<Transform, Vector3> servingHomes = new Dictionary<Transform, Vector3>();
        private bool seatHomesCaptured;
        private float shipperCardGap;
        private readonly List<Sprite> portraitBag = new List<Sprite>();
        private Sprite lastRandomPortrait;
        // EN: Spine body created for each portrait renderer (counter customer, walker, waiting figures), reused across customers.
        // VI: Thân spine đã tạo cho từng renderer ảnh khách (khách ở quầy, khách đang bước lên, khách chờ), dùng lại cho nhiều khách.
        private readonly Dictionary<SpriteRenderer, CustomerSpine> spines = new Dictionary<SpriteRenderer, CustomerSpine>();

        // EN: Registers the singleton and removes a duplicate component.
        // VI: Đăng ký singleton và bỏ component trùng.
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("[CustomerManager] Scene đã có CustomerManager; bỏ component trùng.", this);
                Destroy(this);
                return;
            }
            instance = this;
        }

#if UNITY_EDITOR
        // EN: Links missing per-lane serving components left to right only when the scene contains exactly two trays.
        // VI: Gán component phục vụ còn thiếu theo thứ tự trái sang phải chỉ khi scene có đúng hai khay.
        private void OnValidate()
        {
            if (Application.isPlaying || lanes == null || lanes.Length < 2 ||
                (lanes[0]?.servingFood != null && lanes[1]?.servingFood != null))
                return;
            ServingFood[] services = FindObjectsByType<ServingFood>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (services.Length != 2)
                return;
            Array.Sort(services, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            for (int side = 0; side < 2; side++)
                if (lanes[side] != null && lanes[side].servingFood == null)
                    lanes[side].servingFood = services[side];
        }
#endif

        // EN: Ticks serve timers and Normal customers' patience, then sends prepared food from any belt slot straight to a matching order (no exit segment), unless collection has temporarily paused new serving flights.
        // VI: Đếm thời gian phục vụ và độ kiên nhẫn của khách Normal, rồi gửi food đã sơ chế ở bất kỳ slot nào trên băng thẳng tới order phù hợp (không còn đoạn ra món), trừ khi lượt thu đang tạm dừng chuyến phục vụ mới.
        private void Update()
        {
            TickServeTimers();
            TickPatience();
            if (BoosterPaused || conveyor == null)
                return;
            foreach (ConveyorSlot slot in conveyor.Slots)
                TryServeFromSlot(slot);
        }

        // EN: Releases the registered manager and cancels its serving orders without letting duplicate components reset active trays.
        // VI: Giải phóng manager đã đăng ký và hủy order phục vụ, không để component trùng đặt lại các khay đang hoạt động.
        private void OnDestroy()
        {
            if (instance != this)
                return;
            foreach (Lane lane in lanes)
                ResetServing(lane);
            instance = null;
        }

        // EN: Resets customer progress and the completed-order/all-served flags, prewarms the bounded waiting-figure pool, reserves the first customers and publishes the remaining count; a level without customers counts as served at once.
        // VI: Đặt lại tiến độ, cờ hoàn thành order và cờ phục vụ xong, tạo sẵn pool hình khách chờ có giới hạn, lấy khách đầu hàng chung và báo số khách còn lại; level không có khách được tính là phục vụ xong ngay.
        public void LoadCustomers(LevelConfig config)
        {
            if (config == null) return;
            StopAllCoroutines();
            customerQueue = config.GetCustomerQueue();
            nextCustomer = 0;
            completedCustomers = 0;
            servedCustomers = 0;
            goneCustomers = 0;
            HasCompletedOrder = false;
            arrivalCounter = 0;
            waitingLane = null;
            AllServed = false;
            AllCustomersGone = false;
            portraitByCustomer.Clear();
            portraitBag.Clear();
            lastRandomPortrait = null;
            foreach (Lane lane in lanes)
            {
                if (lane == null) continue;
                lane.queue = new List<CustomerOrder>();
                lane.queueIndex = 0;
                lane.ordering = false;
                ResetServing(lane);
                StopServeTimer(lane);
                lane.dishes.Clear();
                CaptureQueueSpots(lane);
                if (waitingLane == null) waitingLane = lane;
                foreach (SpriteRenderer figure in lane.figures) figure.gameObject.SetActive(false);
                if (lane.walker != null) lane.walker.gameObject.SetActive(false);
                if (lane.leaver != null) lane.leaver.gameObject.SetActive(false);
                if (lane.customer != null) lane.customer.SetVisible(false);
            }
            foreach (Lane lane in lanes)
                if (lane != null && AssignNextCustomer(lane)) StartCoroutine(BringNextCustomer(lane));
            if (waitingLane != null)
            {
                EnsureFigures(waitingLane, QueuePoolSize);
                LayoutWaitingQueue(waitingLane, QueueMove.Snap);
            }
            if (customerQueue.Count == 0)
            {
                AllServed = true;
                AllCustomersGone = true;
            }
            RemainingCustomersChanged?.Invoke(RemainingCustomers);
        }

        // EN: True when some ordering customer has a dish that can take this ingredient right now (ingredients already flying are counted).
        // VI: True khi có khách đang order có món nhận được nguyên liệu này ngay lúc này (đã tính nguyên liệu đang bay tới).
        public bool TryFindCustomer(FoodType type) => TryFindCustomer(type, out _, out _, out _);

        // EN: Reserve one currently acceptable portion before a capacity-limited pick leaves the board, first moving a waiting dish onto a slot that already holds its base when needed.
        // VI: Giữ một phần hiện có thể nhận trước khi lượt lấy thiếu sức chứa rời board, trước đó chuyển món đang chờ sang ô đã có đế của nó khi cần.
        public bool TryReserveDirectServe(FoodType type, out DirectServeReservation reservation)
        {
            reservation = null;
            if (!TryFindCustomer(type, out Lane lane, out int dish, out int retarget)) return false;
            if (retarget >= 0) RetargetSlot(lane, dish, retarget);
            reservation = new DirectServeReservation(lane, dish, type);
            return true;
        }

        // EN: True when some ordering customer has a dish the AutoComplete booster can finish right now.
        // VI: True khi có khách đang order có món mà booster AutoComplete hoàn thành được ngay lúc này.
        public bool HasAutoCompleteTarget() => FindAutoCompleteDish(out _, out _);

        // EN: Picks the dish missing the most ingredients among every ordering customer (ties: earlier customer, then earlier dish on the card), skipping dishes with an ingredient still flying in or already assembling. Reserves all of its missing ingredients (exact quantities, so duplicate recipe ingredients already delivered are not sent again) so the belt no longer serves them, and returns them in recipe order.
        // VI: Chọn món còn thiếu nhiều nguyên liệu nhất trong mọi khách đang order (bằng nhau thì khách đến sớm hơn, rồi món đứng trước trên thẻ), bỏ qua món đang có nguyên liệu bay tới hoặc đang ghép. Giữ chỗ mọi nguyên liệu còn thiếu (đúng số lượng, nên nguyên liệu trùng đã giao không bị gửi lại) để băng chuyền không gửi tới nữa, và trả về chúng theo thứ tự công thức.
        public bool TryReserveAutoComplete(out AutoCompleteJob job)
        {
            job = null;
            if (!FindAutoCompleteDish(out Lane lane, out int dish))
                return false;
            DishProgress progress = lane.dishes[dish];
            job = new AutoCompleteJob { serving = lane.servingFood, dish = dish };
            progress.CollectMissing(job.ingredients);
            foreach (FoodType ingredient in job.ingredients)
                progress.Reserve(ingredient);
            return job.ingredients.Count > 0;
        }

        // EN: Adds thirty seconds only to expired customers and passes the new remaining/total seconds to restore their normal fills.
        // VI: Chỉ cộng ba mươi giây cho khách hết giờ và truyền số giây còn lại/tổng mới để khôi phục phần màu bình thường.
        public void ResetExpiredServeTimers()
        {
            foreach (Lane lane in lanes)
            {
                if (!IsServeTimeExpired(lane))
                    continue;
                lane.serveTimeLeft += 30f;
                lane.serveTimeTotal = lane.serveTimeLeft;
                CustomerTimerBar bar = GetTimerBar(lane);
                if (bar != null)
                    bar.SetProgress(lane.serveTimeLeft, lane.serveTimeTotal);
            }
        }

        // EN: Defers deadlock checks while assigned customers move, receive ingredients or finish assembling dishes.
        // VI: Hoãn kiểm tra bế tắc khi khách đã phân chỗ đang di chuyển, nhận nguyên liệu hoặc ghép món.
        public bool HasPendingService()
        {
            foreach (Lane lane in lanes)
            {
                if (lane == null) continue;
                if (!lane.ordering && lane.queue != null && lane.queueIndex < lane.queue.Count)
                    return true;
                foreach (DishProgress dish in lane.dishes)
                    if (dish.incoming > 0 || (!dish.assembled && dish.missing.Count == 0))
                        return true;
            }
            return false;
        }

        // EN: Fills result with the ingredients still needed (exact quantities), in serving priority: customers by arrival (earliest first), their dishes in card order (mapped to the tray slot serving each), each dish's base first and then its other missing ingredients in recipe order. When excludeConveyor is true (default), ingredients already on the conveyor (or landing on it) are taken out, earliest need first; the chef passes false to rank the food already on the belt.
        // VI: Điền vào result các nguyên liệu còn cần, theo thứ tự ưu tiên phục vụ (đúng số lượng): khách theo thứ tự đến (sớm nhất trước), món theo thứ tự trên thẻ (quy về ô khay đang phục vụ món đó), mỗi món đế trước rồi tới các nguyên liệu còn thiếu theo công thức. Khi excludeConveyor là true (mặc định), nguyên liệu đã có (hoặc đang đáp xuống) trên băng chuyền được trừ đi, trừ vào nhu cầu sớm nhất trước; đầu bếp truyền false để xếp hạng chính các món đang nằm trên băng.
        public void GetNeededIngredients(List<FoodType> result, bool excludeConveyor = true)
        {
            result.Clear();
            List<Lane> ordered = new List<Lane>();
            foreach (Lane lane in lanes)
                if (lane != null && lane.ordering)
                    ordered.Add(lane);
            ordered.Sort((a, b) => a.arrivalStamp.CompareTo(b.arrivalStamp));
            foreach (Lane lane in ordered)
            {
                for (int card = 0; card < lane.dishes.Count; card++)
                {
                    DishProgress dish = lane.dishes[lane.servingFood != null ? lane.servingFood.SlotOfCardDish(card) : card];
                    if (!dish.assembled)
                        dish.CollectMissing(result);
                }
            }
            if (!excludeConveyor || conveyor == null)
                return;
            IReadOnlyList<ConveyorSlot> slots = conveyor.Slots;
            for (int i = 0; i < slots.Count; i++)
            {
                ConveyorSlot slot = slots[i];
                if (slot == null || slot.food == null || (slot.isEmpty && !slot.IsFoodArriving))
                    continue;
                result.Remove(slot.food.foodType);
            }
        }

        // EN: Shared gameplay tuning from the IngameConfig singleton (Resources asset); no per-component reference.
        // VI: Thông số màn chơi dùng chung lấy từ singleton IngameConfig (asset trong Resources); không cần tham chiếu riêng trên component.
        private IngameConfig Config => IngameConfig.Instance;

        // EN: Waiting figures kept in the pool: the visible queue spots plus one off-screen spot used when the row walks forward.
        // VI: Số hình khách chờ trong pool: các chỗ chờ nhìn thấy cộng một chỗ ngoài màn hình dùng khi cả hàng đi lên.
        private int QueuePoolSize => Config.customers.maxVisibleWaiting + 1;

        // EN: True when the lane's timed customer is still waiting with no time left.
        // VI: Đúng khi khách tính giờ của làn vẫn đang chờ món mà đã hết giờ.
        private static bool IsServeTimeExpired(Lane lane)
        {
            return lane != null && lane.ordering && lane.serveTimeTotal > 0f && lane.serveTimeLeft <= 0f;
        }

        // EN: Counts down in game time and passes remaining/total seconds so bars select their final-five-second fills accurately.
        // VI: Đếm ngược theo thời gian game và truyền số giây còn lại/tổng để thanh chọn đúng phần màu trong năm giây cuối.
        private void TickServeTimers()
        {
            foreach (Lane lane in lanes)
            {
                if (lane == null || !lane.ordering || lane.serveTimeTotal <= 0f)
                    continue;
                lane.serveTimeLeft = Mathf.Max(0f, lane.serveTimeLeft - Time.deltaTime);
                CustomerTimerBar bar = GetTimerBar(lane);
                if (bar != null)
                    bar.SetProgress(lane.serveTimeLeft, lane.serveTimeTotal);
            }
        }

        // EN: Counts time since arrival or the last ingredient and plays angry after the lane's sampled patience threshold.
        // VI: Đếm thời gian từ lúc tới quầy hoặc nhận nguyên liệu gần nhất và phát giận sau ngưỡng kiên nhẫn đã chọn của làn.
        private void TickPatience()
        {
            foreach (Lane lane in lanes)
            {
                if (lane == null || !lane.ordering || lane.customer == null || !spines.TryGetValue(lane.customer.Portrait, out CustomerSpine spine) || !spine.gameObject.activeSelf)
                    continue;
                lane.waitTime += Time.deltaTime;
                if (lane.waitTime >= lane.angryAfter)
                    spine.Play(Config.customers.angryAnimation, true);
            }
        }

        // EN: Selects the earliest eligible customer (moving a waiting dish onto a slot that already holds its base when needed), reserves its recipe ingredient and delegates the flight to that lane's serving component; food that landed less than serveDelayAfterLanding seconds ago waits.
        // VI: Chọn khách phù hợp đến sớm nhất (chuyển món đang chờ sang ô đã có đế của nó khi cần), giữ chỗ nguyên liệu trong công thức và giao chuyến bay cho component phục vụ của làn; món đáp chưa đủ serveDelayAfterLanding giây thì chờ.
        private void TryServeFromSlot(ConveyorSlot slot)
        {
            if (slot == null || slot.isEmpty || slot.IsFoodArriving || slot.food == null || !slot.food.IsPrepared)
                return;
            if (Time.time - slot.LandedTime < serveDelayAfterLanding)
                return;
            if (!TryFindCustomer(slot.food.foodType, out Lane lane, out int dish, out int retarget))
                return;
            if (retarget >= 0)
                RetargetSlot(lane, dish, retarget);
            FoodType type = slot.food.foodType;
            DishProgress progress = lane.dishes[dish];
            progress.Reserve(type);
            if (!lane.servingFood.LaunchServe(slot, dish))
                progress.CancelReservation(type);
        }

        // EN: Resets only the serving component assigned to this customer lane.
        // VI: Chỉ đặt lại component phục vụ được gán cho làn khách này.
        private void ResetServing(Lane lane)
        {
            if (lane != null && lane.servingFood != null)
                lane.servingFood.ResetOrder();
        }

        // EN: Ends the lane's countdown and hides its bar (customer served or level reset).
        // VI: Dừng đếm ngược của làn và ẩn thanh (khách đã đủ món hoặc nạp lại màn).
        private void StopServeTimer(Lane lane)
        {
            lane.serveTimeTotal = 0f;
            lane.serveTimeLeft = 0f;
            CustomerTimerBar bar = GetTimerBar(lane);
            if (bar != null)
                bar.Hide();
        }

        // EN: Remembers the queue spots from the waiting figures placed in the scene (nearest first) and the step between them, used to place any number of waiting customers.
        // VI: Ghi nhớ các vị trí hàng chờ từ khách đứng chờ đặt sẵn trong scene (gần quầy trước) và khoảng cách giữa chúng, dùng để xếp bao nhiêu khách chờ cũng được.
        private void CaptureQueueSpots(Lane lane)
        {
            if (lane.queueCaptured)
                return;
            lane.queueCaptured = true;
            foreach (SpriteRenderer figure in lane.waitingFigures)
            {
                if (figure == null)
                    continue;
                lane.figures.Add(figure);
                lane.spots.Add(figure.transform.position);
            }
            Vector3 counter = lane.customer != null && lane.customer.Portrait != null ? lane.customer.Portrait.transform.position : Vector3.zero;
            lane.queueOrigin = counter;
            if (lane.spots.Count >= 2)
                lane.spotStep = lane.spots[lane.spots.Count - 1] - lane.spots[lane.spots.Count - 2];
            else if (lane.spots.Count == 1)
                lane.spotStep = lane.spots[0] - counter;
            else
                lane.spotStep = new Vector3(lane.slideDirection * Config.customers.queueSpacing.x, Config.customers.queueSpacing.y, 0f);
        }

        // EN: Reserves one shared customer synchronously before arrival animations yield.
        // VI: Giữ một khách trong hàng chung trước khi hoạt cảnh nhường lượt thực thi.
        // EN: A Shipper is served alone: it only takes a seat when every other lane is empty, and no one else sits down while it is being served.
        // VI: Khách Shipper được phục vụ một mình: chỉ vào quầy khi các làn khác đều trống, và không ai khác vào quầy khi Shipper đang được phục vụ.
        private bool AssignNextCustomer(Lane lane)
        {
            if (nextCustomer >= customerQueue.Count || IsLaneBusy(lane)) return false;
            if (!OnlyServeOneShipper) { lane.customerNumber = nextCustomer; lane.queue.Add(customerQueue[nextCustomer++]); return true; }
            bool nextIsShipper = IsShipper(customerQueue[nextCustomer]);
            foreach (Lane other in lanes)
            {
                if (other == null || other == lane || !IsLaneBusy(other)) continue;
                if (nextIsShipper || IsShipper(other.queue[other.queueIndex])) return false;
            }
            lane.customerNumber = nextCustomer;
            lane.queue.Add(customerQueue[nextCustomer++]);
            return true;
        }

        // EN: Shows the reserved customer with randomized idle phase and patience, announces a valid order and skips invalid orders.
        // VI: Hiện khách đã lấy với pha đứng yên và ngưỡng kiên nhẫn ngẫu nhiên, thông báo order hợp lệ và bỏ qua order không hợp lệ.
        private IEnumerator BringNextCustomer(Lane lane)
        {
            CustomerOrder customerOrder = lane.queue[lane.queueIndex];
            SetupOrder(lane, customerOrder);
            lane.waitTime = 0f;
            lane.angryAfter = UnityEngine.Random.Range(Config.customers.angryDelay, Config.customers.angryDelayMax);
            if (lane.customer != null) lane.customer.SetCustomerType(customerOrder?.customerType ?? CustomerType.Normal);
            if (lane.customer != null)
            {
                lane.customer.SetPortrait(GetPortrait(waitingLane, lane.customerNumber));
                ApplySeat(lane);
                lane.customer.SnapHome();
                lane.customer.SetVisible(true);
                ShowSpine(lane.customer.Portrait, lane.customerNumber)?.Play(Config.customers.idleAnimation, true, randomStart: true);
            }
            StartServeTimer(lane, customerOrder);
            if (lane.orderView != null)
                lane.orderView.PlayShow();
            LayoutWaitingQueue(waitingLane, QueueMove.Walk);
            yield return null;
            lane.arrivalStamp = ++arrivalCounter;
            if (lane.dishes.Count > 0)
            {
                lane.ordering = true;
                CustomerArrived?.Invoke(lane.customerNumber, lane.orderView);
                yield break;
            }
            Debug.LogWarning($"[CustomerManager] Khách {lane.customerNumber + 1} không có món hợp lệ nào; bỏ qua.", this);
            yield return FinishCustomer(lane);
        }

        // EN: Displays waiting customers as tinted figures/spines. Snap places everyone on their spot; Advance (the head left the queue) restarts each figure one spot back so the row walks forward; Walk keeps current positions. Only the first QueuePoolSize customers get a figure (the rest stay in the logical queue). Figures off their spot then walk there at walkSpeed. Waiting figures sort two below counter customers so the arriving walker (one below) passes between them.
        // VI: Hiện khách chờ bằng hình/spine phủ màu. Snap đặt mọi người đúng chỗ; Advance (người đầu hàng vừa rời đi) đặt mỗi hình lùi một chỗ để cả hàng đi lên; Walk giữ nguyên vị trí hiện tại. Chỉ QueuePoolSize khách đầu có hình (số còn lại vẫn nằm trong hàng logic). Hình chưa đúng chỗ sau đó đi tới chỗ của mình với tốc độ walkSpeed. Khách chờ vẽ thấp hơn khách ở quầy hai bậc để khách đang bước lên (thấp hơn một bậc) đi giữa hai lớp đó.
        private void LayoutWaitingQueue(Lane lane, QueueMove move)
        {
            int shown = Mathf.Min(customerQueue.Count - nextCustomer, QueuePoolSize);
            EnsureFigures(lane, shown);
            SpriteRenderer active = lane.customer != null ? lane.customer.Portrait : null;
            for (int k = 0; k < lane.figures.Count; k++)
            {
                SpriteRenderer figure = lane.figures[k];
                bool used = k < shown;
                bool appeared = used && !figure.gameObject.activeSelf;
                figure.gameObject.SetActive(used);
                if (!used)
                    continue;
                Sprite portrait = GetPortrait(lane, nextCustomer + k);
                if (portrait != null)
                    figure.sprite = portrait;
                figure.color = Config.customers.waitingTint;
                Vector3 target = GetQueueSpot(lane, k);
                if (move == QueueMove.Advance)
                    figure.transform.position = GetQueueSpot(lane, k + 1);
                else if (move == QueueMove.Snap || appeared)
                    figure.transform.position = target;
                if (active != null)
                {
                    SetWorldScale(figure.transform, active.transform.lossyScale * Config.customers.waitingScale);
                    figure.sortingLayerID = active.sortingLayerID;
                    figure.sortingOrder = active.sortingOrder - 2 - k;
                }
                CustomerSpine spine = ShowSpine(figure, nextCustomer + k);
                if (spine == null)
                    continue;
                spine.SetTint(Config.customers.waitingTint);
                if (figure.transform.position == target)
                    spine.Play(Config.customers.idleAnimation, true, randomStart: true);
                else
                    spine.Play(Config.customers.walkAnimation, true);
            }
            if (queueWalk != null)
                StopCoroutine(queueWalk);
            queueWalk = move == QueueMove.Snap ? null : StartCoroutine(WalkQueue(lane));
        }

        // EN: Moves every waiting figure toward its spot at walkSpeed; each one switches back to idle (random phase) when it arrives.
        // VI: Di chuyển mọi khách chờ về chỗ của mình với tốc độ walkSpeed; ai tới nơi thì chuyển lại idle (pha ngẫu nhiên).
        private IEnumerator WalkQueue(Lane lane)
        {
            bool moving = true;
            while (moving)
            {
                moving = false;
                float step = Config.customers.walkSpeed * Time.deltaTime;
                for (int k = 0; k < lane.figures.Count; k++)
                {
                    SpriteRenderer figure = lane.figures[k];
                    if (!figure.gameObject.activeSelf)
                        continue;
                    Vector3 target = GetQueueSpot(lane, k);
                    if (figure.transform.position == target)
                        continue;
                    figure.transform.position = Vector3.MoveTowards(figure.transform.position, target, step);
                    if (figure.transform.position != target)
                        moving = true;
                    else if (FindSpine(figure) is CustomerSpine spine && spine.gameObject.activeSelf)
                        spine.Play(Config.customers.idleAnimation, true, randomStart: true);
                }
                yield return null;
            }
            queueWalk = null;
        }

        // EN: Finds the ordering lane whose customer arrived first and has a tray slot that can take the ingredient (see TryFindDish); retarget is the slot whose dish must first move onto that slot, or -1. Nothing is changed here.
        // VI: Tìm làn đang order có khách đến sớm nhất và có ô khay nhận được nguyên liệu (xem TryFindDish); retarget là ô có món phải chuyển sang ô đó trước, hoặc -1. Hàm này không thay đổi gì.
        private bool TryFindCustomer(FoodType type, out Lane best, out int bestDish, out int retarget)
        {
            best = null;
            bestDish = -1;
            retarget = -1;
            foreach (Lane lane in lanes)
            {
                if (lane == null || !lane.ordering || (best != null && lane.arrivalStamp >= best.arrivalStamp))
                    continue;
                if (!TryFindDish(lane, type, out int dish, out int target))
                    continue;
                best = lane;
                bestDish = dish;
                retarget = target;
            }
            return best != null;
        }

        // EN: Picks the tray slot of one customer for an ingredient, checking dishes in card order: the slot of the earliest card dish that accepts it; otherwise, when a card dish needing it still waits for its base while another slot holds only that same base, the holding slot (retarget = the waiting dish's slot) so the base on the plate serves the dish the player is building.
        // VI: Chọn ô khay của một khách cho nguyên liệu, xét món theo thứ tự trên thẻ: ô của món đứng trước nhất trên thẻ nhận được; nếu không có, khi một món trên thẻ cần nguyên liệu này còn chờ đế trong khi ô khác chỉ đang có đúng loại đế đó, chọn ô đang có đế (retarget = ô của món đang chờ) để đế trên đĩa phục vụ món người chơi đang làm.
        private static bool TryFindDish(Lane lane, FoodType type, out int dish, out int retarget)
        {
            dish = -1;
            retarget = -1;
            ServingFood serving = lane.servingFood;
            if (serving == null)
                return false;
            for (int card = 0; card < lane.dishes.Count; card++)
            {
                int slot = serving.SlotOfCardDish(card);
                if (lane.dishes[slot].CanAccept(type) && serving.CanServe(slot))
                {
                    dish = slot;
                    return true;
                }
            }
            for (int card = 0; card < lane.dishes.Count; card++)
            {
                int target = serving.SlotOfCardDish(card);
                DishProgress wanted = lane.dishes[target];
                if (!wanted.WaitsForBase(type) || !serving.CanServe(target))
                    continue;
                for (int holderCard = 0; holderCard < lane.dishes.Count; holderCard++)
                {
                    int slot = serving.SlotOfCardDish(holderCard);
                    if (slot == target || !lane.dishes[slot].HoldsOnlyBase(wanted.BaseIngredient) || !serving.CanServe(slot))
                        continue;
                    dish = slot;
                    retarget = target;
                    return true;
                }
            }
            return false;
        }

        // EN: Makes the tray slot holding a lone base serve the dish from the target slot instead: the progress records swap places (the base counts for the moved dish) and the serving tray swaps its pictures and card mapping. Plates and their ingredients stay where they are.
        // VI: Cho ô khay đang chỉ có đế phục vụ món của ô đích: hai bản ghi tiến độ đổi chỗ (đế được tính cho món được chuyển) và khay phục vụ đổi hình món cùng ánh xạ sang thẻ. Đĩa và nguyên liệu trên đĩa giữ nguyên chỗ.
        private static void RetargetSlot(Lane lane, int slot, int target)
        {
            DishProgress holder = lane.dishes[slot];
            DishProgress wanted = lane.dishes[target];
            holder.MoveBaseTo(wanted);
            lane.dishes[slot] = wanted;
            lane.dishes[target] = holder;
            lane.servingFood.SwapDishes(slot, target, wanted.BaseIngredient);
        }

        // EN: Finds the AutoComplete target dish (see TryReserveAutoComplete) without reserving anything; dishes are checked in card order (mapped to their tray slots) so ties keep the earlier card dish.
        // VI: Tìm món đích của AutoComplete (xem TryReserveAutoComplete) mà không giữ chỗ gì; xét món theo thứ tự trên thẻ (quy về ô khay tương ứng) để khi bằng nhau vẫn chọn món đứng trước trên thẻ.
        private bool FindAutoCompleteDish(out Lane best, out int bestDish)
        {
            best = null;
            bestDish = -1;
            int bestMissing = 0;
            foreach (Lane lane in lanes)
            {
                if (lane == null || !lane.ordering || lane.servingFood == null)
                    continue;
                for (int card = 0; card < lane.dishes.Count; card++)
                {
                    int d = lane.servingFood.SlotOfCardDish(card);
                    DishProgress progress = lane.dishes[d];
                    int missing = progress.missing.Count;
                    if (progress.assembled || progress.incoming > 0 || missing == 0 || !lane.servingFood.CanServe(d))
                        continue;
                    bool better = missing > bestMissing ||
                                  (missing == bestMissing && best != null && lane != best && lane.arrivalStamp < best.arrivalStamp);
                    if (!better)
                        continue;
                    best = lane;
                    bestDish = d;
                    bestMissing = missing;
                }
            }
            return best != null;
        }
        // EN: The serving-time bar already created on the lane's order card, or null.
        // VI: Thanh thời gian phục vụ đã tạo trên thẻ order của làn, hoặc null.
        private static CustomerTimerBar GetTimerBar(Lane lane)
        {
            if (lane == null || lane.orderView == null)
                return null;
            CustomerTimerBar bar = lane.orderView.TimerBar;
            return bar != null ? bar : null;
        }

        private static bool IsLaneBusy(Lane lane) => lane.queue != null && lane.queueIndex < lane.queue.Count;

        private static bool IsShipper(CustomerOrder order) => order != null && order.customerType == CustomerType.Shipper;

        // EN: Builds the customer's ingredient groups, shows each group's dish prefab (when assigned) and its ingredients on the card.
        // VI: Dựng các nhóm nguyên liệu của khách, hiện prefab món của từng nhóm (nếu có gán) và nguyên liệu trên thẻ.
        private void SetupOrder(Lane lane, CustomerOrder order)
        {
            ResetServing(lane);
            lane.dishes.Clear();
            if (lane.orderView == null)
            {
                Debug.LogWarning("[CustomerManager] Làn chưa gán OrderView; chạy Tools → HotPot → Setup Customers And References.", this);
                return;
            }
            IReadOnlyList<OrderItemView> items = lane.orderView.Items;
            List<IngredientOrder> groups = order != null && order.ingredientOrders != null ? order.ingredientOrders : new List<IngredientOrder>();
            foreach (IngredientOrder group in groups)
            {
                if (!group.IsValid())
                {
                    Debug.LogWarning("[CustomerManager] Bỏ qua nhóm order có nguyên liệu trống hoặc không hợp lệ.", this);
                    continue;
                }
                if (lane.dishes.Count >= Mathf.Min(items.Count, CustomerOrder.MaxDishes))
                {
                    Debug.LogWarning("[CustomerManager] Order vượt số nhóm được hỗ trợ trên thẻ; bỏ các nhóm cuối.", this);
                    break;
                }
                lane.dishes.Add(new DishProgress(group.dish, group.ingredients));
            }
            BeginServing(lane);
            for (int i = 0; i < items.Count; i++)
            {
                OrderItemView item = items[i];
                if (item == null)
                    continue;
                if (i < lane.dishes.Count)
                    item.ShowDish(lane.dishes[i].dish);
                else
                    item.Hide();
            }
            List<IReadOnlyList<FoodType>> cardRecipes = new List<IReadOnlyList<FoodType>>(lane.dishes.Count);
            foreach (DishProgress dish in lane.dishes)
                cardRecipes.Add(dish.recipe);
            lane.orderView.SetRecipes(cardRecipes);
            lane.orderView.Layout(lane.dishes.Count);
        }

        // EN: Returns the portrait for the customer at a queue index (cycling through the lane's portraits), or null when none are set.
        // VI: Trả về ảnh của khách tại vị trí trong hàng (lặp lại danh sách ảnh của làn), hoặc null nếu chưa có ảnh.
        // EN: Shippers always use char_13; everyone else gets a random portrait from all lanes (shuffle bag: no repeat until all are used, never twice in a row).
        // VI: Khách Shipper luôn dùng char_13; khách khác lấy ảnh ngẫu nhiên từ tất cả các làn (túi xáo trộn: không lặp cho tới khi dùng hết, không trùng hai lần liên tiếp).
        private Sprite GetPortrait(Lane lane, int index)
        {
            if (portraitByCustomer.TryGetValue(index, out Sprite cached))
                return cached;
            bool shipper = index >= 0 && index < customerQueue.Count && customerQueue[index] != null && customerQueue[index].customerType == CustomerType.Shipper;
            Sprite picked = shipper ? FindPortrait(ShipperPortraitName) : null;
            if (picked == null)
                picked = DrawRandomPortrait();
            if (picked != null)
                portraitByCustomer[index] = picked;
            return picked;
        }

        // EN: A Shipper (served alone) stands in the middle between all lanes; other customers stand at their own lane.
        // VI: Shipper (phục vụ một mình) đứng ở giữa các làn; khách khác đứng ở làn của mình.
        // EN: A Shipper (served alone) stands at the centre of the screen with its order card to its right; other customers use their lane layout.
        // VI: Shipper (phục vụ một mình) đứng giữa màn hình, thẻ order nằm lệch bên phải; khách khác dùng bố cục của làn.
        private void ApplySeat(Lane lane)
        {
            if (lane.customer == null) return;
            Transform card = lane.orderView != null ? lane.orderView.transform : null;
            CaptureSeatHomes();
            Vector3 customerHome = lane.customer.HomePosition;
            float offset = 0f;
            float cardOffset = 0f;
            Camera cam = Camera.main;
            if (OnlyServeOneShipper && cam != null && IsLaneBusy(lane) && IsShipper(lane.queue[lane.queueIndex]))
            {
                float portraitCenter = customerHome.x + lane.customer.PortraitCenterOffsetX;
                offset = cam.transform.position.x - portraitCenter;
                if (card != null)
                    cardOffset = cam.transform.position.x + shipperCardGap - cardHomes[card].x;
                // EN: Only the Shipper's serving tray is used: move it to the centre and hide the others.
                // VI: Chỉ dùng khay phục vụ của Shipper: dời ra giữa và ẩn các khay khác.
                foreach (Lane l in lanes)
                {
                    if (l == null || l.servingFood == null) continue;
                    if (l == lane)
                    {
                        Vector3 home = servingHomes[l.servingFood.transform];
                        l.servingFood.transform.position = new Vector3(cam.transform.position.x, home.y, home.z);
                        l.servingFood.gameObject.SetActive(true);
                    }
                    else
                        l.servingFood.gameObject.SetActive(false);
                }
            }
            else
                RestoreServing(lane);
            bool linked = card != null && lane.customer.OrderCard == card;
            lane.customer.SetSeatOffset(offset, linked ? cardOffset : 0f);
            if (card != null && !linked)
                card.position = cardHomes[card] + new Vector3(cardOffset, 0f, 0f);
        }

        // EN: Starts Boss/Shipper countdowns and shows their bars with actual remaining/total seconds; hides bars for untimed customers.
        // VI: Bắt đầu đếm ngược Boss/Shipper và hiện thanh theo số giây còn lại/tổng thực tế; ẩn thanh của khách không tính giờ.
        private void StartServeTimer(Lane lane, CustomerOrder order)
        {
            bool timed = order != null && (order.customerType == CustomerType.Boss || order.customerType == CustomerType.Shipper) && order.timeServe > 0f;
            lane.serveTimeTotal = timed ? order.timeServe : 0f;
            lane.serveTimeLeft = lane.serveTimeTotal;
            CustomerTimerBar bar = timed && lane.orderView != null ? lane.orderView.GetOrCreateTimerBar() : GetTimerBar(lane);
            if (bar == null)
                return;
            if (timed)
                bar.Show(lane.serveTimeLeft, lane.serveTimeTotal);
            else
                bar.Hide();
        }

        // EN: Counts the customer as served (the last one sets AllServed at once), plays the star burst and happy sound, waits for the happy animation and configured departure delays, starts the walk-out (a customer without a figure counts as gone at once), then after nextCustomerDelay advances the queue so the next customer walks up while the previous one is still leaving.
        // VI: Tính khách là đã phục vụ (khách cuối bật AllServed ngay), phát nổ sao và tiếng vui, chờ animation vui hoàn tất và các thời gian trễ rời quầy, bắt đầu đi ra (khách không có hình được tính là đã đi ngay), sau nextCustomerDelay thì chuyển hàng để khách mới bước lên trong lúc khách cũ vẫn đang đi.
        private IEnumerator FinishCustomer(Lane lane)
        {
            bool isLast = ++servedCustomers >= customerQueue.Count;
            if (isLast)
            {
                AllServed = true;
                Debug.Log("[CustomerManager] Đã phục vụ hết khách của level.", this);
            }
            lane.ordering = false;
            StopServeTimer(lane);
            CustomerSpine spine = lane.customer != null ? ShowSpine(lane.customer.Portrait, lane.customerNumber) : null;
            Spine.TrackEntry happy = spine?.Play(Config.customers.happyAnimation, false);
            var happyComplete = happy != null ? new Spine.Unity.WaitForSpineAnimationComplete(happy) : null;
            PlayHappyEffect(lane.customer);
            IngameSoundManager.Instance?.PlayCustomerHappy();
            if (Config.customers.leaveDelay > 0f)
                yield return new WaitForSeconds(Config.customers.leaveDelay);
            if (lane.orderView != null)
            {
                float hide = lane.orderView.PlayHide();
                if (hide > 0f)
                    yield return new WaitForSeconds(hide);
            }
            if (happyComplete != null)
                yield return happyComplete;
            if (lane.customer != null)
                StartCoroutine(WalkOut(lane));
            else
                MarkCustomerGone();
            if (Config.customers.nextCustomerDelay > 0f)
                yield return new WaitForSeconds(Config.customers.nextCustomerDelay);
            ResetServing(lane);
            if (IsShipper(lane.queue[lane.queueIndex])) RestoreServing(null);
            lane.queueIndex++;
            completedCustomers++;
            RemainingCustomersChanged?.Invoke(RemainingCustomers);
            if (AssignNextCustomer(lane))
            {
                FillIdleLanes();
                yield return StepQueueForward(lane);
                yield return BringNextCustomer(lane);
            }
            else
                FillIdleLanes();
        }

        // EN: Hands the served customer to a dedicated leaving figure (walking spine for Normal and Shipper customers, same sorting as the counter) so the counter view is free for the next customer, then walks it slideDistance at walkSpeed; the customer counts as gone as soon as its figure leaves the camera view, or at the end of the walk at the latest.
        // VI: Chuyển khách vừa phục vụ sang một hình rời quầy riêng (spine đi bộ với khách Normal và Shipper, cùng thứ tự vẽ với khách ở quầy) để view quầy rảnh cho khách mới, rồi cho hình đó đi một đoạn slideDistance với tốc độ walkSpeed; khách được tính là đã đi ngay khi hình ra khỏi khung camera, muộn nhất là khi đi hết quãng.
        private IEnumerator WalkOut(Lane lane)
        {
            SpriteRenderer portrait = lane.customer.Portrait;
            if (lane.leaver == null)
                lane.leaver = CloneFigure("Leaving customer");
            SpriteRenderer leaver = lane.leaver;
            leaver.sprite = portrait.sprite;
            leaver.color = Color.white;
            leaver.sortingLayerID = portrait.sortingLayerID;
            leaver.sortingOrder = portrait.sortingOrder;
            leaver.transform.position = portrait.transform.position;
            SetWorldScale(leaver.transform, portrait.transform.lossyScale);
            leaver.gameObject.SetActive(true);
            ShowSpine(leaver, lane.customerNumber)?.Play(Config.customers.walkAnimation, true);
            lane.customer.SetVisible(false);
            Vector3 target = leaver.transform.position + Vector3.right * (lane.slideDirection * Config.customers.slideDistance);
            Renderer[] renderers = leaver.GetComponentsInChildren<Renderer>();
            bool gone = false;
            while (leaver.transform.position != target)
            {
                leaver.transform.position = Vector3.MoveTowards(leaver.transform.position, target, Config.customers.walkSpeed * Time.deltaTime);
                if (!gone && IsOffScreen(renderers, leaver.transform.position))
                {
                    gone = true;
                    MarkCustomerGone();
                }
                yield return null;
            }
            if (!gone)
                MarkCustomerGone();
            leaver.gameObject.SetActive(false);
        }

        // EN: True when every visible renderer of a walking figure lies fully left or right of the main camera's view (the position is used when nothing is visible).
        // VI: True khi mọi renderer đang hiện của hình khách đang đi nằm hẳn bên trái hoặc bên phải khung camera chính (dùng vị trí khi không có renderer nào hiện).
        private static bool IsOffScreen(Renderer[] renderers, Vector3 position)
        {
            Camera cam = Camera.main;
            Bounds bounds = new Bounds(position, Vector3.zero);
            bool any = false;
            foreach (Renderer renderer in renderers)
            {
                if (!renderer.enabled || !renderer.gameObject.activeInHierarchy)
                    continue;
                if (any) bounds.Encapsulate(renderer.bounds);
                else bounds = renderer.bounds;
                any = true;
            }
            float halfWidth = cam.orthographicSize * cam.aspect;
            float camX = cam.transform.position.x;
            return bounds.max.x < camX - halfWidth || bounds.min.x > camX + halfWidth;
        }

        // EN: Counts one more customer out of view and sets AllCustomersGone once every customer of the level is gone.
        // VI: Đếm thêm một khách đã ra khỏi khung hình và bật AllCustomersGone khi mọi khách của level đã đi hết.
        private void MarkCustomerGone()
        {
            if (++goneCustomers >= customerQueue.Count)
                AllCustomersGone = true;
        }

        // EN: Makes sure the lane has at least count figures, copying the authored template (spine initialized now, physics off) when the pool (scene figures first) is too small.
        // VI: Bảo đảm làn có ít nhất count hình, nhân bản mẫu đặt sẵn (khởi tạo spine ngay, tắt physics) khi pool (ưu tiên hình đặt sẵn trong scene) không đủ.
        private void EnsureFigures(Lane lane, int count)
        {
            while (lane.figures.Count < count)
            {
                SpriteRenderer figure = CloneFigure($"Waiting customer {lane.figures.Count + 1}");
                FindSpine(figure)?.PrepareForQueue();
                lane.figures.Add(figure);
            }
        }

        // EN: Copies the authored waiting-figure template (sprite plus its spine child) under this manager.
        // VI: Nhân bản mẫu khách chờ đặt sẵn (sprite cùng spine con) làm con của manager này.
        private SpriteRenderer CloneFigure(string figureName)
        {
            SpriteRenderer figure = Instantiate(waitingFigureTemplate, transform);
            figure.name = figureName;
            return figure;
        }

        // EN: World position of the k-th waiting spot (0 = right behind the counter), extending the scene spots by the last step.
        // VI: Vị trí world của chỗ chờ thứ k (0 = ngay sau quầy), nối dài các chỗ trong scene theo bước cuối cùng.
        private static Vector3 GetQueueSpot(Lane lane, int k)
        {
            if (k < lane.spots.Count)
                return lane.spots[k];
            Vector3 last = lane.spots.Count > 0 ? lane.spots[lane.spots.Count - 1] : lane.queueOrigin;
            return last + lane.spotStep * (k - lane.spots.Count + 1);
        }

        // EN: Sets a transform's local scale so its world scale matches the given value.
        // VI: Đặt scale cục bộ để scale world của transform bằng giá trị cho trước.
        private static void SetWorldScale(Transform target, Vector3 worldScale)
        {
            Vector3 parent = target.parent != null ? target.parent.lossyScale : Vector3.one;
            target.localScale = new Vector3(worldScale.x / Mathf.Max(0.0001f, parent.x), worldScale.y / Mathf.Max(0.0001f, parent.y), 1f);
        }

        // EN: Gives the lane's serving component its order view and recipes, and routes arrival callbacks to customer progress.
        // VI: Giao thẻ order cùng công thức cho component phục vụ của làn và chuyển callback đáp món về tiến độ khách.
        private void BeginServing(Lane lane)
        {
            if (lane.servingFood == null)
                return;
            List<FinalFoodView> dishes = new List<FinalFoodView>(lane.dishes.Count);
            List<IReadOnlyList<FoodType>> recipes = new List<IReadOnlyList<FoodType>>(lane.dishes.Count);
            foreach (DishProgress dish in lane.dishes)
            {
                dishes.Add(dish.dish);
                recipes.Add(dish.recipe);
            }
            lane.servingFood.BeginOrder(lane.orderView, dishes, recipes,
                dish => OnIngredientDelivered(lane, dish), dish => OnDishDelivered(lane, dish));
        }

        // EN: Finds a portrait by sprite name across all lanes.
        // VI: Tìm ảnh theo tên sprite trong tất cả các làn.
        private Sprite FindPortrait(string spriteName)
        {
            foreach (Lane l in lanes)
                if (l != null && l.portraits != null)
                    foreach (Sprite s in l.portraits)
                        if (s != null && s.name == spriteName) return s;
            return null;
        }

        // EN: Takes the next portrait from a shuffled bag of all non-shipper portraits, refilling it when empty.
        // VI: Lấy ảnh kế tiếp từ túi đã xáo trộn gồm mọi ảnh (trừ ảnh Shipper), nạp lại khi hết.
        private Sprite DrawRandomPortrait()
        {
            if (portraitBag.Count == 0)
            {
                foreach (Lane l in lanes)
                    if (l != null && l.portraits != null)
                        foreach (Sprite s in l.portraits)
                            if (s != null && s.name != ShipperPortraitName && !portraitBag.Contains(s)) portraitBag.Add(s);
                for (int i = portraitBag.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    (portraitBag[i], portraitBag[j]) = (portraitBag[j], portraitBag[i]);
                }
                if (portraitBag.Count > 1 && portraitBag[portraitBag.Count - 1] == lastRandomPortrait)
                    (portraitBag[0], portraitBag[portraitBag.Count - 1]) = (portraitBag[portraitBag.Count - 1], portraitBag[0]);
            }
            if (portraitBag.Count == 0)
                return null;
            Sprite picked = portraitBag[portraitBag.Count - 1];
            portraitBag.RemoveAt(portraitBag.Count - 1);
            lastRandomPortrait = picked;
            return picked;
        }

        // EN: Records lane layouts once (cards, serving trays) and the gap a Shipper's card keeps: the smallest normal customer-to-card distance.
        // VI: Ghi bố cục các làn một lần (thẻ, khay phục vụ) và khoảng cách thẻ của Shipper: khoảng cách khách–thẻ nhỏ nhất của bố cục thường.
        private void CaptureSeatHomes()
        {
            if (seatHomesCaptured) return;
            seatHomesCaptured = true;
            shipperCardGap = float.MaxValue;
            foreach (Lane l in lanes)
            {
                if (l == null) continue;
                if (l.servingFood != null) servingHomes[l.servingFood.transform] = l.servingFood.transform.position;
                if (l.orderView == null) continue;
                Transform card = l.orderView.transform;
                cardHomes[card] = card.position;
                if (l.customer != null)
                    shipperCardGap = Mathf.Min(shipperCardGap, Mathf.Abs(card.position.x - (l.customer.HomePosition.x + l.customer.PortraitCenterOffsetX)));
            }
            if (shipperCardGap == float.MaxValue) shipperCardGap = 0f;
        }

        // EN: Puts a lane's serving tray back at its own spot and shows every tray again.
        // VI: Trả khay phục vụ của làn về chỗ cũ và hiện lại mọi khay.
        private void RestoreServing(Lane lane)
        {
            foreach (Lane l in lanes)
            {
                if (l == null || l.servingFood == null) continue;
                if (servingHomes.TryGetValue(l.servingFood.transform, out Vector3 home) && (l == lane || lane == null))
                    l.servingFood.transform.position = home;
                if (!l.servingFood.gameObject.activeSelf) l.servingFood.gameObject.SetActive(true);
            }
        }

        // EN: Plays the star burst around the head of a fully served customer; purely visual, above the customer.
        // VI: Phát hiệu ứng nổ sao quanh đầu khách vừa nhận đủ món; chỉ là hình ảnh, vẽ trên khách.
        private void PlayHappyEffect(CustomerView customer)
        {
            SpriteRenderer portrait = customer != null ? customer.Portrait : null;
            if (portrait == null)
                return;
            Vector3 head = portrait.bounds.center + Vector3.up * (portrait.bounds.extents.y * HappyEffectHeight);
            OneShotEffects.PlayParticle(Config.customers.happyEffect, head, portrait.sortingLayerID, portrait.sortingOrder + Config.ingredientFlight.serveSortingBoost + 4);
        }

        // EN: Seats waiting customers at lanes that were left empty (e.g. blocked while a Shipper was served alone).
        // VI: Đưa khách đang chờ vào các làn đang trống (vd. bị chặn trong lúc Shipper được phục vụ một mình).
        private void FillIdleLanes()
        {
            foreach (Lane other in lanes)
                if (other != null && AssignNextCustomer(other))
                    StartCoroutine(StepAndBring(other));
        }

        // EN: Animates a dedicated portrait (a walking spine for Normal and Shipper customers) from the shared queue to this seat at walkSpeed without sharing walkers; it sorts just behind the counter customers so it walks behind anyone already standing at a counter.
        // VI: Đưa hình khách riêng (spine đi bộ với khách Normal và Shipper) từ hàng chung tới chỗ này với tốc độ walkSpeed, không dùng chung hình đang di chuyển; hình này vẽ ngay sau khách ở quầy nên đi phía sau người đang đứng ở quầy.
        private IEnumerator StepQueueForward(Lane lane)
        {
            SpriteRenderer active = lane.customer != null ? lane.customer.Portrait : null;
            if (waitingLane == null || active == null)
                yield break;
            if (lane.walker == null)
                lane.walker = CloneFigure("Arriving customer");
            SpriteRenderer walker = lane.walker;
            walker.sprite = GetPortrait(waitingLane, lane.customerNumber);
            walker.sortingLayerID = active.sortingLayerID;
            walker.transform.position = GetQueueSpot(waitingLane, 0);
            SetWorldScale(walker.transform, active.transform.lossyScale * Config.customers.waitingScale);
            walker.gameObject.SetActive(true);
            LayoutWaitingQueue(waitingLane, QueueMove.Advance);
            ApplySeat(lane);
            lane.customer.SnapHome();
            lane.customer.SetVisible(false);
            Vector3 from = walker.transform.position;
            Vector3 fromScale = walker.transform.lossyScale;
            Vector3 to = active.transform.position;
            Vector3 toScale = active.transform.lossyScale;
            walker.sortingOrder = active.sortingOrder - 1;
            CustomerSpine spine = ShowSpine(walker, lane.customerNumber);
            spine?.Play(Config.customers.walkAnimation, true);
            float duration = Vector3.Distance(from, to) / Config.customers.walkSpeed;
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                walker.transform.position = Vector3.LerpUnclamped(from, to, t) + Vector3.up * (0.15f * Mathf.Sin(t * Mathf.PI));
                SetWorldScale(walker.transform, Vector3.LerpUnclamped(fromScale, toScale, t));
                Color tint = Color.Lerp(Config.customers.waitingTint, Color.white, t);
                walker.color = tint;
                spine?.SetTint(tint);
                yield return null;
            }
            walker.gameObject.SetActive(false);
        }

        // EN: Shows the spine body authored under this portrait renderer, switched to the character of that customer's portrait, when the customer at the queue index is Normal or Shipper and the portrait has a spine; otherwise (or with no authored spine) shows the plain sprite and returns null.
        // VI: Hiện thân spine đặt sẵn dưới renderer ảnh này, đổi sang nhân vật của ảnh khách đó, khi khách tại vị trí hàng là Normal hoặc Shipper và ảnh có spine; ngược lại (hoặc không có spine đặt sẵn) hiện ảnh tĩnh và trả về null.
        private CustomerSpine ShowSpine(SpriteRenderer host, int index)
        {
            CustomerSpine spine = FindSpine(host);
            if (spine == null)
                return null;
            CustomerOrder order = index >= 0 && index < customerQueue.Count ? customerQueue[index] : null;
            bool animated = order != null && (order.customerType == CustomerType.Normal || IsShipper(order));
            SkeletonDataAsset data = animated ? FindPortraitSpine(GetPortrait(waitingLane, index)) : null;
            if (data == null)
            {
                spine.Show(false);
                return null;
            }
            spine.Show(true);
            spine.SetSkeletonData(data);
            spine.SetTint(Color.white);
            return spine;
        }

        // EN: The spine character configured for a portrait, or null when that portrait has none.
        // VI: Nhân vật spine được cấu hình cho một ảnh khách, hoặc null nếu ảnh đó chưa có spine.
        private SkeletonDataAsset FindPortraitSpine(Sprite portrait)
        {
            foreach (PortraitSpine entry in portraitSpines)
                if (entry.portrait == portrait)
                    return entry.spine;
            return null;
        }

        // EN: Returns the spine authored under this portrait renderer (or null), looking it up only once per renderer.
        // VI: Trả spine đặt sẵn dưới renderer ảnh này (hoặc null), mỗi renderer chỉ tìm một lần.
        private CustomerSpine FindSpine(SpriteRenderer host)
        {
            if (!spines.TryGetValue(host, out CustomerSpine spine))
            {
                spine = host.GetComponentInChildren<CustomerSpine>(true);
                spines[host] = spine;
            }
            return spine;
        }

        // EN: Records a valid ingredient landing, samples a fresh patience threshold and returns to idle before checking recipe completion.
        // VI: Ghi nhận nguyên liệu hợp lệ đáp xuống, chọn ngưỡng kiên nhẫn mới và về đứng yên trước khi kiểm tra đủ công thức.
        private void OnIngredientDelivered(Lane lane, int dish)
        {
            if (!lane.ordering || dish < 0 || dish >= lane.dishes.Count)
                return;
            DishProgress progress = lane.dishes[dish];
            progress.Arrive();
            lane.waitTime = 0f;
            lane.angryAfter = UnityEngine.Random.Range(Config.customers.angryDelay, Config.customers.angryDelayMax);
            if (lane.customer != null && spines.TryGetValue(lane.customer.Portrait, out CustomerSpine spine) &&
                spine != null && spine.gameObject.activeSelf)
                spine.Play(Config.customers.idleAnimation, true);
            if (progress.Done)
                lane.servingFood.CompleteDish(dish);
        }

        // EN: Marks dish delivery, records a completed customer order only after every dish arrives, then starts departure.
        // VI: Đánh dấu giao món, chỉ ghi nhận order khách hoàn tất khi đủ mọi món rồi bắt đầu rời quầy.
        private void OnDishDelivered(Lane lane, int dish)
        {
            if (!lane.ordering || dish < 0 || dish >= lane.dishes.Count || lane.dishes[dish].assembled)
                return;
            lane.dishes[dish].assembled = true;
            if (!IsOrderAssembled(lane))
                return;
            HasCompletedOrder = true;
            StartCoroutine(FinishCustomer(lane));
        }

        private IEnumerator StepAndBring(Lane lane)
        {
            yield return StepQueueForward(lane);
            yield return BringNextCustomer(lane);
        }

        // EN: True when every dish of the lane's current customer has been assembled on the tray.
        // VI: True khi mọi món của khách hiện tại trong làn đã được ghép xong trên khay.
        private static bool IsOrderAssembled(Lane lane)
        {
            foreach (DishProgress dish in lane.dishes)
            {
                if (!dish.assembled)
                    return false;
            }
            return true;
        }

        // EN: Clears the static singleton when entering Play Mode, including when domain reload is disabled.
        // VI: Xóa singleton tĩnh khi vào Play Mode, kể cả khi tắt tải lại miền mã.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            instance = null;
        }

    }
}
