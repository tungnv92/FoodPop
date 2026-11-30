using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FoodPop
{
    // EN: Owns one customer's tray flights, assembly effects and sprite pool; each serving prefab has its own instance.
    // VI: Quản lý chuyến bay, hiệu ứng ghép và pool sprite của khay một khách; mỗi prefab phục vụ có instance riêng.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ServingTrayView), typeof(TrayDishStack))]
    public class ServingFood : MonoBehaviour
    {
        private sealed class ServeFlight
        {
            public int dish;
            public FoodType type;
            public SpriteRenderer flyer;
            public Vector3 start;
            public Vector3 startScale;
        }

        // EN: Sorting layer of the food on this tray (effects drawn over the tray use it).
        // VI: Sorting layer của món trên khay này (hiệu ứng vẽ trên khay dùng nó).
        public int EffectSortingLayer => DishStack != null ? DishStack.SortingLayer : 0;

        [Tooltip("Khay phục vụ trên cùng prefab; tự gán trong editor nếu để trống.")]
        [SerializeField] private ServingTrayView tray;
        [Tooltip("Hiệu ứng khi các lớp nguyên liệu ghép thành món hoàn chỉnh.")]
        [SerializeField] private ParticleEffect dishCompleteEffect;

        private OrderView orderView;
        private readonly List<FinalFoodView> dishPrefabs = new List<FinalFoodView>();
        private readonly List<int> slotItems = new List<int>();
        private readonly Dictionary<int, int> incomingFlights = new Dictionary<int, int>();
        private readonly HashSet<int> completingDishes = new HashSet<int>();
        private readonly HashSet<int> deliveredDishes = new HashSet<int>();
        private readonly HashSet<SpriteRenderer> ownedFlyers = new HashSet<SpriteRenderer>();
        private readonly Stack<SpriteRenderer> flyerPool = new Stack<SpriteRenderer>();
        private readonly Dictionary<FinalFoodView, Stack<FinalFoodView>> dishPool = new Dictionary<FinalFoodView, Stack<FinalFoodView>>();
        private readonly Dictionary<FinalFoodView, FinalFoodView> ownedDishes = new Dictionary<FinalFoodView, FinalFoodView>();
        private Transform flyerRoot;
        private Action<int> ingredientDelivered;
        private Action<int> dishDelivered;

#if UNITY_EDITOR
        // EN: Links only the tray on this prefab's own root in the editor.
        // VI: Trong editor, chỉ gán khay nằm trên gốc prefab của chính component này.
        private void OnValidate()
        {
            if (tray == null)
                tray = GetComponent<ServingTrayView>();
        }
#endif

        // EN: Releases this tray's animation resources without affecting the other customer's pool.
        // VI: Giải phóng tài nguyên hoạt cảnh của khay này mà không ảnh hưởng pool khách khác.
        private void OnDestroy()
        {
            ResetOrder();
            if (flyerRoot != null)
                Destroy(flyerRoot.gameObject);
        }

        // EN: Prepares this tray for one order (each dish with its optional picture prefab; slot i starts serving card dish i) and binds delivery notifications to the caller's customer progress.
        // VI: Chuẩn bị khay này cho một order (mỗi món kèm prefab hình tùy chọn; ô i ban đầu phục vụ món i trên thẻ) và nối thông báo đáp món với tiến độ khách do bên gọi quản lý.
        public void BeginOrder(OrderView view, IReadOnlyList<FinalFoodView> dishes,
            IReadOnlyList<IReadOnlyList<FoodType>> recipes,
            Action<int> onIngredientDelivered, Action<int> onDishDelivered)
        {
            ResetOrder();
            orderView = view;
            dishPrefabs.AddRange(dishes);
            for (int i = 0; i < dishes.Count; i++)
                slotItems.Add(i);
            ingredientDelivered = onIngredientDelivered;
            dishDelivered = onDishDelivered;
            if (DishStack != null)
                DishStack.Begin(dishes, recipes);
            else if (tray != null)
                tray.SetSlotCount(dishes.Count);
        }

        // EN: Allows only one ingredient flight to each live dish slot (whose card dish exists) while keeping other slots independent.
        // VI: Chỉ cho một nguyên liệu bay tới mỗi ô món đang hoạt động (có món tương ứng trên thẻ), các ô khác vẫn độc lập.
        public bool CanServe(int dish)
        {
            return isActiveAndEnabled && orderView != null && dish >= 0 && dish < dishPrefabs.Count &&
                slotItems[dish] < orderView.Items.Count && orderView.Items[slotItems[dish]] != null &&
                !incomingFlights.ContainsKey(dish) && !completingDishes.Contains(dish) && !deliveredDishes.Contains(dish);
        }

        // EN: Consumes a prepared belt ingredient and starts this tray's flight with the launch sound after the customer has reserved its recipe entry.
        // VI: Lấy nguyên liệu đã sơ chế khỏi băng và bắt đầu bay tới khay này kèm tiếng phóng sau khi khách đã giữ chỗ trong công thức.
        public bool LaunchServe(ConveyorSlot slot, int dish)
        {
            if (!CanServe(dish) || slot == null || slot.isEmpty || slot.IsFoodArriving || slot.food == null || !slot.food.IsPrepared)
                return false;
            SpriteRenderer source = slot.IngredientRenderer;
            int trayOrder = tray != null ? tray.StackSortingOrder + CustomerOrder.MaxDishes * 8 : 0;
            int sortingOrder = Mathf.Max(source != null ? source.sortingOrder : 0, trayOrder) + Config.ingredientFlight.serveSortingBoost;
            ServeFlight flight = new ServeFlight
            {
                dish = dish,
                type = slot.food.foodType,
                flyer = RentFlyer(source != null ? source.sprite : null, source != null ? source.sortingLayerID : 0, sortingOrder),
                start = slot.LandingPosition,
                startScale = slot.LandingScale
            };
            AddIncomingFlight(dish);
            slot.ClearFood();
            IngameSoundManager.Instance?.PlayServeLaunch();
            StartCoroutine(FlyToTray(flight));
            return true;
        }

        // EN: Starts a flight for an ingredient that does not come from the belt (AutoComplete booster): it flies from start along the usual serving arc onto the dish's stack and is delivered like a normal serve. The customer must already have reserved the ingredient.
        // VI: Cho một nguyên liệu không đến từ băng chuyền (booster AutoComplete) bay từ start theo vòng cung phục vụ thường lên chồng của món và được giao như phục vụ thường. Khách phải đã giữ chỗ nguyên liệu này.
        public bool LaunchBoosterServe(int dish, FoodType type, Sprite sprite, Vector3 start, Vector3 startScale)
        {
            if (!isActiveAndEnabled || orderView == null || dish < 0 || dish >= dishPrefabs.Count ||
                completingDishes.Contains(dish) || deliveredDishes.Contains(dish))
                return false;
            int trayOrder = tray != null ? tray.StackSortingOrder + CustomerOrder.MaxDishes * 8 : 0;
            ServeFlight flight = new ServeFlight
            {
                dish = dish,
                type = type,
                flyer = RentFlyer(sprite, EffectSortingLayer, trayOrder + Config.ingredientFlight.serveSortingBoost),
                start = start,
                startScale = startScale
            };
            AddIncomingFlight(dish);
            StartCoroutine(FlyToTray(flight));
            return true;
        }

        // EN: True while at least one ingredient is still flying to the given dish slot (AutoComplete can launch several in a row).
        // VI: True khi còn ít nhất một nguyên liệu đang bay tới ô món đã cho (AutoComplete có thể phóng nhiều cái liên tiếp).
        public bool IsReceiving(int dish) => incomingFlights.ContainsKey(dish);

        // EN: World centre of a dish slot on this tray (the order card dish when there is no tray stack).
        // VI: Tâm world của ô món trên khay này (món trên thẻ order khi không có chồng trên khay).
        public Vector3 GetDishSlotCenter(int dish)
        {
            if (dishPrefabs[dish] != null && DishStack != null && DishStack.HasSlot(dish))
                return DishStack.GetSlotCenter(dish);
            return orderView != null && dish >= 0 && dish < slotItems.Count && CardItem(dish) != null
                ? CardItem(dish).TargetPosition : transform.position;
        }

        // EN: World scale an ingredient has once stacked on the dish slot (Vector3.one when there is no stack).
        // VI: Scale world của nguyên liệu khi đã nằm trên chồng của ô món (Vector3.one khi không có chồng).
        public Vector3 GetStackedScale(int dish, FoodType type)
        {
            return DishStack != null && DishStack.HasSlot(dish) ? DishStack.GetPieceWorldScale(dish, type) : Vector3.one;
        }

        // EN: Starts assembly once for a fully delivered recipe, preventing further ingredients entering that slot.
        // VI: Bắt đầu ghép một lần cho công thức đã nhận đủ nguyên liệu, ngăn nguyên liệu khác vào ô đó.
        public void CompleteDish(int dish)
        {
            if (!CanServe(dish))
                return;
            completingDishes.Add(dish);
            StartCoroutine(AssembleDish(dish));
        }

        // EN: The tray slot currently serving the given card dish.
        // VI: Ô khay đang phục vụ món trên thẻ đã cho.
        public int SlotOfCardDish(int cardDish) => slotItems.IndexOf(cardDish);

        // EN: Makes two slots serve each other's card dish: swaps their dish pictures and card mapping, keeps the plates and landed ingredients in place, and moves the landed base mark on the card from the dish the slot served before to the dish it serves now.
        // VI: Cho hai ô phục vụ món trên thẻ của nhau: đổi hình món và ánh xạ sang thẻ, giữ nguyên đĩa cùng nguyên liệu đã đáp, và chuyển dấu đế đã đáp trên thẻ từ món ô này phục vụ trước đó sang món ô đang phục vụ.
        public void SwapDishes(int slot, int other, FoodType landedBase)
        {
            (dishPrefabs[slot], dishPrefabs[other]) = (dishPrefabs[other], dishPrefabs[slot]);
            (slotItems[slot], slotItems[other]) = (slotItems[other], slotItems[slot]);
            if (DishStack != null && DishStack.HasSlot(slot) && DishStack.HasSlot(other))
                DishStack.SwapDishes(slot, other);
            orderView.MoveIngredientMark(slotItems[other], slotItems[slot], landedBase);
        }

        // EN: Cancels only this customer's animations and returns every owned sprite and dish picture, including those between merge and flight stages.
        // VI: Hủy hoạt cảnh của riêng khách này và trả mọi sprite và hình món đang sở hữu, kể cả những thứ ở giữa giai đoạn ghép và bay.
        public void ResetOrder()
        {
            StopAllCoroutines();
            StopAllTwinkles();
            ingredientDelivered = null;
            dishDelivered = null;
            if (DishStack != null)
                DishStack.ReleaseAll();
            foreach (SpriteRenderer flyer in new List<SpriteRenderer>(ownedFlyers))
                ReturnFlyer(flyer);
            ownedFlyers.Clear();
            foreach (FinalFoodView view in new List<FinalFoodView>(ownedDishes.Keys))
                ReturnDish(view);
            incomingFlights.Clear();
            completingDishes.Clear();
            deliveredDishes.Clear();
            dishPrefabs.Clear();
            slotItems.Clear();
            orderView = null;
            if (tray != null)
                tray.SetSlotCount(0);
        }

        // EN: Resolves the shared animation configuration for this tray.
        // VI: Lấy cấu hình hoạt cảnh dùng chung cho khay này.
        private IngameConfig Config => IngameConfig.Instance;

        // EN: Returns this instance's ingredient stack without searching another customer's tray.
        // VI: Trả về chồng nguyên liệu của instance này, không tìm sang khay khách khác.
        private TrayDishStack DishStack => tray != null ? tray.DishStack : null;

        // EN: Counts one more ingredient flight heading to the slot.
        // VI: Đếm thêm một nguyên liệu đang bay tới ô.
        private void AddIncomingFlight(int dish)
        {
            incomingFlights[dish] = incomingFlights.TryGetValue(dish, out int count) ? count + 1 : 1;
        }

        // EN: Takes a flyer sprite from the pool (creating one only when the pool is empty) and applies the sprite and sorting.
        // VI: Lấy sprite bay từ pool (chỉ tạo mới khi pool rỗng) và gán sprite cùng thứ tự vẽ.
        private SpriteRenderer RentFlyer(Sprite sprite, int sortingLayer, int sortingOrder)
        {
            SpriteRenderer flyer = flyerPool.Count > 0 ? flyerPool.Pop() : null;
            if (flyer == null)
            {
                GameObject go = new GameObject("Served food");
                go.transform.SetParent(EnsureFlyerRoot(), false);
                flyer = go.AddComponent<SpriteRenderer>();
            }
            ownedFlyers.Add(flyer);
            flyer.sprite = sprite;
            flyer.sortingLayerID = sortingLayer;
            flyer.sortingOrder = sortingOrder;
            flyer.gameObject.SetActive(false);
            return flyer;
        }

        // EN: Returns the container of pooled flyers, creating it on first use.
        // VI: Trả về object chứa các sprite bay trong pool, tạo mới ở lần dùng đầu.
        private Transform EnsureFlyerRoot()
        {
            if (flyerRoot == null)
                flyerRoot = new GameObject($"ServeFlyers - {name}").transform;
            return flyerRoot;
        }

        // EN: The order card dish a tray slot currently serves (slots can swap dishes, see SwapDishes).
        // VI: Món trên thẻ order mà ô khay đang phục vụ (các ô có thể đổi món cho nhau, xem SwapDishes).
        private OrderItemView CardItem(int slot) => orderView.Items[slotItems[slot]];

        // EN: Moves the flyer along a parabolic arc to where it will rest on the dish's stack (re-aimed every frame, so a base landing first lifts the target), shrinking to the stacked size; falls back to the order card when the lane has no tray.
        // VI: Cho nguyên liệu bay theo vòng cung parabol tới chỗ nó sẽ nằm trên chồng của món (tính lại mỗi frame, nên đế đáp trước sẽ nâng điểm đến), thu nhỏ về cỡ lớp; dùng thẻ order khi làn không có khay.
        private IEnumerator FlyToTray(ServeFlight flight)
        {
            Transform flyer = flight.flyer.transform;
            flyer.SetPositionAndRotation(flight.start, Quaternion.identity);
            flyer.localScale = flight.startScale;
            flight.flyer.gameObject.SetActive(true);
            float time = 0f;
            while (time < Config.ingredientFlight.serveFlyDuration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / Config.ingredientFlight.serveFlyDuration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                GetFlightTarget(flight, out Vector3 targetPosition, out Vector3 targetScale);
                Vector3 position = Vector3.LerpUnclamped(flight.start, targetPosition, eased);
                position.y += Config.ingredientFlight.serveArcHeight * 4f * t * (1f - t);
                flyer.position = position;
                float pop = 1f + (Config.ingredientFlight.servePeakScale - 1f) * Mathf.Sin(t * Mathf.PI);
                flyer.localScale = Vector3.LerpUnclamped(flight.startScale, targetScale, eased) * pop;
                yield return null;
            }

            DeliverIngredient(flight);
        }

        // EN: Current landing point and world scale of a flight: its slot on the dish's tray stack, or the dish on the order card when there is no stack.
        // VI: Điểm đáp và scale world hiện tại của nguyên liệu đang bay: chỗ trên chồng của món trên khay, hoặc món trên thẻ order khi không có chồng.
        private void GetFlightTarget(ServeFlight flight, out Vector3 position, out Vector3 scale)
        {
            TrayDishStack tray = DishStack;
            DishSlotView building = BuildingSlot(flight.dish);
            if (building != null && tray != null && tray.HasSlot(flight.dish))
            {
                position = building.GetLandingPosition(flight.type);
                scale = tray.GetPieceWorldScale(flight.dish, flight.type);
                return;
            }
            if (tray != null && tray.HasSlot(flight.dish))
            {
                position = tray.GetLandingPosition(flight.dish, flight.type);
                scale = tray.GetPieceWorldScale(flight.dish, flight.type);
                return;
            }
            position = CardItem(flight.dish).TargetPosition;
            scale = flight.startScale * Config.ingredientFlight.serveEndScale;
        }

        // EN: The dish slot view building the FinalFood picture of a dish (null when the tray has no such slot or no picture).
        // VI: Ô món đang ghép hình FinalFood của một món (null khi khay không có ô đó hoặc món không có hình).
        private DishSlotView BuildingSlot(int dish)
        {
            DishSlotView view = tray != null ? tray.GetSlotView(dish) : null;
            return view != null && view.HasDish ? view : null;
        }

        // EN: Places an arriving ingredient on this tray and notifies customer progress only after the landing is recorded, then plays its landing sound (the shared one is skipped when it completes the dish).
        // VI: Đặt nguyên liệu vừa đáp lên khay này và chỉ báo tiến độ khách sau khi ghi nhận việc đáp xuống, rồi phát tiếng đáp (bỏ tiếng chung khi nguyên liệu hoàn thành món).
        private void DeliverIngredient(ServeFlight flight)
        {
            CardItem(flight.dish).PlayIngredientArrived();
            orderView.MarkIngredientArrived(slotItems[flight.dish], flight.type);
            DishSlotView building = BuildingSlot(flight.dish);
            if (building != null)
            {
                ReturnFlyer(flight.flyer);
                building.RevealIngredient(flight.type);
                StartTwinkleIfStacked(flight.dish);
            }
            else if (DishStack != null && DishStack.HasSlot(flight.dish))
            {
                DishStack.AddPiece(flight.dish, flight.type, flight.flyer);
                StartTwinkleIfStacked(flight.dish);
            }
            else
                ReturnFlyer(flight.flyer);
            RemoveIncomingFlight(flight.dish);
            ingredientDelivered?.Invoke(flight.dish);
            IngameSoundManager.Instance?.PlayServe(flight.type, completingDishes.Contains(flight.dish));
        }

        // EN: Counts one ingredient flight to the slot as landed; the slot stops receiving once none are left.
        // VI: Ghi nhận một nguyên liệu bay tới ô đã đáp; ô thôi nhận khi không còn cái nào đang bay.
        private void RemoveIncomingFlight(int dish)
        {
            if (incomingFlights[dish] > 1)
                incomingFlights[dish]--;
            else
                incomingFlights.Remove(dish);
        }

        // EN: Hides a flyer, moves it back under the flyer container (it may have been lying on a tray slot) and keeps it for reuse.
        // VI: Ẩn sprite bay, đưa về lại object chứa (có thể nó đang nằm trên ô khay) và giữ lại để tái sử dụng.
        private void ReturnFlyer(SpriteRenderer flyer)
        {
            if (flyer == null || !ownedFlyers.Remove(flyer))
                return;
            flyer.gameObject.SetActive(false);
            flyer.transform.SetParent(EnsureFlyerRoot(), false);
            flyerPool.Push(flyer);
        }

        // EN: Starts the twinkling-star effect nested in the dish's slot once its stack holds at least dishTwinkle.minLayers ingredients.
        // VI: Bật hiệu ứng sao lấp lánh lồng sẵn trong ô của món khi chồng đã có từ dishTwinkle.minLayers nguyên liệu trở lên.
        private void StartTwinkleIfStacked(int dish)
        {
            DishSlotView slot = tray != null ? tray.GetSlotView(dish) : null;
            int layers = slot != null && slot.HasDish ? slot.RevealedCount : DishStack.PieceCount(dish);
            if (slot == null || layers < Config.dishTwinkle.minLayers)
                return;
            slot.PlayTwinkle(DishStack.SortingLayer, DishStack.GetDishSortingOrder(dish) + 2);
        }

        // EN: Wait for tray preparation to finish, then assemble and deliver the completed dish.
        // VI: Chờ chế biến trên khay hoàn tất rồi ghép và giao món hoàn chỉnh.
        private IEnumerator AssembleDish(int dish)
        {
            DishSlotView building = BuildingSlot(dish);
            while (building != null && building.IsPreparing)
                yield return null;
            while (DishStack != null && DishStack.IsSettling(dish))
                yield return null;
            if (Config.dishAssembly.assembleDelay > 0f)
                yield return new WaitForSeconds(Config.dishAssembly.assembleDelay);
            if (dishPrefabs[dish] != null && DishStack != null && DishStack.HasSlot(dish))
            {
                yield return MergeStack(DishStack, dish, dishPrefabs[dish]);
                yield return FlyDishToOrder(dish);
            }
            orderView.MarkDishDone(slotItems[dish]);
            completingDishes.Remove(dish);
            deliveredDishes.Add(dish);
            dishDelivered?.Invoke(dish);
        }

        // EN: Merge and pop the finished prefab, with the star burst and assembly sound, after the tray has completed preparation.
        // VI: Ghép và hiện prefab hoàn chỉnh kèm cú nảy, nổ sao và tiếng ghép món sau khi khay đã chế biến xong.
        private IEnumerator MergeStack(TrayDishStack tray, int dish, FinalFoodView prefab)
        {
            Vector3 center = tray.GetSlotCenter(dish);
            List<SpriteRenderer> pieces = tray.TakePieces(dish);
            List<Vector3> fromPositions = new List<Vector3>(pieces.Count);
            List<Vector3> fromScales = new List<Vector3>(pieces.Count);
            foreach (SpriteRenderer piece in pieces)
            {
                fromPositions.Add(piece.transform.position);
                fromScales.Add(piece.transform.localScale);
            }
            float time = 0f;
            while (time < Config.dishAssembly.mergeDuration)
            {
                time += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / Config.dishAssembly.mergeDuration));
                for (int i = 0; i < pieces.Count; i++)
                {
                    pieces[i].transform.position = Vector3.LerpUnclamped(fromPositions[i], center, t);
                    pieces[i].transform.localScale = fromScales[i] * Mathf.Lerp(1f, 0.6f, t);
                }
                yield return null;
            }
            foreach (SpriteRenderer piece in pieces)
                ReturnFlyer(piece);
            IngameSoundManager.Instance?.PlayDishAssembled();
            OneShotEffects.PlayParticle(dishCompleteEffect, center, tray.SortingLayer, tray.GetDishSortingOrder(dish) + 1);
            FinalFoodView finished = RentDish(prefab);
            Vector3 restScale = tray.SetFinishedDish(dish, finished);
            this.tray?.GetSlotView(dish)?.HideDish(false);
            finished.gameObject.SetActive(true);
            yield return PopScale(finished.transform, restScale, Config.dishAssembly.dishPopDuration, Config.dishAssembly.dishPopAmount);
        }

        // EN: Takes an instance of the dish prefab from this tray's pool (instantiating only when none is free) and hides it until placed.
        // VI: Lấy một instance của prefab món từ pool của khay (chỉ tạo mới khi không còn bản rảnh) và ẩn cho tới khi được đặt.
        private FinalFoodView RentDish(FinalFoodView prefab)
        {
            FinalFoodView view = dishPool.TryGetValue(prefab, out Stack<FinalFoodView> free) && free.Count > 0
                ? free.Pop()
                : Instantiate(prefab, EnsureFlyerRoot(), false);
            ownedDishes.Add(view, prefab);
            view.gameObject.SetActive(false);
            return view;
        }

        // EN: Squash-and-stretch pop: grows the target quickly then eases back to its resting scale.
        // VI: Hiệu ứng nảy: phóng to nhanh rồi thu dần về scale nghỉ.
        private static IEnumerator PopScale(Transform target, Vector3 restScale, float duration, float amount)
        {
            float time = 0f;
            while (time < duration && target != null)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                target.localScale = restScale * (1f + amount * Mathf.Sin(t * Mathf.PI) * (1f - 0.5f * t));
                yield return null;
            }
            if (target != null)
                target.localScale = restScale;
        }

        // EN: Flies the finished dish to its order slot with a scale swell mid-flight, settles at the exact card size; the emptied tray slot hides its plate and dashed outline.
        // VI: Cho món hoàn chỉnh bay tới ô order và phóng to giữa đường, thu về đúng cỡ ảnh trên thẻ; ô khay vừa trống ẩn đĩa và viền nét đứt.
        private IEnumerator FlyDishToOrder(int dish)
        {
            if (Config.dishOrderFlight.dishFlyDelay > 0f)
                yield return new WaitForSeconds(Config.dishOrderFlight.dishFlyDelay);
            int dishOrder = DishStack.GetDishSortingOrder(dish);
            FinalFoodView flyer = DishStack.TakeFinishedDish(dish);
            tray?.GetSlotView(dish)?.StopTwinkle();
            tray?.GetSlotView(dish)?.HidePlate();
            tray?.GetSlotView(dish)?.SetOutlineVisible(false);
            if (flyer == null)
                yield break;
            OrderItemView target = CardItem(dish);
            Transform flyerTransform = flyer.transform;
            Vector3 start = flyerTransform.position;
            Vector3 startScale = flyerTransform.lossyScale;
            flyerTransform.SetParent(EnsureFlyerRoot(), true);
            flyerTransform.localScale = startScale;
            int cardOrder = target.IngredientRenderer != null ? target.IngredientRenderer.sortingOrder : 0;
            flyer.SetSorting(DishStack.SortingLayer, Mathf.Max(dishOrder, cardOrder) + Config.ingredientFlight.serveSortingBoost);
            float time = 0f;
            while (time < Config.dishOrderFlight.dishFlyDuration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / Config.dishOrderFlight.dishFlyDuration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                Vector3 position = Vector3.LerpUnclamped(start, target.TargetPosition, eased);
                position.y += Config.dishOrderFlight.dishFlyArcHeight * 4f * t * (1f - t);
                flyerTransform.position = position;
                float scaleBoost = 1f + (Mathf.Max(1f, Config.dishOrderFlight.dishFlyPeakScale) - 1f) * 4f * t * (1f - t);
                flyerTransform.localScale = Vector3.LerpUnclamped(startScale, target.TargetScale, eased) * scaleBoost;
                yield return null;
            }
            flyerTransform.position = target.TargetPosition;
            flyerTransform.localScale = target.TargetScale;
            ReturnDish(flyer);
        }

        // EN: Hides a dish instance, moves it back under the flyer container and keeps it in its prefab's pool.
        // VI: Ẩn instance món, đưa về object chứa và giữ trong pool theo prefab của nó.
        private void ReturnDish(FinalFoodView view)
        {
            if (view == null || !ownedDishes.TryGetValue(view, out FinalFoodView prefab))
                return;
            ownedDishes.Remove(view);
            view.gameObject.SetActive(false);
            view.transform.SetParent(EnsureFlyerRoot(), false);
            if (!dishPool.TryGetValue(prefab, out Stack<FinalFoodView> free))
            {
                free = new Stack<FinalFoodView>();
                dishPool.Add(prefab, free);
            }
            free.Push(view);
        }

        // EN: Stops the twinkle on every slot of this tray.
        // VI: Dừng hiệu ứng lấp lánh trên mọi ô của khay này.
        private void StopAllTwinkles()
        {
            if (tray == null)
                return;
            for (int i = 0; i < tray.SlotCount; i++)
                tray.GetSlotView(i)?.StopTwinkle();
        }

    }
}
