# Level 60 — Hard

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 20 hàng × 5 cột; 16 khách, 29 món, 110 phần, 94 đĩa gốc. 6 đĩa đôi, 16 nhóm nối (4 nhóm ba), 33 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Cà chua + Bò + Đậu hũ chiên | — |
| 3 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi + Kim châm | — |
| 4 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa + Đậu hũ chiên | Dưa hấu + Đá |
| 5 | Thái + Tôm + Mực + Udon + Kim châm + Cải thìa | Cam |
| 6 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa + Đá |
| 7 | Mala + Bò + Kim châm + Đậu hũ chiên + Nấm hương + Tôm | Dưa hấu |
| 8 · Shipper 60s | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm + Bắp | Cam + Đá |
| 9 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi + Kim châm | Dứa |
| 10 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên + Nấm hương + Thịt gà | Dưa hấu + Đá |
| 11 | Thái + Tôm + Mực + Kim châm + Cải thìa + Cá viên | Cam |
| 12 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa + Đá |
| 13 | Mala + Bò + Kim châm + Nấm hương + Tôm + Cá viên | Dưa hấu |
| 14 · Shipper 60s | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm + Bắp | Cam + Đá |
| 15 | Nấm + Đậu hũ chiên + Nấm hương + Cá hồi + Kim châm + Cải thìa | Dứa |
| 16 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa + Đậu hũ chiên | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 34/100; Claude claude-hb-1.0.1: 37/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_60.asset](../../../output/Level60/web-only/LevelConfig_60.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
