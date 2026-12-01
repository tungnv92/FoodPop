# Level 52 — Normal

Bản web dùng chung v1, ngày27/11/2026. Chỉ web; không sửa Unity.

Board 18 hàng × 3 cột; 12 khách, 21 món, 58 phần, 54 đĩa gốc. 0 đĩa đôi, 0 nhóm nối (0 nhóm ba), 12 ô hidden.

Mỗi khách một nồi, tối đa một ly; topping phù hợp vị lẩu, tối đa5 topping. Đĩa đôi có từ36; lẩu gà giới thiệu ở38;58 và60 dùng đủ6 loại lẩu. Các màn khác xoay vòng tập con để giảm lặp.

## Order

| Khách | Nồi và topping | Đồ uống |
| --- | --- | --- |
| 1 | Cà chua + Bò + Đậu hũ chiên | — |
| 2 | Thái + Tôm + Mực | — |
| 3 | Xương + Cá viên + Bắp | — |
| 4 | Cà chua + Bò + Đậu hũ chiên + Cá viên | Cam |
| 5 | Thái + Tôm + Mực + Cải thìa + Cá viên | Dứa |
| 6 | Xương + Há cảo tôm + Bắp | Dưa hấu |
| 7 | Cà chua + Bò + Đậu hũ chiên + Bắp | Cam |
| 8 | Thái + Tôm + Mực + Udon + Kim châm | Dứa |
| 9 | Xương + Cá viên + Bắp | Dưa hấu |
| 10 | Cà chua + Bò + Đậu hũ chiên + Cá viên + Kim châm | Cam + Đá |
| 11 | Thái + Tôm + Mực + Cá viên + Thanh cua | Dứa |
| 12 | Xương + Há cảo tôm + Bắp + Thịt gà | Dưa hấu + Đá |

## Kiểm chứng

Cân bằng chính xác theo từng loại; không lỗi Core.analyze. Codex observable-player-v4: 100/100; Claude claude-hb-1.0.1: 100/100. Không booster/hồi sinh. Đây là kết quả bot theo seed hiệu chỉnh cố định, chưa phải winrate người thật. Toàn bộ lượt, khách tại lúc thua, thời gian, review và khoảng Wilson95% ở [báo cáo](../../../output/Map2Playtests/report.html).

Dữ liệu chính xác: [LevelConfig_52.asset](../../../output/Level52/web-only/LevelConfig_52.asset). Chỉ công thức khớp metadata hiện có mới có prefab ảnh nồi hoàn chỉnh; công thức mới vẫn dùng ingredientOrders, không gán GUID giả.
