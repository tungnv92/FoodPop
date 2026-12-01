# Hotpot — thiết kế nguyên liệu Raw / Prepared

Ngày: 26/11/2026. Trạng thái: concept để duyệt, chưa tích hợp runtime.

## Cơ sở thiết kế

Đã đọc FoodIconConfig.cs, IngameConfig.md và ConveyorChef.md; đã xem trực tiếp sprite Raw/Prepared của Shrimp, Salmon và ChickenBreast trong Art/Sprites/Foods/Sushi.
Phong cách: hoạt hình màu tươi, khối tròn, gradient và highlight bóng, không viền đen, góc nhìn ba phần tư từ trên.
Raw là phần nguyên liệu trước sơ chế; Prepared là phần làm sạch/cắt/chia sẵn để nhúng lẩu. Riêng tôm giữ cách biểu diễn màu cam của sprite project hiện tại. Đây là hướng concept hotpot, không thay đổi trạng thái nấu nướng của bộ món hiện có.

## Bộ 16 cặp

| Nguyên liệu | Raw | Prepared |
| --- | --- | --- |
| Bò cuộn | Một miếng bò đỏ hồng có vân mỡ trắng | Cuộn cắt ngắn |
| Tôm | Nguyên đầu, vỏ | Bóc vỏ, giữ đuôi |
| Cá hồi | Miếng phi lê | Lát cắt |
| Mực | Nguyên thân và râu | Khoanh và râu |
| Há cảo tôm | Nguyên viên | Hai nửa lộ nhân |
| Cá viên | Nguyên viên | Viên và nửa cắt |
| Xúc xích | Nguyên cây | Lát xéo và đầu khía |
| Đậu hũ chiên | Khối lớn | Khối nhỏ |
| Nấm kim châm | Bó còn gốc | Bỏ gốc, chia bó |
| Nấm hương | Nấm nguyên cuống | Mũ khía sao và lát cắt |
| Cải thìa | Nguyên cây | Tách bẹ |
| Bắp | Khúc còn lá | Khoanh tròn |
| Thịt gà | Ức nguyên miếng | Lát thịt chưa nấu |
| Bông cải xanh | Bông lớn | Chia nhánh nhỏ |
| Thanh cua | Thanh dài | Khúc xéo |
| Mì udon | Vắt gấp gọn | Sợi tơi cuộn tổ |

## File và kiểm chứng

- Bảng 1: output/HotpotIngredients/ingredients-raw-prepared-01.png.
- Bảng 2: output/HotpotIngredients/ingredients-raw-prepared-02.png.
- Đã xem hai bảng sinh ra và đối chiếu đủ 16 hàng, mỗi hàng hai trạng thái.
- Đây là ảnh bảng concept có nền và chữ, chưa phải atlas/sprite dùng trực tiếp. Chưa kiểm tra độ đọc trong gameplay hoặc trên thiết bị.
- Chưa thay FoodType, FoodIconConfig, scene hoặc sprite hiện tại. Khi xuất sprite chính thức: tách nền, kích thước chia hết cho 4; đặt dưới Assets/HotPot/Art/Sprites/Foods/Hotpot/Raw và Prepared.

## Nước lẩu — Raw / Prepared

Cập nhật 26/11/2026 theo yêu cầu người dùng: cả sáu nước lẩu có Raw đựng trong bình rót thủy tinh thân bầu, có quai cầm và miệng rót mở, không nắp; qua đầu bếp chuyển thành Prepared trong nồi tròn hai quai. Giữ màu nước và dấu hiệu nhận diện giữa hai trạng thái.

| Vị | Màu nước | Chi tiết nhận diện |
| --- | --- | --- |
| Mala | Đỏ sẫm | Ớt khô, hoa hồi |
| Cà chua | Đỏ tươi | Miếng cà chua |
| Nấm | Nâu vàng trong | Nấm hương |
| Xương | Trắng ngà đục | Củ cải, hành |
| Thái | Cam | Sả, lá chanh, ớt |
| Gà | Vàng trong | Cà rốt, hành; nồi thêm thịt gà |

Bảng concept: output/HotpotBroths/broths-raw-prepared-v2.png. Dùng sprite cá hồi và tôm hiện có làm tham chiếu phong cách khi sinh ảnh. Đã xem bảng đủ sáu cặp; chưa kiểm tra độ đọc trong gameplay. Ảnh còn nền và chữ, chưa phải sprite tách nền; chưa thay config/runtime/asset Unity.


## Tích hợp art tạm — 26/11/2026

Đã xuất 12 sprite RGBA riêng vào Assets/HotPot/Art/Sprites/Foods/HotPot/Raw và Prepared, 196×196; đăng ký FoodType 28–33 và FoodIconConfig. Sáu prefab món HotPot và LevelConfig_31 là nội dung riêng map 2, chỉ dùng nước lẩu. Tài liệu cấu hình/giới hạn kiểm chứng: ../../Features/Configuration.md, mục Map 2. 16 topping đã tích hợp ở lần cập nhật bên dưới. Bản sprite tạm cần QA thêm trong gameplay trước khi chốt art.


## Bố cục gọn trong đĩa map 1 — 26/11/2026

Đã thiết kế lại đủ 16 cặp theo plate_conveyor.png và sprite cá hồi/thanh cua map 1: mỗi phần thành cụm nhỏ, ít miếng, chừa vành đĩa. Theo yêu cầu mới, bò Raw là một miếng thịt có vân mỡ trắng, không cuộn; Prepared vẫn ba cuộn ngắn. Bảng duyệt: output/HotpotIngredients/ingredients-on-plate-01-v2.png và ingredients-on-plate-02.png.

Đĩa trong bảng chỉ để xem bố cục. Khi xuất sprite cần tách nguyên liệu khỏi đĩa để dùng đĩa có sẵn trong game. Đã xem hai bảng; hiện đã xuất sprite và render trên đĩa thật trong Editor, chưa kiểm tra gameplay trọn lượt.


## Tích hợp topping có bóng trong ảnh — 26/11/2026

Đã xuất 32 PNG không kèm đĩa, 196×196, vào HotPot/Raw và Prepared. Bóng tiếp xúc được sinh trực tiếp trong ảnh theo yêu cầu người dùng; không thêm component bóng runtime. Tạo 16 type Map2_ ID 34–49 và đăng ký trong FoodIconConfig_Map2 (hiện 22 dòng). Ảnh nguồn có bóng: output/HotpotIngredients/toppings-baked-shadow-01.png và -02.png. Preview Unity: output/HotpotIngredients/imported-toppings-on-game-plate.png; đã xem đủ 32 phần nằm gọn trong đĩa. Level 31 có 6 công thức nước lẩu+topping, 22 phần vừa đủ order; chưa Play Mode toàn màn hoặc build thiết bị.
