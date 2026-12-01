# Level 53 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 16 hàng × 4 cột; 14 khách, 25 món, 68 phần, 64 đĩa gốc. 0 đĩa đôi, 5 nhóm nối (0 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Xương + Cá viên + Bắp | — |
| 3 | Nấm + Thịt gà + Nấm hương + Kim châm | — |
| 4 | Gà + Thịt gà + Nấm hương + Bắp + Đậu hũ chiên | Dứa |
| 5 | Mala + Bò + Kim châm | Dưa hấu |
| 6 | Xương + Cá viên + Bắp + Nấm hương | Cam |
| 7 | Nấm + Đậu hũ chiên + Nấm hương + Cá hồi + Kim châm | Dứa |
| 8 | Gà + Thịt gà + Nấm hương | Dưa hấu |
| 9 | Mala + Bò + Kim châm + Đậu hũ chiên | Cam |
| 10 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà | Dứa |
| 11 | Nấm + Bò + Nấm hương | Dưa hấu |
| 12 | Gà + Thịt gà + Nấm hương + Bông cải | Cam + Đá |
| 13 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên | Dứa |
| 14 | Xương + Cá viên + Bắp + Nấm hương | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 99/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_53.asset](../../../output/Level53/web-only/LevelConfig_53.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
