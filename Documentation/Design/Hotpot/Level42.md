# Level 42 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 15 hàng × 4 cột; 12 khách, 21 món, 64 phần, 56 đĩa gốc. 4 đĩa đôi, 0 nhóm nối (0 nhóm ba), 0 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Gà + Thịt gà + Nấm hương | — |
| 2 | Mala + Bò + Kim châm | — |
| 3 | Thái + Tôm + Mực + Udon + Kim châm | — |
| 4 | Gà + Thịt gà + Bắp + Đậu hũ chiên | Dưa hấu |
| 5 | Mala + Bò + Kim châm + Đậu hũ chiên + Nấm hương | Cam |
| 6 | Thái + Tôm + Mực + Cá viên + Thanh cua | Dứa |
| 7 | Gà + Thịt gà + Nấm hương + Cải thìa | Dưa hấu |
| 8 | Mala + Bò + Kim châm + Cá viên + Cải thìa | Cam |
| 9 | Thái + Tôm + Mực + Kim châm + Cải thìa | Dứa |
| 10 | Gà + Thịt gà + Bắp + Đậu hũ chiên | Dưa hấu + Đá |
| 11 | Mala + Bò + Kim châm + Nấm hương + Tôm | Cam |
| 12 | Thái + Tôm + Mực + Thanh cua + Udon | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_42.asset](../../../output/Level42/web-only/LevelConfig_42.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
