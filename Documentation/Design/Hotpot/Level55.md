# Level 55 — Hard

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 14 hàng × 5 cột; 16 khách, 29 món, 90 phần, 66 đĩa gốc. 4 đĩa đôi, 9 nhóm nối (2 nhóm ba), 20 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Cà chua + Cá viên + Bắp | — |
| 3 | Nấm + Bò + Nấm hương + Đậu hũ chiên | — |
| 4 | Thái + Tôm + Mực + Thanh cua + Udon | Cam + Đá |
| 5 | Gà + Thịt gà + Bắp + Udon + Cải thìa + Kim châm | Dứa |
| 6 | Mala + Bò + Kim châm | Dưa hấu + Đá |
| 7 | Cà chua + Bò + Đậu hũ chiên + Cá viên | Cam |
| 8 · Shipper 65s | Nấm + Đậu hũ chiên + Nấm hương + Udon + Cá hồi | Dứa + Đá |
| 9 | Thái + Tôm + Mực + Thanh cua + Udon + Kim châm | Dưa hấu |
| 10 | Gà + Thịt gà + Nấm hương | Cam + Đá |
| 11 | Mala + Bò + Kim châm + Cải thìa | Dứa |
| 12 | Cà chua + Bò + Kim châm + Cải thìa + Đậu hũ chiên | Dưa hấu + Đá |
| 13 | Nấm + Thịt gà + Nấm hương + Đậu hũ chiên + Udon + Cá hồi | Cam |
| 14 | Thái + Tôm + Mực | Dứa + Đá |
| 15 | Gà + Thịt gà + Bắp + Đậu hũ chiên | Dưa hấu |
| 16 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên + Nấm hương | Cam + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 35/100; Claude claude-hb-1.0.1: 35/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_55.asset](../../../output/Level55/web-only/LevelConfig_55.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
