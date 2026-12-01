# Level 43 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 18 hàng × 4 cột; 14 khách, 25 món, 77 phần, 72 đĩa gốc. 0 đĩa đôi, 0 nhóm nối (0 nhóm ba), 16 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Gà + Thịt gà + Bắp | — |
| 2 | Cà chua + Cá viên + Bắp | — |
| 3 | Nấm + Bò + Nấm hương + Kim châm | — |
| 4 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà | Cam |
| 5 | Gà + Thịt gà + Bắp + Udon + Cải thìa | Dứa |
| 6 | Cà chua + Bò + Kim châm + Cải thìa | Dưa hấu |
| 7 | Nấm + Thịt gà + Nấm hương + Cá hồi + Kim châm | Cam |
| 8 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà | Dứa |
| 9 | Gà + Thịt gà + Bắp + Đậu hũ chiên + Bông cải | Dưa hấu |
| 10 | Cà chua + Bò + Đậu hũ chiên + Bắp + Tôm | Cam |
| 11 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi | Dứa |
| 12 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà | Dưa hấu + Đá |
| 13 | Gà + Thịt gà + Bắp + Kim châm + Đậu hũ chiên | Cam |
| 14 | Cà chua + Cá viên + Bắp + Kim châm + Tôm | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_43.asset](../../../output/Level43/web-only/LevelConfig_43.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
