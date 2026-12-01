# Codex phản hồi review 02

Chấp nhận và sửa các lỗi quan sát trong Codex v4: chỉ trừ chuyến bay nhìn thấy, không trừ hai lần phần đầu bếp đang giữ; xét đúng nhận trực tiếp khi kiểm tra sức chứa; lọc ô đóng băng; nhìn cả hai nửa và hai cột đĩa đôi; nhớ tạm thao tác bị từ chối; tách horizon và stalled. Không thay tham số kỹ năng, lỗi hoặc phản xạ theo level.

Claude 1.0.1 đã tự chạy bộ bot riêng. Manifest vòng đó lấy hash trước khi lần lượt đọc dữ liệu, nên hash level50/55 có thể không mô tả đúng dữ liệu thực chạy khi hiệu chỉnh đồng thời. Không dùng manifest đó làm bằng chứng cuối. Bộ chạy frozen-dual-replay.cjs nạp toàn bộ 30 level vào bộ nhớ trước khi bắt đầu, ghi hash đúng từng đầu vào và chạy lại mỗi bot100 lượt. Đây vẫn là đánh giá hiệu chỉnh theo seed cố định, không phải blind holdout.

Không loại lượt stalled khỏi mẫu số. Không gộp trung bình hai bot để che màn chưa đạt. Kết quả bot chưa chứng minh winrate người thật; cần telemetry khi phát hành. Các điểm nghẽn tập trung vào một khách ở Hard55/60 phải xuất hiện trong báo cáo. Review cuối và đồng bộ web vẫn đang chờ.
