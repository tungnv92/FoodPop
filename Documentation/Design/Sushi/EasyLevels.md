# Easy Map1 — 01/12/2026

Đã tạoEasy10 và làm lạiEasy15/20/25/30 từ bảnHard hiện tại. Chỉ bỏ khách cuối mỗi màn; giữ chính xác order, prefab món và thứ tự của khách còn lại. Nếu đã cóShipper thì giữShipper và đổiBoss thànhNormal; nếu chưa cóShipper thì đổiBoss đầu thànhShipper giữtimeServe, Boss còn lại thànhNormal. Không xóa thêmBoss. Cả5màn có mộtShipper và không cóBoss. Board tăng đúng một hàng, giữ5cột; nguyên liệu cân bằng theo order sau khi bỏ khách cuối. Các bảnchốt không cóhidden/nối, đĩa đơn tốiđa2phần.

|Easy|Board cột × hàng|Khách|Phần nguyên liệu|Shipper số / thời gian|Codex gộp|Claude gộp|
|---|---|---|---|---|---|---|
|10|5 × 11|13|80|12 / 45s|95.5%|92%|
|15|5 × 17|11|75|11 / 45s|98%|93%|
|20|5 × 25|14|108|13 / 45s|97.5%|96%|
|25|5 × 20|15|83|15 / 30s|98%|93.5%|
|30|5 × 24|13|103|10 / 45s|97%|90.5%|

## Phương pháp

Mỗi màn100 lượt chính +100seed mới mỗi bot, tổng2000record đo lại trực tiếp từasset đãexport cuối, hashkhớp. Policy observable-player-v5 vàclaude-hb-1.0.2 giữ nguyên; Codex chạy cảhai, policyClaude viết độc lập trướcđây, không có reviewClaude mới. Simulatorweb theo luậtUnity; không phải2000lượtPlayMode hay winratengườithật. Target>90% ở từngbot trênmẫu gộp200; từngkhối100 códaođộng (Easy10Claude seedmới88%,Easy30Claude87%). Đã dùng cácmẫu để chọnbố cục, không gọi holdoutmù. Khôngbooster/hồi sinh hoặcđổi kỹnăngbot. Lịch sử pháttriển bao gồm cácquytắc khách đãbị thaythế; chỉmanifestaccepted/raw hiện tại dùngbáocáo cuối.

## Kiểm chứng

AssetUnitygiữ.metadataGUID4Easycũ; Easy10mớiđượcUnitytạo.meta. Import cả5thànhcông vàMCPkiểmHard.ForRetry(2) trảđúngEasy. Assert mọiassetlevel khác (Hard/Normal/Map2) hashkhôngđổi. Chưa chơi trực tiếp5màn trongUnity. Xuấtweb từHardgốc giữ metadataweb, áp đúngquytắc khách/board; lưu10Easyv1,15v3,20v6,25v5,30v6. Reload65level,export5bảnservervàso chínhxácboard/customerQueue; ordersemanticweb/Unitykhớp.

[Biểu đồ vàthua theo khách](../../../output/Map1EasyRevision/report.html); report-data.json chứa mọi lượt vàcặp khách đangphục vụ. Kháchchính làkhách đếntrước hoặc hếtgiờ khi thua, khôngchứngminh nguyênnhân duynhất.

## 15_Easy — đổi thứ tự khách và thời gian Shipper, 01/12/2026

Trong Unity và web v4: đổi chỗ khách 8 với khách 11, Shipper lên vị trí 8 và `timeServe` tăng từ 45 lên 60 s. Board và order từng khách giữ nguyên. Bảng trên (11 / 45s, 98% / 93%) là số đo bản cũ, chưa đo lại; chưa chơi thử trong Unity. Bản Hard 15 đổi cùng thứ tự và Shipper cũng 60 s.

## 20_Easy, 25_Easy, 30_Easy — loại khách, 01/12/2026

Unity khớp web 20_Easy v9, 25_Easy v6, 30_Easy v7. 20_Easy: Shipper 60 s ở khách 12 (trước là khách 13, 45 s). **25_Easy không còn Shipper**, nên quy tắc cả 5 màn có một Shipper ở trên không còn đúng cho màn này. 30_Easy: Shipper khách 10 tăng từ 45 lên 60 s. Board và order giữ nguyên; số đo bot ở trên là bản cũ, chưa đo lại.
