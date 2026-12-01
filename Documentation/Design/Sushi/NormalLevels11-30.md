# Điều chỉnh board Normal Map1 level11–30 — 30/11/2026

Đã áp dụng và import Unity 11 board: 11,16,17,18,21,22,23,26,27,28,29. Chỉ đổi boardRows/boardColumns/ingredientBoard/dishLinks; so sánh toàn bộ dữ liệu ngoài board bằng deep equality trước khi ghi. Giữ nguyên order, thứ tự khách, tổng nguyên liệu, metadata và .meta GUID. Các Normal12/13/14/19/24 đã đạt giữ nguyên; Hard15/20/25/30 chưa chỉnh.

Sắp xếp nguyên liệu dễ tiếp cận hơn, giảm hidden/nối và chia nhỏ chồng nguyên liệu khi cần. Chỉ tăng hàng, giữ số cột.

|Level|Cột|Hàng cũ → mới|Hidden|Nối|Codex thắng/200|Claude thắng/200|
|---|---|---|---|---|---|---|
|11|4|8 → 8|0|0|194 (97%)|188 (94%)|
|16|3|15 → 16|2|2|200 (100%)|200 (100%)|
|17|4|14 → 16|0|0|200 (100%)|199 (99.5%)|
|18|4|15 → 17|4|0|193 (96.5%)|191 (95.5%)|
|21|4|15 → 16|0|0|200 (100%)|200 (100%)|
|22|4|23 → 23|3|2|200 (100%)|198 (99%)|
|23|4|15 → 23|2|2|200 (100%)|198 (99%)|
|26|3|27 → 27|4|2|200 (100%)|199 (99.5%)|
|27|4|21 → 24|3|2|200 (100%)|200 (100%)|
|28|5|19 → 19|3|2|193 (96.5%)|186 (93%)|
|29|4|20 → 22|2|2|199 (99.5%)|199 (99.5%)|

Mỗi màn 100 lượt chính +100 lượt seed mới cho mỗi bot; tổng4400 lượt trên các board đã sửa. Cả lượt chính và lượt mới đều >90% ở từng bot. Hai policy giữ nguyên: observable-player-v5 và claude-hb-1.0.2 do Claude viết trước đó; Codex chạy cả hai, chưa có review Claude mới. Đây là mô phỏng simulatorweb theo assetUnity, không phải winrate người thật hoặc4400 lượt UnityPlayMode. Seed chính có dùng chọn bố cục; lượt kiểm tra mới được ghi riêng, riêng11 đã chỉnh lại sau lượt kiểm tra đầu và dùng block mới khác. Không gọi các mẫu này là holdout mù. Chi tiết lịch sử trong manifest/calibration/validation-history.

Báo cáo biểu đồ và số thua theo khách: [report.html](../../../output/Map1NormalRevision/report.html); raw JSON và report-data.json cùng thư mục. Khách chính là khách đến trước đang phục vụ hoặc khách hết giờ, không khẳng định nguyên nhân duy nhất.

Trạng thái web: đã lưu đủ11 board lên server và tải lại64 level. Đã xuất lại cả11 asset sau reload, đối chiếu boardRows/boardColumns/ingredientBoard/dishLinks/customerQueue khớp dữ liệu upload. Upload lấy nguyên dữ liệu ngoài board từ web gốc để giữ order và metadata riêng của web; công thức/thứ tự khách khớp Unity. UnityMCP import đủ11 thành công.

Phiên bản web: 11:v10, 16:v16, 17:v11, 18:v7, 21:v9, 22:v24, 23:v17, 26:v9, 27:v8, 28:v8, 29:v13.
