# ServingFood — phục vụ, khay và hoạt cảnh món

Mỗi gốc prefab `ServingHotPot` (`Prefabs/Ingame/ServingHotPot.prefab`) có `ServingFood`, `ServingTrayView`, `TrayDishStack`; mỗi instance gán vào `CustomerManager.Lane.servingFood`.

| Component | Trách nhiệm |
| --- | --- |
| CustomerManager | Hàng khách, ưu tiên gửi, giữ chỗ công thức, tiến độ order, khách rời |
| ServingFood | Bay/đáp nguyên liệu, ghép món, bay món vào order, âm thanh/hiệu ứng, pool sprite và pool món (`RentDish`/`ReturnDish`) |
| ServingTrayView | Số ô (`SetSlotCount`) và vị trí; hình ô từ `DishSlot.prefab` |
| TrayDishStack | Thứ tự lớp, vị trí chồng, món hoàn chỉnh |
| IngameConfig | Thông số bay/ghép dùng chung (`ingredientFlight`, `dishAssembly`, `trayStack`) |

## Món hoàn chỉnh (FinalFoodView)
Món không phải mục dữ liệu riêng (không có enum/ScriptableObject món). Một món = một nhóm `IngredientOrder` trong order (`ingredients` 1–6 `FoodType`, mục đầu là đế) cộng trường tùy chọn `dish` — prefab có `FinalFoodView` ở gốc. Ảnh trên thẻ order và khay lấy từ prefab; nhóm không có prefab vẫn chạy nhưng không có hình.
- Prefab đặt ở `Assets/HotPot/Prefabs/Ingame/FinalFoods/Map1_Sushi/FinalFood_N.prefab`; sprite lớp `Art/Sprites/Foods/Sushi/Final/<nguyên liệu>_3.png` (và các thư mục món khác như `Foods/Drinks`, `Foods/Edamame`).
- `FinalFoodView.layers`: danh sách {FoodType, SpriteRenderer} theo thứ tự công thức, đế trước.
- Field tùy chọn: `plate` (khay/đĩa riêng của món, không phải lớp nguyên liệu), `anyIngredientOrder` (bỏ luật đế), `isAnimate` + `foodAnimation` (hoạt cảnh khi ghép, xem [Hoạt cảnh riêng cho món](#hoạt-cảnh-riêng-cho-món)).
- API: `GetIngredients()`, `Matches(ingredients)` (cùng nguyên liệu và số lượng, thứ tự bất kỳ), `GetLocalSize()`, `SetSorting(layer, baseOrder)` (giữ thứ tự tương đối, cả đạo cụ).
- **Thêm món:** tạo prefab, gắn `FinalFoodView`, điền `layers`. Level Editor tự quét mọi prefab dưới `Assets/HotPot` có `FinalFoodView` — không cần cập nhật danh sách. Không có menu dựng prefab (tránh ghi đè chỉnh tay).
- Level Editor: chọn prefab thì chép nguyên liệu vào nhóm và gán `dish`; bật/tắt nguyên liệu thì tự nối prefab đầu tiên khớp (hoặc xóa `dish`).

## Luồng phục vụ
1. `BeginOrder(view, dishes, recipes, callbacks)` nhận thẻ order, danh sách prefab `FinalFoodView` (mỗi nhóm một, có thể null) và công thức.
2. `CustomerManager` giữ chỗ nguyên liệu (`DishProgress.Reserve`) rồi gọi `LaunchServe`; phóng lỗi thì nhả giữ chỗ, không lấy món khỏi băng. Mỗi ô khay chỉ một nguyên liệu đang bay tới; các ô/khay khác chạy song song.
3. **Luật đế**: nguyên liệu đầu của công thức phải tới (hoặc đang bay tới) trước; các nguyên liệu khác thứ tự tự do. Món có `anyIngredientOrder = true` bỏ luật đế.
4. Ô khay dựng ảnh từng lớp (`DishSlotView.BeginDish` / `RevealIngredient` / `ClearDish`): mọi lớp và đĩa ẩn lúc đầu; nguyên liệu bay tới `GetLandingPosition(type)`; khi đáp, lớp tương ứng nảy hiện và nguyên liệu đầu tiên làm đĩa nảy ra (`ShowPlate`, `plateShowDuration` 0,2 s, `layerRevealDuration` 0,18 s).
   - Đĩa chọn theo món: `FinalFoodView.plate` riêng (ví dụ `dish_double` của FinalFood_8), nếu không thì `Plate_Tea` khi prefab có lớp `TeaLeaves`, còn lại `Plate`.
   - Nhóm không có prefab dùng cách chồng cũ (`TrayDishStack.AddPiece`) và hoàn tất không có ảnh.
5. Đủ công thức → `CompleteDish` → ghép (`MergeStack`, nổ sao `dishCompleteEffect` = `Prefabs/Effects/DishStarBurst` từ 30/11/2026: lóe, quầng, tia, 9 sao `FxShinyStar`, tia lóe; khoảng 0,5 s) → món hoàn chỉnh (pool) bay lên thẻ (`FlyDishToOrder`; ô khay vừa trống ẩn đĩa và viền nét đứt `DishSlotView.SetOutlineVisible(false)`, viền hiện lại khi ô được dọn cho order mới qua `ClearDish`), thẻ đánh dấu tích; callback phát khi món tới.
6. `ResetOrder` dừng coroutine, bỏ callback, dọn ô và trả mọi sprite về pool (kể cả đang bay). Đổi khách, replay, hủy manager đều reset.

Thẻ order (`OrderItemView`) chỉ hiện instance prefab món và dấu tích; icon nguyên liệu đã tới mờ về `doneAlpha` 0.35 (8 prefab `Prefabs/OrderView/OrderPreview_*`).

Phần đi thẳng từ đầu bếp (`DirectServeReservation.TryDeliver` → `LaunchBoosterServe`, dùng chung với AutoComplete): xem [ConveyorChef.md](ConveyorChef.md).

Mỗi ô đếm số nguyên liệu đang bay tới (`incomingFlights`): phóng thì cộng, đáp thì trừ. `IsReceiving(dish)` và chặn `CanServe` giữ tới khi số đếm về 0, nên AutoComplete phóng nhiều nguyên liệu liên tiếp vào một ô chỉ được coi là xong khi nguyên liệu cuối đã đáp.

## Hoạt cảnh riêng cho món
- `FinalFoodView.isAnimate` + `foodAnimation` (base abstract `Scripts/Food/FinalFoodAnimation.cs`: `Play()` coroutine, `ResetAnimation()`, `SetSorting()`; `OnDisable` reset đạo cụ).
- Khi nguyên liệu cuối đáp với `isAnimate = true`, `DishSlotView.RevealIngredient` chạy hoạt cảnh; `ServingFood.AssembleDish` chờ `IsPreparing = false` rồi mới ghép. Chỉ instance trên khay chạy; thẻ order không. Dùng `Time.deltaTime` nên theo Pause.
- `AnimatorFinalFoodAnimation`: Play bật state Prepare, chờ Animation Event. Clip Prepare 1,15 s, event `PlayParticles` 0.08, `StopParticles` 0.6, `Show...Dish` 1.05, `CompleteAnimation` 1.14 — **phải giữ event hoàn tất** khi chỉnh clip, không thì kẹt luồng phục vụ. Animator tắt mặc định. `preparationSound` (tùy chọn) phát khi Play bắt đầu qua `IngameSoundManager.PlayDishPreparation`; hiện có `FinalFood_10` (Edamame + Salt) dùng `Audio/FOODI/sfx_game_salt.ogg`.
- Velocity Over Lifetime của particle: X/Y/Z phải cùng mode (TwoConstants).

| Món | Script | Clip/controller | Ghi chú |
| --- | --- | --- | --- |
| FinalFood_10 (Edamame + Salt) | `SaltedEdamameAnimation` | `Animations/Food/SaltedEdamame` | Lọ muối `Anims/salt_1` (scale cố định 1), hạt `SaltGrains.mat`; `edamame_3` fade alpha 0→1 từ 0.08 đến 1.05 s |
| FinalFood_96/98/100/102 (gà ức/xiên/đùi/cánh + TeriyakiSauce) | `TeriyakiChickenAnimation` | `Animations/Food/TeriyakiChicken{Breast,Skewer,Thigh,Wing}` | Lọ sốt quét và bóp; hạt `Debris_FxDrop.mat` là con của vòi lọ, Simulation Space = Custom (Anims) |

Đạo cụ (muối, lọ sốt) nằm ngoài `Layers` nên không đổi công thức.

**Kiểm chứng:** luồng khay và hoạt cảnh Edamame đã Play Mode PASS; gà teriyaki đã kiểm tra trong Editor (clip, event, alpha), chưa Play Mode; FinalFood_8 (khay riêng, `anyIngredientOrder`) và opacity icon order chưa kiểm chứng trong Unity.


## Gom prefab theo map — 26/11/2026

Prefab món hoàn chỉnh nằm dưới Assets/HotPot/Prefabs/Ingame/FinalFoods: Map1_Sushi có 117 prefab, Map2_HotPot có 6 prefab HotPot_*.prefab. Đã chuyển bằng AssetDatabase.MoveAsset, giữ nguyên byte nội dung và GUID của cả 123 prefab; 870 tham chiếu món từ level vẫn trỏ đúng thư mục mới. Level Editor tiếp tục quét Assets/HotPot nên không cần sửa code đường dẫn. Đã xóa hai thư mục cũ sau khi xác nhận trống. Chưa Play Mode sau di chuyển.

Map2_HotPot hiện có thêm 6 prefab HotPot_*_Toppings (tổng 12): mỗi prefab có lớp nước lẩu trước và 2–3 lớp topping phía trên. Level 31 sử dụng sáu công thức này, chỉ chứa Map2_. Topping có bóng gắn trong PNG, không thêm object bóng. Đã kiểm tra công thức khớp prefab trong Edit Mode; chưa Play Mode ghép món trọn lượt.

## Nước ép map 2 — 26/11/2026

Thêm 6 prefab Juice_*_NoIce/Iced. Recipe không đá gồm trái cây, có đá gồm trái cây + Map2_Ice. Bản có đá sử dụng một renderer cho hình tổng hợp (hai dòng ingredient cùng tham chiếu renderer), không chồng hai ly. FinalFoodView.GetIngredients/Matches vẫn giữ đủ hai nguyên liệu; ảnh này chỉ là món hoàn chỉnh sau ghép. Đã kiểm tra công thức và render 6 ảnh cuối trong Editor; chưa Play Mode ghép nước ép toàn luồng.


Level31 (27/11/2026) đã bổ sung9 prefab nồi đúng từng công thức đã chốt, tái sử dụng món Thái tôm/mực và nước ép. Map2_HotPot hiện có27 prefab. Kịch bản và kiểm chứng: [Level31.md](../Design/Hotpot/Level31.md).
