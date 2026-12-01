# Level 39 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 18 hàng × 4 cột; 14 khách, 25 món, 77 phần, 72 đĩa gốc. 0 đĩa đôi, 6 nhóm nối (1 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Mala + Bò + Kim châm | — |
| 2 | Gà + Thịt gà + Nấm hương | — |
| 3 | Cà chua + Cá viên + Bắp + Tôm + Cải thìa | — |
| 4 | Thái + Tôm + Mực + Cá viên | Dưa hấu |
| 5 | Mala + Bò + Kim châm + Tôm + Cá viên | Cam |
| 6 | Gà + Thịt gà + Nấm hương + Bắp + Đậu hũ chiên | Dứa |
| 7 | Cà chua + Bò + Kim châm + Bắp | Dưa hấu |
| 8 | Thái + Tôm + Mực + Cải thìa + Cá viên | Cam |
| 9 | Mala + Bò + Kim châm + Nấm hương + Tôm | Dứa |
| 10 | Gà + Thịt gà + Nấm hương + Cải thìa + Kim châm | Dưa hấu |
| 11 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm | Cam |
| 12 | Thái + Tôm + Mực + Kim châm + Cải thìa | Dứa + Đá |
| 13 | Mala + Bò + Kim châm + Đậu hũ chiên + Nấm hương | Dưa hấu |
| 14 | Gà + Thịt gà + Nấm hương + Bông cải + Udon | Cam + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 99/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_39.asset](../../../output/Level39/web-only/LevelConfig_39.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
