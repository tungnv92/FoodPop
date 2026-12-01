# Level 58 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 20 hàng × 5 cột; 16 khách, 29 món, 106 phần, 94 đĩa gốc. 6 đĩa đôi, 9 nhóm nối (0 nhóm ba), 13 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Thái + Tôm + Mực | — |
| 2 | Gà + Thịt gà + Bắp | — |
| 3 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên + Nấm hương | — |
| 4 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm + Bắp | Cam |
| 5 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi + Kim châm | Dứa |
| 6 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa + Đậu hũ chiên | Dưa hấu |
| 7 | Thái + Tôm + Mực + Udon + Kim châm + Cải thìa | Cam |
| 8 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa |
| 9 | Mala + Bò + Kim châm + Đậu hũ chiên + Nấm hương + Tôm | Dưa hấu |
| 10 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm + Bắp | Cam |
| 11 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi + Kim châm | Dứa |
| 12 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên + Nấm hương + Thịt gà | Dưa hấu + Đá |
| 13 | Thái + Tôm + Mực + Kim châm + Cải thìa + Cá viên | Cam |
| 14 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa + Đá |
| 15 | Mala + Bò + Kim châm + Nấm hương + Tôm + Cá viên | Dưa hấu |
| 16 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm + Bắp | Cam + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 97/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_58.asset](../../../output/Level58/web-only/LevelConfig_58.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
