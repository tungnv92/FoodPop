# Level 36 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 15 hàng × 4 cột; 12 khách, 21 món, 64 phần, 58 đĩa gốc. 2 đĩa đôi, 0 nhóm nối (0 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Cà chua + Bò + Kim châm | — |
| 2 | Xương + Há cảo tôm + Bắp | — |
| 3 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi | — |
| 4 | Thái + Tôm + Mực + Udon | Dưa hấu |
| 5 | Cà chua + Bò + Đậu hũ chiên + Bắp + Tôm | Cam |
| 6 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên + Nấm hương | Dứa |
| 7 | Nấm + Bò + Nấm hương + Đậu hũ chiên | Dưa hấu |
| 8 | Thái + Tôm + Mực + Thanh cua + Udon | Cam |
| 9 | Cà chua + Cá viên + Bắp + Kim châm + Tôm | Dứa |
| 10 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên | Dưa hấu + Đá |
| 11 | Nấm + Thịt gà + Nấm hương + Cải thìa + Đậu hũ chiên | Cam |
| 12 | Thái + Tôm + Mực + Cá viên + Thanh cua | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_36.asset](../../../output/Level36/web-only/LevelConfig_36.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
