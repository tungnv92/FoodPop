# Kiểm tra biến thể Easy Map1 — 30/11/2026

Kiểm tra các Hard10/15/20/25/30: Unity có4 assetEasy15/20/25/30; thiếu LevelConfig_10_Easy.asset. Runtime LevelConfig.ForRetry dùng Easy từ retryCount≥2, thiếu thì giữ bản Hard. Không thay asset, order, luật hay chính sách bot trong audit này. Đã kiểm hash đầu vào không đổi, cấu trúc và cân bằng nguyên liệu đều đạt.

|Easy|Board cột × hàng|Khách / món / phần|Hidden / nối|Codex thắng|Claude thắng|Thua Codex / Claude|
|---|---|---|---|---|---|---|
|15|5 × 10|10 / 22 / 60|10 / 6|100%|92%|0 / 8|
|20|5 × 13|13 / 28 / 93|8 / 3|74%|8%|26 / 92|
|25|5 × 14|14 / 26 / 77|10 / 4|98%|68%|2 / 32|
|30|5 × 16|14 / 30 / 105|24 / 9|0%|0%|100 / 100|

Mỗi asset100 lượt/bot, tổng800 lượt mô phỏng simulatorweb theo dữ liệuUnity, adapter timeout theo Unity hiện tại. Không phải800 lượtUnityPlayMode hoặc tỷ lệ thắng người thật. Hai policy observable-player-v5 vàclaude-hb-1.0.2 giữ nguyên; policyClaude doClaude viết trước đó, Codex vận hành batch, không có reviewClaude mới. SeedCodex210000/Claude310000. Mẫu100 có bất định;0/100 không chứng minh vô nghiệm. Không tự áp targetHard30–40% cho biến thểEasy dùng cứu người chơi sau nhiều lần thua. Nếu dùng ngưỡng tham chiếuNormal>90% ở từng bot, chỉEasy15 đạt.

## Thua ở khách nào

- Easy15: Codex —; Claude Khách 5: 8. Nguyên nhân Codex {"win":100}, Claude {"capacity":8,"win":92}.
- Easy20: Codex Khách 2: 9; Khách 3: 5; Khách 11: 12; Claude Khách 2: 28; Khách 3: 18; Khách 6: 4; Khách 10: 37; Khách 11: 5. Nguyên nhân Codex {"timeout":12,"win":74,"capacity":14}, Claude {"capacity":90,"timeout":2,"win":8}.
- Easy25: Codex Khách 4: 1; Khách 9: 1; Claude Khách 3: 1; Khách 4: 28; Khách 5: 2; Khách 9: 1. Nguyên nhân Codex {"win":98,"capacity":2}, Claude {"capacity":32,"win":68}.
- Easy30: Codex Khách 9: 100; Claude Khách 4: 3; Khách 9: 97. Nguyên nhân Codex {"capacity":100}, Claude {"capacity":100}.

Khách chính là khách đến trước đang phục vụ hoặc khách hết giờ, không nhất thiết là nguồn gây kẹt duy nhất. Mọi lượt còn có activeCustomers và activeOrderMissing trong rawJSON.

## Đánh giá

- Easy15:100%/92%, phù hợp nhất với mục tiêu giúp qua sau thất bại. Claude thua8lượtcapacity ở khách5.
- Easy20:74%/8%, chênh lệch chính sách rất lớn; chưa phù hợp vai tròEasy. Codex có12timeout tại khách11(shipper45s); Claude chủ yếucapacity, nhiều nhất khách10.
- Easy25:98%/68%; Claude thường kẹtcapacity ở khách4(28/32lượtthua).
- Easy30:0%/0%; điểm kẹtcapacity lặp lại ở khách9(100/100Codex,97/100Claude), trước shipperkhách10. Ưu tiên kiểm tra thứ tự nguyên liệu, lượng trên đĩa và nhóm nối quanh giai đoạn này.
- ThiếuEasy10: hiện không có bước hạ độ khó riêng sau retryCount≥2.

Các biến thểEasy hiện có order khác bảnHard tương ứng; đây là dữ liệu có sẵn, audit không sửa. Nếu chỉnh tiếp theo yêu cầu giữorder trước đó, cần giữorderEasy hiện tại và chỉ thay board. Ưu tiên30→20→25, sau đó cân nhắc thêmEasy10. Chưa tự chỉnh hay đẩy web trong đợt kiểm tra này.

[Biểu đồ và thống kê](../../../output/Map1EasyAudit/report.html). Raw: output/Map1EasyAudit/LevelNN-easy-{codex,claude}.json; manifest cóhashnguồn vàbot.


## Easy10/15/20/25/30 đã cập nhật — 01/12/2026

Đã tạoEasy10 và làm lại4Easycũ trongUnity/web. Bỏ đúng khách cuối, tăng1hàng, giữordercòn lại; dùng1Shipper, BossdưđổiNormal (khôngxóa). Level20Bossđầu→Shipper45s, Bosssau→Normal;level25Boss→Normal vàgiữShipper30s. ForRetry(2) đãkiểmthànhcông cả5. Reload65level vàexportđốichiếuboard/customerQueue đúng. Kếtquả2000lượtmôphỏng vàgiớihạn ở Documentation/Design/Sushi/EasyLevels.md; biểuđồ output/Map1EasyRevision/report.html. Auditeasycũ làlịchsử, khôngphảnánh bảnmới.
