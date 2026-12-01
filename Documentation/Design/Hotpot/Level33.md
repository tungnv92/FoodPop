# Level 33 — Normal

Bản web dùng chung v3, cập nhật30/11/2026. Phạm vi đợt chỉnh:31–35;36–60 giữ nguyên. Không sửa Unity.

Board 10 hàng ×4 cột;13 khách,22 món,55 phần,35 đĩa gốc. Có1 đĩa đôi dọc và1 đĩa đôi ngang. 2 nhóm nối, mọi nhóm đúng2 đĩa;10 hidden. Từ32 giới thiệu nồi hai nước lẩu, vẫn tính một món. Công thức/board đã cân bằng lại theo asset hiện tại;giữ kích thước.

Nồi hai nước lẩu xuất hiện ở khách 9,12. Hai nước lẩu nằm chung một nồi;không phải hai món. Topping chỉ nhận sau khi cả hai nước đã tới.

## Order

| Khách | Nồi và topping | Nước ép |
| --- | --- | --- |
| 1 | Xương + Cá viên + Bắp | — |
| 2 | Cà chua + Bò + Kim châm | — |
| 3 | Nấm + Bò + Kim châm | Cam |
| 4 | Thái + Tôm + Mực | Dưa hấu |
| 5 | Cà chua + Bò + Đậu hũ chiên | Dứa |
| 6 | Xương + Cá viên + Bắp | Cam |
| 7 | Nấm + Đậu hũ chiên + Nấm hương + Cải thìa | Dưa hấu + Đá |
| 8 | Thái + Tôm + Mực | Dứa |
| 9 | Cà chua + Nấm + Bò + Kim châm | — |
| 10 | Nấm + Thịt gà + Nấm hương | Cam + Đá |
| 11 | Xương + Há cảo tôm + Bắp | Dưa hấu |
| 12 | Cà chua + Nấm + Bò + Kim châm | — |
| 13 | Thái + Tôm + Mực + Kim châm | Dứa + Đá |

## Board hiện tại

H = hidden;N = nhóm nối;ô bị che không chứa đĩa riêng.

| Hàng | Cột1 | Cột2 | Cột3 | Cột4 |
| --- | --- | --- | --- | --- |
| 1 | Xương ×1 N2 | Cá viên ×1 | Bắp ×2 | Cà chua ×2 |
| 2 | Tôm ×2 H | Kim châm ×2 H | Nấm ×2 H | Cam ×2 H |
| 3 | Thái ×2 | Bò ×2 H N2 | Mực ×2 | Dưa hấu ×1 |
| 4 | Bò ×1 N1 | Đậu hũ chiên ×2 N1 | Dứa ×2 | Xương ×1 |
| 5 | Cá viên ×1 | Cải thìa ×1 | Nấm ×3 H | Nấm hương ×2 |
| 6 | Dưa hấu ×2 H | Đá ×1 | Kim châm ×2 | Cà chua ×2 |
| 7 | Bò ×1 | — | Thịt gà ×1 | — |
| 8 | Cam ×1 + Đá ×2 [đôi ngang] | Bị đĩa đôi che | Xương ×1 | Há cảo tôm ×1 |
| 9 | Bắp ×1 | — | Bò ×1 H | Kim châm ×1 + Dứa ×1 [đôi dọc] H |
| 10 | Thái ×1 H | Tôm ×1 | Mực ×1 | Bị đĩa đôi che |

## Nhóm nối

- N1: C1 H4 ↔ C2 H4.
- N2: C1 H1 ↔ C2 H3.

## Kiểm chứng

Hai bot giữ nguyên chính sách, mỗi bot100lượt:Codex 99/100;Claude 91/100. Không booster/hồi sinh. Cân bằng đúng từng nguyên liệu;kích thước giữ nguyên;verify-intro-mechanics kiểm tra hai hướng đĩa đôi,không nhóm ba,nối gần/xa và lấy trọn cặp xa không lấy đĩa nằm giữa.

Đã nhập và lưu bằng UI có đăng nhập,tải lại xác nhận64level. Dữ liệu mới đã đồng bộ sau reload;không tuyên bố đã chơi thủ công trọn lượt bản mới. Seed đã dùng trong hiệu chỉnh;đây là winrate mô hình bot,chưa được hiệu chuẩn bằng người thật.

[Báo cáo web](https://foodpop-level-studio.nguyentung92bg.chatgpt.site/studio/playtests/) · [Asset](../../../output/Level33/web-only/LevelConfig_33.asset).
