# Level 54 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 20 hàng × 3 cột; 12 khách, 21 món, 64 phần, 57 đĩa gốc. 3 đĩa đôi, 0 nhóm nối (0 nhóm ba), 7 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Cà chua + Bò + Kim châm | — |
| 2 | Thái + Tôm + Mực | — |
| 3 | Gà + Thịt gà + Nấm hương + Bắp + Đậu hũ chiên | — |
| 4 | Cà chua + Bò + Kim châm + Bắp | Dưa hấu |
| 5 | Thái + Tôm + Mực + Thanh cua + Udon | Cam |
| 6 | Gà + Thịt gà + Bắp + Udon + Cải thìa | Dứa |
| 7 | Cà chua + Bò + Kim châm + Cải thìa | Dưa hấu |
| 8 | Thái + Tôm + Mực + Cải thìa + Cá viên | Cam |
| 9 | Gà + Thịt gà + Nấm hương + Bắp + Đậu hũ chiên | Dứa |
| 10 | Cà chua + Bò + Kim châm + Bắp | Dưa hấu + Đá |
| 11 | Thái + Tôm + Mực + Udon + Kim châm | Cam |
| 12 | Gà + Thịt gà + Bắp + Udon + Cải thìa | Dứa + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_54.asset](../../../output/Level54/web-only/LevelConfig_54.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
