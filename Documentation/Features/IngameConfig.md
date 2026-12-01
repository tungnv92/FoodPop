# IngameConfig

Asset `Assets/HotPot/Config/Resources/IngameConfig.asset`, truy cập qua `IngameConfig.Instance` (mẫu: `private static IngameConfig Config => IngameConfig.Instance;`). Component không có field serialize IngameConfig riêng. Runtime chỉ đọc, không ghi trạng thái vào asset.

| Nhóm | Chức năng |
| --- | --- |
| `ingredientFlight` | Bay từ băng tới khay và nảy khi đáp |
| `boardMotion` | Thời gian dồn cột board |
| `boardFlight` | Vòng cung, đường cong, scale, xoay khi bay từ board lên băng |
| `dishAssembly` | Ghép lớp và nảy món hoàn chỉnh |
| `dishOrderFlight` | Món hoàn chỉnh bay vào order |
| `customers` | Chuyển động khách, nhịp hàng chờ |
| `preparation` | Nhấc/thả và hiệu ứng chặt (thời gian sơ chế lấy từ animation Spine, xem [ConveyorChef.md](ConveyorChef.md#đầu-bếp-spine)) |
| `orderPop` | Nảy ảnh món và dấu tích trên order |
| `iceHit` | Nảy khi đĩa đóng băng bị trừ |
| `trayStack` | Kích thước/bước xếp chồng trên khay |
| `preWin` | `speedMultiplier` (1.3, khoảng 1–2), `winPanelDelay` (0 s: chờ thêm sau khi mọi khách đã ra khỏi màn hình rồi mới hiện bảng thắng), `plateShrinkDuration` (0,35 s) |
| `winReward` | `coin` (100, nút nhận thường ở WinPopup), `watchAdsCoin` (200, nút xem quảng cáo), `levelBackHome` (100: thắng từ level này trở đi thì về Home thay vì chơi tiếp; luồng Home chưa có) |
| **Food Icons** | Gán `FoodIconConfig.asset` một lần; đọc qua `IngameConfig.Instance.FoodIcons` |

## Bảng nguyên liệu (FoodIconConfig)
Mỗi map có bảng riêng cho icon thô/sơ chế, nhóm sơ chế, âm chặt và vụn. `FoodIconConfig.asset` giữ 24 dòng map 1; `FoodIconConfig_Map2.asset` giữ 26 dòng `Map2_` (6 nước lẩu, 16 topping, 3 trái cây và đá). Bảng map 1 tham chiếu bảng map 2 qua `map2Icons`; mọi API tra cứu chuyển type `Map2_` sang bảng riêng. Bảng map 2 bật `isMap2` và không tham chiếu ngược bảng map 1. Food, board, OrderView, FoodHoldingStorage không giữ bảng riêng; `ConveyorSlot.TryFillFood(type)`, `DishPickBatch.TryFill(...)`, `FoodHoldingStorage.Configure(...)` không nhận tham số bảng. `FoodIcon.skipPreparation` (Ice, Salt) cho nguyên liệu không cần sơ chế.

Kích thước/ảnh ô khay nằm trên `DishSlot.prefab`; bố cục scene, đường băng, công thức nằm ở component/asset tương ứng.

**Kiểm chứng:** đã kiểm tra trong Unity liên kết asset và icon; `preWin` mới dùng giá trị mặc định (asset chưa lưu).


## Tách bảng theo map — 26/11/2026

Menu tự điền chỉ thêm type thuộc map của bảng; bảng map 2 bỏ tiền tố Map2_ khi tìm tên ảnh. IngameConfig.Instance.FoodIcons vẫn là điểm truy cập chung; không cần đổi bảng theo level hoặc dùng manager runtime cho preview Editor. ID enum, sprite GUID và công thức level giữ nguyên.

Kiểm chứng Unity Edit Mode: map 1 có 24 dòng, map 2 có 22 dòng; cả 44 sprite và dữ liệu sơ chế tra đúng qua điểm truy cập chung; bảng map 2 không trả icon map 1. Chưa chạy Play Mode sau lần tách bảng này.

Bộ chọn FoodType trong Inspector cũng lọc theo isMap2 của asset: bảng map 2 chỉ hiện Map2_ và None; bảng map 1 không hiện Map2_. Đã kiểm tra bộ lọc cả 32 giá trị enum trong Unity Editor; chưa kiểm tra thao tác UI trực tiếp.

Map2_Ice (53) có skipPreparation=true; trái cây 50–52 có skipPreparation=false. GetIcon Prepared của trái cây trả ly không đá; hình có đá là ảnh món hoàn chỉnh trong prefab Juice_*_Iced.
