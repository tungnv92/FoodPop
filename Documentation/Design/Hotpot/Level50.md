# Level 50 — Hard

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 14 hàng × 5 cột; 16 khách, 29 món, 100 phần, 66 đĩa gốc. 4 đĩa đôi, 12 nhóm nối (3 nhóm ba), 25 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Nấm + Bò + Nấm hương | — |
| 3 | Xương + Cá viên + Bắp + Cải thìa | — |
| 4 | Thái + Tôm + Mực + Thanh cua + Udon | Dứa + Đá |
| 5 | Gà + Thịt gà + Nấm hương + Cải thìa + Kim châm + Bắp | Dưa hấu |
| 6 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên + Nấm hương | Cam + Đá |
| 7 | Nấm + Đậu hũ chiên + Nấm hương + Cải thìa | Dứa |
| 8 · Shipper 57s | Xương + Há cảo tôm + Bắp + Đậu hũ chiên + Nấm hương | Dưa hấu + Đá |
| 9 | Thái + Tôm + Mực + Thanh cua + Udon + Kim châm | Cam |
| 10 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa + Đá |
| 11 | Mala + Bò + Kim châm + Cải thìa | Dưa hấu |
| 12 | Nấm + Thịt gà + Nấm hương + Cải thìa + Đậu hũ chiên | Cam + Đá |
| 13 | Xương + Cá viên + Bắp + Nấm hương + Thịt gà + Cải thìa | Dứa |
| 14 | Thái + Tôm + Mực + Thanh cua + Udon + Kim châm | Dưa hấu + Đá |
| 15 | Gà + Thịt gà + Nấm hương + Bông cải + Udon | Cam |
| 16 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên + Nấm hương | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 38/100; Claude claude-hb-1.0.1: 36/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_50.asset](../../../output/Level50/web-only/LevelConfig_50.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
