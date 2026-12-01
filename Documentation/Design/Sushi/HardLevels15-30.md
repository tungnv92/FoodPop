# Điều chỉnh Hard Map1 — 30/11/2026

Chỉ điều chỉnh board của15/20/25/30. Giữ nguyên dữ liệu ngoài board, toàn bộ order, thứ tự khách, loại khách và timeServe. Easy và các Normal giữ nguyên.

|Level|Cột|Hàng cũ → mới|Hidden / nối|Main Codex / Claude|Seed mới Codex / Claude|Gộp Codex / Claude|
|---|---|---|---|---|---|---|
|15|5|10 → 16|3 / 5|35% / 33%|36% / 37%|35.5% / 35%|
|20|5|13 → 24|4 / 2|36% / 36%|44% / 29%|40% / 32.5%|
|25|5|16 → 19|7 / 0|40% / 33%|40% / 38%|40% / 35.5%|
|30|5|16 → 23|13 / 2|34% / 33%|26% / 28%|30% / 30.5%|

Hai policy giữ nguyênobservable-player-v5 vàclaude-hb-1.0.2, Codex chạy cảhai; policyClaude doClaude viết trước đây, chưa có reviewClaude mới. Simulatorweb dùng luật Boss timeout đối chiếuUnity; đây không phải lượtUnityPlayMode hay tỷ lệ người thật. Seed chính dùng hiệu chỉnh; seed mới riêng mỗi ứng viên, lưu cả lịch sử ứng viên bị loại. Không gọi đây là kiểm tra mù. Targetgộp30–40% ở từngbot; mẫu mới100lượt chấp nhận25–45% vì bất định mẫu. Không dùng thay đổi kỹ năng bot để đạt ngưỡng.

[Biểu đồ và thống kê khách khi thua](../../../output/Map1HardRevision/report.html). Mọi record trong report-data.json, nguồn/hash trongmanifest.json, lịch sử hiệu chỉnh trongLevelNN-development.jsonl.


## Áp dụng và kiểm chứng

Đã import4 assetUnity quaMCP thànhcông:15=5×16,20=5×24,25=5×19,30=5×23. Hashnguồn trướcghi khớpmanifest; toànbộ dữliệu ngoài board so sánh chínhxác, .meta khôngđổi. Mọi levelasset khác trongUnity sohash trước/sau đều khôngđổi. Kiểm1600record đúng sốlượt/wins/hash/seedduynhất. KhôngresetPlayMode/profile, chưa chơi kiểmtrực tiếp4màn trongUnity.

Đã lưuweb15v9,20v21,25v24,30v21; reload64level rồi export4asset để so chínhxác board vàcustomerQueue vớiupload. Uploadgiữ dữliệu khách/metadatawebgốc; côngthức, thứtự, loại, thời gian khách khớpUnity. Khôngdeploy thay runtimeweb. CatalogwebBoss timeoutfalse làkhácbiệt đãbiết ởauditcũ; rateđãđo bằngadaptertheoUnity, không khẳngđịnhwebBoss hiện đãsửa.

## Level 15 — đổi thứ tự khách và thời gian Shipper, 01/12/2026

Trong Unity và web v11 đã đổi chỗ khách 8 với khách 11 (Shipper từ vị trí 11 lên vị trí 8) và tăng `timeServe` của Shipper từ 45 lên 60 s. Board, order và loại khách giữ nguyên. Tỷ lệ bot của level 15 ở trên đo với bản cũ, chưa đo lại. `15_Easy` cũng đổi, xem [EasyLevels.md](EasyLevels.md).

## Level 25 — loại khách và thứ tự, 01/12/2026

Unity và web v27: không còn Boss; một Shipper 60 s (order 3 món `1,12,24` / `1,10,24` / `1,4,24`) đứng thứ 11 sau khi đổi chỗ khách 11 và 16. Board và order từng khách giữ nguyên. Tỷ lệ bot của level 25 ở trên đo với bản cũ, chưa đo lại; chưa chơi thử trong Unity.

## Level 20 và 30 — loại khách, 01/12/2026

Unity khớp web 20 v25 và 30 v22. 20: không còn Boss (khách 13, 14 thành khách thường), khách 12 thành Shipper 60 s. 30: Shipper khách 10 tăng từ 45 lên 60 s. Board và order giữ nguyên; tỷ lệ bot ở trên đo với bản cũ, chưa đo lại.
