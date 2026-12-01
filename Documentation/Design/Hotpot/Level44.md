# Level 44 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 20 hàng × 4 cột; 16 khách, 29 món, 86 phần, 77 đĩa gốc. 3 đĩa đôi, 7 nhóm nối (0 nhóm ba), 10 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Thái + Tôm + Mực | — |
| 3 | Xương + Cá viên + Bắp + Nấm hương | — |
| 4 | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi | Dứa |
| 5 | Mala + Bò + Kim châm | Dưa hấu |
| 6 | Thái + Tôm + Mực + Udon + Kim châm | Cam |
| 7 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà | Dứa |
| 8 | Nấm + Bò + Nấm hương + Cải thìa | Dưa hấu |
| 9 | Mala + Bò + Kim châm + Nấm hương + Tôm | Cam |
| 10 | Thái + Tôm + Mực + Thanh cua + Udon | Dứa |
| 11 | Xương + Cá viên + Bắp + Nấm hương | Dưa hấu |
| 12 | Nấm + Thịt gà + Nấm hương + Kim châm + Cải thìa | Cam + Đá |
| 13 | Mala + Bò + Kim châm + Đậu hũ chiên + Nấm hương | Dứa |
| 14 | Thái + Tôm + Mực + Cá viên | Dưa hấu + Đá |
| 15 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà | Cam |
| 16 | Nấm + Đậu hũ chiên + Nấm hương + Cá hồi + Kim châm | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_44.asset](../../../output/Level44/web-only/LevelConfig_44.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
