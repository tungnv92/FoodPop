# Level 47 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 16 hàng × 4 cột; 14 khách, 25 món, 68 phần, 61 đĩa gốc. 3 đĩa đôi, 5 nhóm nối (0 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Thái + Tôm + Mực | — |
| 2 | Mala + Bò + Kim châm | — |
| 3 | Nấm + Thịt gà + Nấm hương + Cá hồi | — |
| 4 | Thái + Tôm + Mực + Kim châm + Cải thìa | Dứa |
| 5 | Mala + Bò + Kim châm | Dưa hấu |
| 6 | Nấm + Thịt gà + Nấm hương + Đậu hũ chiên | Cam |
| 7 | Thái + Tôm + Mực + Thanh cua + Udon | Dứa |
| 8 | Mala + Bò + Kim châm | Dưa hấu |
| 9 | Nấm + Thịt gà + Nấm hương + Kim châm | Cam |
| 10 | Thái + Tôm + Mực + Cải thìa + Cá viên | Dứa |
| 11 | Mala + Bò + Kim châm | Dưa hấu |
| 12 | Nấm + Thịt gà + Nấm hương + Udon | Cam + Đá |
| 13 | Thái + Tôm + Mực + Udon + Kim châm | Dứa |
| 14 | Mala + Bò + Kim châm + Cải thìa | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 99/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_47.asset](../../../output/Level47/web-only/LevelConfig_47.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
