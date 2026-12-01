# Level 45 — Hard

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 15 hàng × 5 cột; 16 khách, 29 món, 96 phần, 71 đĩa gốc. 4 đĩa đôi, 10 nhóm nối (2 nhóm ba), 21 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Cà chua + Bò + Đậu hũ chiên | — |
| 3 | Xương + Há cảo tôm + Bắp + Thịt gà + Cải thìa + Đậu hũ chiên | — |
| 4 | Thái + Tôm + Mực | Dưa hấu + Đá |
| 5 | Gà + Thịt gà + Bắp + Kim châm | Cam |
| 6 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên | Dứa + Đá |
| 7 | Cà chua + Bò + Kim châm + Bắp + Tôm + Cải thìa | Dưa hấu |
| 8 · Shipper 65s | Xương + Cá viên + Bắp + Cải thìa | Cam + Đá |
| 9 | Thái + Tôm + Mực + Thanh cua + Udon | Dứa |
| 10 | Gà + Thịt gà + Nấm hương + Cải thìa + Kim châm + Bắp | Dưa hấu + Đá |
| 11 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên + Nấm hương | Cam |
| 12 | Cà chua + Cá viên + Bắp + Kim châm | Dứa + Đá |
| 13 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên + Nấm hương | Dưa hấu |
| 14 | Thái + Tôm + Mực + Thanh cua + Udon + Kim châm | Cam + Đá |
| 15 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa |
| 16 | Mala + Bò + Kim châm + Cải thìa | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 30/100; Claude claude-hb-1.0.1: 37/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_45.asset](../../../output/Level45/web-only/LevelConfig_45.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
