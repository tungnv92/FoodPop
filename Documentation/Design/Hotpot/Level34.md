# Level 34 — Normal

Bản web dùng chung v4, cập nhật30/11/2026. Phạm vi đợt chỉnh:31–35;36–60 giữ nguyên. Không sửa Unity.

Board 15 hàng ×4 cột;14 khách,25 món,68 phần,58 đĩa gốc. Có1 đĩa đôi dọc và1 đĩa đôi ngang. 3 nhóm nối, mọi nhóm đúng2 đĩa;15 hidden. Từ32 giới thiệu nồi hai nước lẩu, vẫn tính một món. Công thức/board đã cân bằng lại theo asset hiện tại;giữ kích thước.

Nồi hai nước lẩu xuất hiện ở khách 2,6,10. Hai nước lẩu nằm chung một nồi;không phải hai món. Topping chỉ nhận sau khi cả hai nước đã tới.

## Order

| Khách | Nồi và topping | Nước ép |
| --- | --- | --- |
| 1 | Xương + Cá viên + Bắp | — |
| 2 | Cà chua + Nấm + Bò + Kim châm | — |
| 3 | Nấm + Đậu hũ chiên + Nấm hương | — |
| 4 | Thái + Tôm + Mực | Cam |
| 5 | Xương + Há cảo tôm + Bắp | Dưa hấu |
| 6 | Cà chua + Nấm + Bò + Đậu hũ chiên | Dứa |
| 7 | Nấm + Bò + Nấm hương + Cải thìa | Cam |
| 8 | Thái + Tôm + Mực + Kim châm | Dưa hấu |
| 9 | Xương + Cá viên + Bắp + Cải thìa | Dứa |
| 10 | Cà chua + Nấm + Bò + Kim châm | Cam + Đá |
| 11 | Nấm + Thịt gà + Nấm hương + Cải thìa | Dưa hấu |
| 12 | Xương + Há cảo tôm + Bắp + Cải thìa | Dứa + Đá |
| 13 | Thái + Tôm + Mực + Kim châm + Cải thìa | Cam |
| 14 | Nấm + Bò + Nấm hương + Kim châm + Đậu hũ chiên | Dưa hấu + Đá |

## Board hiện tại

H = hidden;N = nhóm nối;ô bị che không chứa đĩa riêng.

| Hàng | Cột1 | Cột2 | Cột3 | Cột4 |
| --- | --- | --- | --- | --- |
| 1 | Xương ×1 N3 | Cá viên ×1 | Bắp ×2 | Cà chua ×1 |
| 2 | Tôm ×1 H | Kim châm ×1 | Nấm ×3 | Đậu hũ chiên ×2 |
| 3 | Nấm hương ×1 | Thái ×1 | Bò ×1 N3 | Mực ×1 |
| 4 | Cam ×1 H | Xương ×1 | Há cảo tôm ×1 | Dưa hấu ×2 |
| 5 | Cà chua ×1 H | Bò ×1 | Dứa ×1 H | Nấm ×1 |
| 6 | Bò ×1 H | Nấm hương ×1 | Cải thìa ×1 N1 | Cam ×1 H N1 |
| 7 | Thái ×1 | Tôm ×1 + Mực ×1 [đôi ngang] | Bị đĩa đôi che | Kim châm ×1 H |
| 8 | Xương ×1 | Cá viên ×1 H | Bắp ×1 H | Cải thìa ×2 |
| 9 | Dứa ×1 | Cà chua ×1 | Bò ×1 | Kim châm ×1 |
| 10 | Cam ×1 + Nấm hương ×1 [đôi dọc] | Đá ×2 | Nấm ×1 H | Thịt gà ×1 |
| 11 | Bị đĩa đôi che | Cải thìa ×2 | Dưa hấu ×1 | Xương ×1 H |
| 12 | Há cảo tôm ×1 | Bắp ×1 N2 | Dứa ×1 H N2 | Thái ×1 |
| 13 | Tôm ×1 H | Mực ×1 | Kim châm ×1 | Nấm ×1 |
| 14 | Cam ×1 | Nấm ×1 H | Bò ×1 | Nấm hương ×1 |
| 15 | Kim châm ×1 | Đậu hũ chiên ×1 | Dưa hấu ×1 | Đá ×1 H |

## Nhóm nối

- N1: C3 H6 ↔ C4 H6.
- N2: C2 H12 ↔ C3 H12.
- N3: C1 H1 ↔ C3 H3.

## Kiểm chứng

Hai bot giữ nguyên chính sách, mỗi bot100lượt:Codex 100/100;Claude 99/100. Không booster/hồi sinh. Cân bằng đúng từng nguyên liệu;kích thước giữ nguyên;verify-intro-mechanics kiểm tra hai hướng đĩa đôi,không nhóm ba,nối gần/xa và lấy trọn cặp xa không lấy đĩa nằm giữa.

Đã nhập và lưu bằng UI có đăng nhập,tải lại xác nhận64level. Dữ liệu mới đã đồng bộ sau reload;không tuyên bố đã chơi thủ công trọn lượt bản mới. Seed đã dùng trong hiệu chỉnh;đây là winrate mô hình bot,chưa được hiệu chuẩn bằng người thật.

[Báo cáo web](https://foodpop-level-studio.nguyentung92bg.chatgpt.site/studio/playtests/) · [Asset](../../../output/Level34/web-only/LevelConfig_34.asset).
