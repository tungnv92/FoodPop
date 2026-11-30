using UnityEngine;

namespace FoodPop
{
    // EN: Scene singleton that owns every in-game sound effect: which clip plays, how loud, at which pitch and how often. Gameplay scripts only say what happened (dish launched, food landed, chop, served...).
    // VI: Singleton của scene quản lý mọi hiệu ứng âm thanh trong game: phát clip nào, to bao nhiêu, cao độ nào và dày đặc tới đâu. Script gameplay chỉ báo chuyện gì vừa xảy ra (phóng đĩa, món chạm, chặt, phục vụ...).
    [DisallowMultipleComponent]
    public class IngameSoundManager : MonoBehaviour
    {
        public enum Event
        {
            PopupShow, PopupHide, ItemBought, RewardCollect, OutOfSpace,
            NewItemUnlocked, GameWin, GameFailed, Revive
        }

        // EN: Returns the scene singleton, resolving it once when Awake has not run yet.
        // VI: Trả về singleton trong scene, tìm một lần nếu Awake chưa chạy.
        public static IngameSoundManager Instance
        {
            get
            {
                if (instance == null)
                    instance = FindFirstObjectByType<IngameSoundManager>();
                return instance;
            }
        }

        [Tooltip("AudioSource phát hiệu ứng âm thanh ở cao độ gốc (gắn cùng GameObject).")]
        [SerializeField] private AudioSource source;
        [Tooltip("AudioSource riêng cho âm đổi cao độ, để không kéo méo các âm đang ngân ở nguồn chính.")]
        [SerializeField] private AudioSource pitchedSource;
        [Tooltip("Âm thanh khi nhấn nút trên giao diện cài đặt.")]
        [SerializeField] private AudioClip clickSound;

        [Header("Sự kiện giao diện và màn chơi")]
        [Tooltip("Âm thanh popup xuất hiện.")]
        [SerializeField] private AudioClip popupShowSound;
        [Tooltip("Âm thanh popup đóng.")]
        [SerializeField] private AudioClip popupHideSound;
        [Tooltip("Âm thanh mua vật phẩm thành công.")]
        [SerializeField] private AudioClip itemBoughtSound;
        [Tooltip("Âm thanh nhận phần thưởng.")]
        [SerializeField] private AudioClip rewardCollectSound;
        [Tooltip("Âm thanh băng chuyền hết chỗ.")]
        [SerializeField] private AudioClip outOfSpaceSound;
        [Tooltip("Âm thanh giới thiệu vật phẩm mới.")]
        [SerializeField] private AudioClip newItemUnlockedSound;
        [Tooltip("Âm thanh thắng màn.")]
        [SerializeField] private AudioClip gameWinSound;
        [Tooltip("Âm lượng tiếng thắng màn (1 = mức gốc của clip; clip gốc nhỏ nên mặc định gấp đôi).")]
        [Range(0f, 3f)] [SerializeField] private float gameWinVolume = 2f;
        [Tooltip("Âm thanh thua màn.")]
        [SerializeField] private AudioClip gameFailedSound;
        [Tooltip("Âm thanh hồi sinh thành công.")]
        [SerializeField] private AudioClip reviveSound;

        [Header("Chọn đĩa từ board")]
        [Tooltip("Âm thanh khi đĩa được chọn và các phần bắt đầu bay.")]
        [SerializeField] private AudioClip dishLaunchSound;
        [Range(0f, 1f)] [SerializeField] private float dishLaunchVolume = 0.6f;
        [Tooltip("Độ lệch cao độ ngẫu nhiên của âm thanh phóng.")]
        [Range(0f, 0.3f)] [SerializeField] private float dishLaunchPitchJitter = 0.08f;

        [Header("Món chế biến xong rơi xuống slot")]
        [Tooltip("Âm thanh khi nguyên liệu đã chế biến xong rơi trở lại slot băng chuyền (không phát khi rơi từ board).")]
        [SerializeField] private AudioClip foodLandSound;
        [Range(0f, 1f)] [SerializeField] private float foodLandVolume = 1f;
        [Tooltip("Khoảng cao độ ngẫu nhiên của tiếng chạm (1 = cao độ gốc).")]
        [SerializeField] private Vector2 foodLandPitchRange = new Vector2(0.85f, 1.2f);

        [Header("Đầu bếp chặt (tiếng riêng từng món nằm trong FoodIconConfig)")]
        [Range(0f, 1f)] [SerializeField] private float chopVolume = 0.7f;
        [Range(0f, 0.3f)] [SerializeField] private float chopPitchJitter = 0.1f;

        [Header("Phục vụ khách")]
        [Tooltip("Âm thanh khi món rời băng chuyền bay lên order.")]
        [SerializeField] private AudioClip serveLaunchSound;
        [Range(0f, 1f)] [SerializeField] private float serveLaunchVolume = 1f;
        [Tooltip("Âm thanh chung khi nguyên liệu đáp xuống khay khách; không phát nếu nguyên liệu đó hoàn thành món.")]
        [SerializeField] private AudioClip serveSound;
        [Range(0f, 1f)] [SerializeField] private float serveVolume = 0.6f;
        [Tooltip("Khoảng cách tối thiểu (giây) giữa hai lần phát tiếng phục vụ.")]
        [Min(0f)] [SerializeField] private float serveSoundInterval = 0.12f;
        [Tooltip("Các tiếng phục vụ liên tiếp trong khoảng này (giây) thành một chuỗi cao dần và nhỏ dần.")]
        [Min(0f)] [SerializeField] private float serveComboWindow = 0.5f;
        [Range(0f, 0.2f)] [SerializeField] private float serveComboPitchStep = 0.06f;
        [Tooltip("Âm thanh khi ghép xong một món tại ô khay, phát cùng hiệu ứng nổ sao.")]
        [SerializeField] private AudioClip dishAssembledSound;
        [Range(0f, 1f)] [SerializeField] private float dishAssembledVolume = 0.5f;
        [Tooltip("Âm thanh khi một món trên thẻ order (menu) hoàn thành và hiện dấu tích.")]
        [SerializeField] private AudioClip dishDoneSound;
        [Range(0f, 1f)] [SerializeField] private float dishDoneVolume = 1f;
        [Tooltip("Âm thanh khách vui khi nhận đủ order.")]
        [SerializeField] private AudioClip customerHappySound;
        [Range(0f, 1f)] [SerializeField] private float customerHappyVolume = 0.9f;

        [Header("Booster (âm lượng 1 = mức gốc của clip)")]
        [Tooltip("Âm thanh khi booster PickupHand mở lượt chọn đĩa.")]
        [SerializeField] private AudioClip pickupBoosterSound;
        [Range(0f, 3f)] [SerializeField] private float pickupBoosterVolume = 0.9f;
        [Tooltip("Âm thanh khi booster CleanBrush (và lượt dọn hồi sinh) bắt đầu dọn băng chuyền.")]
        [SerializeField] private AudioClip cleanBoosterSound;
        [Range(0f, 3f)] [SerializeField] private float cleanBoosterVolume = 1.6f;
        [Tooltip("Âm thanh khi booster Shuffle bắt đầu đổi chỗ các đĩa.")]
        [SerializeField] private AudioClip shuffleBoosterSound;
        [Range(0f, 3f)] [SerializeField] private float shuffleBoosterVolume = 2.5f;
        [Tooltip("Âm thanh khi booster AutoComplete bắt đầu gom nguyên liệu vào ngôi sao.")]
        [SerializeField] private AudioClip autoCompleteBoosterSound;
        [Range(0f, 3f)] [SerializeField] private float autoCompleteBoosterVolume = 2f;

        private static IngameSoundManager instance;
        private float lastServeTime = -10f;
        private int serveCombo;

        // EN: Registers the singleton, removes a duplicate component and makes sure an AudioSource exists.
        // VI: Đăng ký singleton, bỏ component trùng và bảo đảm có AudioSource.
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("[IngameSoundManager] Scene đã có IngameSoundManager; bỏ component trùng.", this);
                Destroy(this);
                return;
            }
            instance = this;
            if (source == null)
                source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
        }

        // EN: Releases the singleton registration.
        // VI: Giải phóng đăng ký singleton.
        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        // EN: A dish was picked from the board: plays the launch whoosh.
        // VI: Một đĩa vừa được chọn từ board: phát tiếng phóng.
        public void PlayDishLaunch()
        {
            Play(dishLaunchSound, dishLaunchVolume, 1f + Random.Range(-dishLaunchPitchJitter, dishLaunchPitchJitter));
        }

        // EN: A prepared ingredient dropped back onto its conveyor slot: plays the landing sound at a random pitch.
        // VI: Nguyên liệu đã chế biến rơi trở lại slot băng chuyền: phát tiếng chạm với cao độ ngẫu nhiên.
        public void PlayFoodLand()
        {
            Play(foodLandSound, foodLandVolume, Random.Range(foodLandPitchRange.x, foodLandPitchRange.y));
        }

        // EN: One knife chop on a food: plays one of the food's own chop sounds from FoodIconConfig.
        // VI: Một nhát dao lên món: phát một trong các tiếng chặt riêng của món trong FoodIconConfig.
        // EN: Uses the shared ingredient configuration instead of per-food catalogue references.
        // VI: Dùng cấu hình nguyên liệu chung thay cho tham chiếu bảng riêng trên từng food.
        public void PlayChop(Food food)
        {
            if (food != null) PlayChop(food.foodType);
        }

        // EN: Play ingredient-specific chopping audio without requiring a conveyor Food instance.
        // VI: Phát âm chặt riêng theo nguyên liệu, không cần instance Food trên băng chuyền.
        public void PlayChop(FoodType type)
        {
            if (IngameConfig.Instance.FoodIcons == null) return;
            Play(IngameConfig.Instance.FoodIcons.GetChopSound(type), chopVolume, 1f + Random.Range(-chopPitchJitter, chopPitchJitter));
        }

        // EN: A food left the conveyor and started flying to a customer's order.
        // VI: Một món rời băng chuyền và bắt đầu bay lên order của khách.
        public void PlayServeLaunch()
        {
            Play(serveLaunchSound, serveLaunchVolume, 1f);
        }

        // EN: A food landed on a customer's tray: plays its own serve sound from FoodIconConfig when set; otherwise, unless this food completes its dish (only the completion sound plays then), the shared one plays at most once per serveSoundInterval, and close pops form a combo that rises in pitch and softens.
        // VI: Một món đáp xuống khay khách: phát tiếng riêng trong FoodIconConfig nếu có; nếu không, trừ khi nguyên liệu này hoàn thành món (lúc đó chỉ phát tiếng hoàn thành), tiếng chung phát tối đa một lần mỗi serveSoundInterval, các tiếng sát nhau thành chuỗi cao dần và nhỏ dần.
        public void PlayServe(FoodType type, bool completesDish)
        {
            FoodIconConfig icons = IngameConfig.Instance.FoodIcons;
            AudioClip ownSound = icons != null ? icons.GetServeSound(type) : null;
            if (ownSound != null)
            {
                Play(ownSound, serveVolume, 1f);
                return;
            }
            if (completesDish)
                return;
            float now = Time.time;
            float sinceLast = now - lastServeTime;
            if (sinceLast < serveSoundInterval)
                return;
            serveCombo = sinceLast <= serveComboWindow ? Mathf.Min(serveCombo + 1, 6) : 0;
            lastServeTime = now;
            Play(serveSound, serveVolume / (1f + 0.15f * serveCombo), 1f + serveComboPitchStep * serveCombo);
        }

        // EN: A dish on the tray started its own preparation animation (e.g. salt sprinkling): plays the sound assigned on that dish.
        // VI: Một món trên khay bắt đầu hoạt cảnh chế biến riêng (ví dụ rắc muối): phát âm thanh gán trên món đó.
        public void PlayDishPreparation(AudioClip clip)
        {
            Play(clip, 1f, 1f);
        }

        // EN: A dish was assembled on its tray slot (same moment as its star burst).
        // VI: Một món vừa ghép xong tại ô khay (cùng lúc với hiệu ứng nổ sao của món).
        public void PlayDishAssembled()
        {
            Play(dishAssembledSound, dishAssembledVolume, 1f);
        }

        // EN: One dish on the order card (menu) was completed and its checkmark pops.
        // VI: Một món trên thẻ order (menu) vừa hoàn thành và dấu tích nảy lên.
        public void PlayDishDone()
        {
            Play(dishDoneSound, dishDoneVolume, 1f);
        }

        // EN: A customer received the whole order.
        // VI: Một khách đã nhận đủ order.
        public void PlayCustomerHappy()
        {
            Play(customerHappySound, customerHappyVolume, 1f);
        }

        // EN: A booster reached its audible moment (selection opened, cleaning, swapping or gathering started).
        // VI: Một booster tới thời điểm phát âm (mở lượt chọn, bắt đầu dọn, đổi chỗ hoặc gom nguyên liệu).
        public void PlayBooster(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.PickupHand: Play(pickupBoosterSound, pickupBoosterVolume, 1f); break;
                case BoosterType.CleanBrush: Play(cleanBoosterSound, cleanBoosterVolume, 1f); break;
                case BoosterType.Shuffle: Play(shuffleBoosterSound, shuffleBoosterVolume, 1f); break;
                case BoosterType.AutoComplete: Play(autoCompleteBoosterSound, autoCompleteBoosterVolume, 1f); break;
            }
        }

        // EN: Plays the authored UI click on the shared sound-effects source, including while time is paused.
        // VI: Phát tiếng nhấn UI đã gán qua nguồn hiệu ứng chung, kể cả khi thời gian đang dừng.
        public void PlayClick()
        {
            Play(clickSound, 1f, 1f);
        }

        // EN: Plays the authored sound for one concrete UI or level outcome through the shared muted effects source; the win sound uses its own volume.
        // VI: Phát âm thanh đã gán cho một sự kiện UI hoặc kết quả màn qua nguồn hiệu ứng chung có mute; tiếng thắng màn dùng âm lượng riêng.
        public void PlayEvent(Event soundEvent)
        {
            AudioClip clip = soundEvent switch
            {
                Event.PopupShow => popupShowSound,
                Event.PopupHide => popupHideSound,
                Event.ItemBought => itemBoughtSound,
                Event.RewardCollect => rewardCollectSound,
                Event.OutOfSpace => outOfSpaceSound,
                Event.NewItemUnlocked => newItemUnlockedSound,
                Event.GameWin => gameWinSound,
                Event.GameFailed => gameFailedSound,
                Event.Revive => reviveSound,
                _ => null
            };
            Play(clip, soundEvent == Event.GameWin ? gameWinVolume : 1f, 1f);
        }

        // EN: Clears the static singleton when entering Play Mode, including when domain reload is disabled.
        // VI: Xóa singleton tĩnh khi vào Play Mode, kể cả khi tắt tải lại miền mã.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            instance = null;
        }

        // EN: Plays one clip once at the given volume and pitch; a changed pitch goes through its own source because a source pitch also bends every sound still ringing on it.
        // VI: Phát một clip một lần với âm lượng và cao độ đã cho; âm đổi cao độ đi qua nguồn riêng vì cao độ của nguồn kéo méo cả những âm đang ngân trên nguồn đó.
        private void Play(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || source == null)
                return;
            if (Mathf.Approximately(pitch, 1f))
            {
                source.PlayOneShot(clip, volume);
                return;
            }
            pitchedSource.pitch = pitch;
            pitchedSource.PlayOneShot(clip, volume);
        }
    }
}
