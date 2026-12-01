# Level 57 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 20 hàng × 4 cột; 16 khách, 29 món, 86 phần, 76 đĩa gốc. 4 đĩa đôi, 7 nhóm nối (0 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Thái + Tôm + Mực | — |
| 2 | Gà + Thịt gà + Nấm hương | — |
| 3 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa | — |
| 4 | Mala + Bò + Kim châm | Dưa hấu |
| 5 | Thái + Tôm + Mực + Cải thìa + Cá viên | Cam |
| 6 | Gà + Thịt gà + Nấm hương + Bắp + Đậu hũ chiên | Dứa |
| 7 | Xương + Há cảo tôm + Bắp + Thịt gà | Dưa hấu |
| 8 | Mala + Bò + Kim châm + Cá viên + Cải thìa | Cam |
| 9 | Thái + Tôm + Mực + Kim châm + Cải thìa | Dứa |
| 10 | Gà + Thịt gà + Nấm hương + Cải thìa | Dưa hấu |
| 11 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa | Cam |
| 12 | Mala + Bò + Kim châm + Tôm + Cá viên | Dứa + Đá |
| 13 | Thái + Tôm + Mực + Udon | Dưa hấu |
| 14 | Gà + Thịt gà + Nấm hương + Bông cải + Udon | Cam + Đá |
| 15 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa | Dứa |
| 16 | Mala + Bò + Kim châm + Nấm hương | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_57.asset](../../../output/Level57/web-only/LevelConfig_57.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
