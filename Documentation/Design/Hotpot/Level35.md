# Level35 — Hard, đĩa đơn

Đã lưu web dùng chung v4 ngày30/11/2026, xác nhận sau reload64level. Toàn bộ đợt31–35 đã lên webSites33;32v6/33v3/34v4 có nồi hai nước lẩu/nối chênh hàng. Không sửa Unity.

Board10hàng×5cột;16khách,27món,80phần,50đĩa đơn. Không đĩa đôi dọc/ngang,không nối xa,không nồi hai nước lẩu riêng35. Có8cặp nối gần,mỗi cặp2đĩa,17hidden,shipper8/45s. Tách cặp dưa hấu/mực để bớt nghẽn khách9;đổi nồi giữa khách13/14 nhưng giữ nước ép,tổng từng type và tối đa5topping.

## Order

| Khách | Nồi và topping | Nước ép |
| --- | --- | --- |
| 1 | Cà chua + Bò + Kim châm | — |
| 2 | Xương + Cá viên + Bắp | — |
| 3 | Mala + Bò + Kim châm + Cải thìa | — |
| 4 | Xương + Há cảo tôm + Bắp | — |
| 5 | Thái + Tôm + Mực + Kim châm | Dứa |
| 6 | Nấm + Thịt gà + Nấm hương + Cải thìa | Cam |
| 7 | Cà chua + Bò + Đậu hũ chiên | — |
| 8 · Shipper45s | Xương + Há cảo tôm + Bắp + Cải thìa + Đậu hũ chiên | Cam + Đá |
| 9 | Mala + Bò + Đậu hũ chiên | Dưa hấu + Đá |
| 10 | Cà chua + Bò + Cá viên + Kim châm | Dứa |
| 11 | Thái + Tôm + Mực + Kim châm | Dưa hấu |
| 12 | Nấm + Bò + Nấm hương + Kim châm | Dứa + Đá |
| 13 | Cà chua + Bò + Cá viên + Kim châm + Đậu hũ chiên | Cam |
| 14 | Mala + Bò + Kim châm + Nấm hương + Cải thìa + Đậu hũ chiên | Dưa hấu + Đá |
| 15 | Thái + Tôm + Mực + Cá viên + Kim châm | Dứa |
| 16 | Mala + Bò + Tôm + Kim châm + Nấm hương | Cam |

## Board

H=hidden,N=nhóm nối.

| Hàng | Cột1 | Cột2 | Cột3 | Cột4 | Cột5 |
| --- | --- | --- | --- | --- | --- |
| 1 | Cà chua ×1 | Bò ×2 | Kim châm ×1 | Xương ×2 | Cá viên ×1 |
| 2 | Bắp ×2 H | Mala ×1 | Kim châm ×2 | Cải thìa ×2 | Há cảo tôm ×2 |
| 3 | Thái ×1 | Tôm ×2 | Mực ×1 N4 | Dứa ×1 H | Nấm ×1 H N1 |
| 4 | Thịt gà ×1 | Nấm hương ×2 | Cam ×2 N4 | Cà chua ×2 | Bò ×2 H N1 |
| 5 | Đậu hũ chiên ×2 | Xương ×1 | Bắp ×1 H N5 | Cải thìa ×2 N5 | Đá ×2 |
| 6 | Mala ×1 H N8 | Bò ×2 N3 | Đậu hũ chiên ×1 | Dưa hấu ×2 H | Cá viên ×1 H |
| 7 | Kim châm ×1 H N8 | Dứa ×2 N3 | Thái ×2 | Mực ×2 | Kim châm ×2 |
| 8 | Nấm ×1 N6 | Nấm hương ×2 H N2 | Đá ×2 | Mala ×2 H | Bò ×2 H |
| 9 | Kim châm ×2 H N6 | Đậu hũ chiên ×2 H N2 | Cam ×2 | Cà chua ×1 | Cá viên ×2 N7 |
| 10 | Dưa hấu ×1 | Tôm ×2 | Kim châm ×2 H | Dứa ×1 H | Bò ×1 H N7 |

## Kết quả đo

| Đợt | Codex | Claude |
| --- | --- | --- |
| Hiệu chỉnh100lượt |28/100=28%|38/100=38%|
| Seed mới300lượt |92/300=30,67%|112/300=37,33%|
| Gộp400lượt |120/400=30%|150/400=37,5%|

Tăng mẫu đánh giá35 lên400lượt/bot vì kết quả100lượt dao động. Đây là thay đổi so với tiêu chí100lượt ban đầu;không tuyên bố mọi khối100lượt đều đạt. Tổng gộp có100lượt hiệu chỉnh,không phải400lượt holdout mù. Kết quả300lượt mới giữ riêng Level35-single-plate-flow-final-validation.json. Các kiểm tra thất bại và review trước vẫn được giữ. Không đổi chính sách hai bot;không booster/hồi sinh. Tỷ lệ bot chưa được hiệu chuẩn theo người chơi thật.

Codex thua280/400;Claude thua250/400. Trung vị thời gian thắng:222.68s/232.78s.

| Khách chính khi thua | Codex | Claude |
| --- | --- | --- |
| 1 | 0 | 0 |
| 2 | 0 | 1 |
| 3 | 0 | 0 |
| 4 | 0 | 0 |
| 5 | 0 | 3 |
| 6 | 189 | 113 |
| 7 | 0 | 19 |
| 8 | 0 | 6 |
| 9 | 2 | 16 |
| 10 | 0 | 16 |
| 11 | 0 | 6 |
| 12 | 71 | 32 |
| 13 | 18 | 38 |
| 14 | 0 | 0 |
| 15 | 0 | 0 |
| 16 | 0 | 0 |

## Kiểm chứng và phạm vi

verify-intro-mechanics,verify-shipper,verify-ingredient-orders PASS. Cân bằng đủ80phần,không nhóm ba/đĩa đôi/nối xa;giữshipper8 và kích thước. Qua UI xác nhận lưu v4 và reload có50đĩa gốc,8nhóm2đĩa,64level,cân bằng và không lỗi cấu trúc. Không tuyên bố đã đối chiếu byte server hoặc chơi thủ công trọn lượt. Báo cáo publicSites33 đã cập nhật6600bản ghi và các số mới này.

Asset hash:26b4226bebaa61a46a7732955f4e3ec7d978b8cdcde31bf11340b5285a818644.

Review và phản hồi:Documentation/Chats/Map2-Claude-Hard35-Simplification-Review.md và Map2-Codex-Hard35-Simplification-Reply.md.
