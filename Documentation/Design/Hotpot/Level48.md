# Level 48 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 15 hàng × 4 cột; 12 khách, 21 món, 64 phần, 60 đĩa gốc. 0 đĩa đôi, 0 nhóm nối (0 nhóm ba), 13 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Gà + Thịt gà + Nấm hương | — |
| 2 | Xương + Há cảo tôm + Bắp | — |
| 3 | Cà chua + Cá viên + Bắp + Kim châm + Tôm | — |
| 4 | Mala + Bò + Kim châm + Đậu hũ chiên | Dưa hấu |
| 5 | Gà + Thịt gà + Nấm hương + Bông cải + Udon | Cam |
| 6 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên + Nấm hương | Dứa |
| 7 | Cà chua + Bò + Kim châm + Cải thìa | Dưa hấu |
| 8 | Mala + Bò + Kim châm + Cải thìa + Đậu hũ chiên | Cam |
| 9 | Gà + Thịt gà + Nấm hương + Bắp + Đậu hũ chiên | Dứa |
| 10 | Xương + Há cảo tôm + Bắp + Đậu hũ chiên | Dưa hấu + Đá |
| 11 | Cà chua + Bò + Đậu hũ chiên + Bắp + Tôm | Cam |
| 12 | Mala + Bò + Kim châm + Cá viên + Cải thìa | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_48.asset](../../../output/Level48/web-only/LevelConfig_48.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
