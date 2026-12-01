# Level 46 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 15 hàng × 4 cột; 12 khách, 21 món, 64 phần, 60 đĩa gốc. 0 đĩa đôi, 0 nhóm nối (0 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Cà chua + Bò + Đậu hũ chiên | — |
| 2 | Xương + Há cảo tôm + Bắp | — |
| 3 | Gà + Thịt gà + Nấm hương + Cải thìa | — |
| 4 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm | Cam |
| 5 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà | Dứa |
| 6 | Gà + Thịt gà + Bắp + Đậu hũ chiên | Dưa hấu |
| 7 | Cà chua + Bò + Đậu hũ chiên + Bắp + Tôm | Cam |
| 8 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên + Nấm hương | Dứa |
| 9 | Gà + Thịt gà + Nấm hương + Cải thìa | Dưa hấu |
| 10 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm | Cam + Đá |
| 11 | Xương + Cá viên + Bắp + Cải thìa + Đậu hũ chiên | Dứa |
| 12 | Gà + Thịt gà + Bắp + Đậu hũ chiên + Bông cải | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_46.asset](../../../output/Level46/web-only/LevelConfig_46.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
