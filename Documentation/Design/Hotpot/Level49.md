# Level 49 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 16 hàng × 4 cột; 14 khách, 25 món, 68 phần, 61 đĩa gốc. 3 đĩa đôi, 5 nhóm nối (0 nhóm ba), 8 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Nấm + Thịt gà + Nấm hương | — |
| 2 | Gà + Thịt gà + Nấm hương | — |
| 3 | Xương + Há cảo tôm + Bắp | — |
| 4 | Thái + Tôm + Mực + Cá viên | Cam |
| 5 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi | Dứa |
| 6 | Gà + Thịt gà + Nấm hương | Dưa hấu |
| 7 | Xương + Há cảo tôm + Bắp + Thịt gà | Cam |
| 8 | Thái + Tôm + Mực + Cải thìa + Cá viên | Dứa |
| 9 | Nấm + Bò + Nấm hương | Dưa hấu |
| 10 | Gà + Thịt gà + Nấm hương + Bông cải | Cam |
| 11 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa | Dứa |
| 12 | Thái + Tôm + Mực | Dưa hấu + Đá |
| 13 | Nấm + Thịt gà + Nấm hương + Cải thìa + Đậu hũ chiên | Cam |
| 14 | Gà + Thịt gà + Nấm hương + Bắp + Đậu hũ chiên | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_49.asset](../../../output/Level49/web-only/LevelConfig_49.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
