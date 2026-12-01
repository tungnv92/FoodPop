# Level 59 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 30 hàng × 3 cột; 16 khách, 29 món, 96 phần, 90 đĩa gốc. 0 đĩa đôi, 0 nhóm nối (0 nhóm ba), 20 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Gà + Thịt gà + Bắp | — |
| 2 | Mala + Bò + Kim châm | — |
| 3 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm | — |
| 4 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi + Kim châm | Dứa |
| 5 | Gà + Thịt gà + Bắp + Đậu hũ chiên + Bông cải + Udon | Dưa hấu |
| 6 | Mala + Bò + Kim châm + Cá viên | Cam |
| 7 | Cà chua + Cá viên + Bắp + Tôm + Cải thìa | Dứa |
| 8 | Nấm + Bò + Nấm hương + Cải thìa + Đậu hũ chiên + Udon | Dưa hấu |
| 9 | Gà + Thịt gà + Bắp + Kim châm + Đậu hũ chiên + Bông cải | Cam |
| 10 | Mala + Bò + Kim châm + Tôm | Dứa |
| 11 | Cà chua + Bò + Kim châm + Bắp + Tôm | Dưa hấu |
| 12 | Nấm + Thịt gà + Nấm hương + Kim châm + Cải thìa + Đậu hũ chiên | Cam + Đá |
| 13 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa |
| 14 | Mala + Bò + Kim châm + Nấm hương | Dưa hấu + Đá |
| 15 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm | Cam |
| 16 | Nấm + Đậu hũ chiên + Nấm hương + Cá hồi + Kim châm + Cải thìa | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_59.asset](../../../output/Level59/web-only/LevelConfig_59.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
