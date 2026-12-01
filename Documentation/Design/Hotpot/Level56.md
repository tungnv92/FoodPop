# Level 56 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 22 hàng × 3 cột; 14 khách, 25 món, 71 phần, 66 đĩa gốc. 0 đĩa đôi, 0 nhóm nối (0 nhóm ba), 15 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Cà chua + Cá viên + Bắp | — |
| 2 | Nấm + Bò + Nấm hương | — |
| 3 | Gà + Thịt gà + Nấm hương + Bông cải | — |
| 4 | Cà chua + Cá viên + Bắp + Tôm + Cải thìa | Dứa |
| 5 | Nấm + Bò + Nấm hương | Dưa hấu |
| 6 | Gà + Thịt gà + Bắp + Kim châm | Cam |
| 7 | Cà chua + Cá viên + Bắp + Kim châm + Tôm | Dứa |
| 8 | Nấm + Bò + Nấm hương | Dưa hấu |
| 9 | Gà + Thịt gà + Nấm hương + Bông cải + Udon | Cam |
| 10 | Cà chua + Cá viên + Bắp + Tôm + Cải thìa | Dứa |
| 11 | Nấm + Bò + Nấm hương + Cải thìa | Dưa hấu |
| 12 | Gà + Thịt gà + Bắp + Kim châm + Đậu hũ chiên | Cam + Đá |
| 13 | Cà chua + Cá viên + Bắp + Kim châm + Tôm | Dứa |
| 14 | Nấm + Bò + Nấm hương + Cá hồi | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_56.asset](../../../output/Level56/web-only/LevelConfig_56.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
