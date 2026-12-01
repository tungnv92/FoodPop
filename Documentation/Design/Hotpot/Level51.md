# Level 51 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 16 hàng × 4 cột; 14 khách, 25 món, 68 phần, 60 đĩa gốc. 4 đĩa đôi, 0 nhóm nối (0 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Gà + Thịt gà + Nấm hương | — |
| 3 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi | — |
| 4 | Mala + Bò + Kim châm | Dưa hấu |
| 5 | Gà + Thịt gà + Bắp + Kim châm | Cam |
| 6 | Nấm + Đậu hũ chiên + Nấm hương + Cải thìa + Udon | Dứa |
| 7 | Mala + Bò + Kim châm | Dưa hấu |
| 8 | Gà + Thịt gà + Nấm hương + Bông cải | Cam |
| 9 | Nấm + Đậu hũ chiên + Nấm hương + Cá hồi + Kim châm | Dứa |
| 10 | Mala + Bò + Kim châm | Dưa hấu |
| 11 | Gà + Thịt gà + Bắp + Kim châm | Cam |
| 12 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi | Dứa + Đá |
| 13 | Mala + Bò + Kim châm | Dưa hấu |
| 14 | Gà + Thịt gà + Nấm hương + Bông cải + Udon | Cam + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 98/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_51.asset](../../../output/Level51/web-only/LevelConfig_51.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
