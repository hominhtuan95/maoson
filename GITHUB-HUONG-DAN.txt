AUTO MAO SƠN – BUILD TRÊN GITHUB

1. Giải nén hai gói vào hai thư mục riêng.
2. Trên Windows có .NET 8 SDK, mở MoQuanTri.bat trong gói quản trị.
   Chọn 1 để xuất public.pem. Sao lưu private.pem theo đường dẫn công cụ hiển thị.
3. Chép public.pem vào cùng thư mục Music.csproj. Đưa nội dung gói ứng dụng,
   gồm thư mục .github, lên thư mục gốc repo GitHub.
4. Mở Actions > Build Auto Mao Son EXE > Run workflow. Sau khi build thành công,
   tải Auto-Mao-Son-Windows-x64, giải nén và chạy Music.exe. Giữ hai PNG cạnh EXE.
   Có thể chạy build.bat trên máy Windows để build tại chỗ.
5. Khách mở Music.exe, sao chép mã máy ở cửa sổ kích hoạt rồi gửi cho quản trị.
   Quản trị mở MoQuanTri.bat, chọn 2, dán mã máy và chọn thời hạn.
   Gửi toàn bộ dòng mã kích hoạt để khách dán vào ứng dụng.

Chỉ public.pem được đưa lên repo. Giữ riêng private.pem và gói quản trị.
Key được xác minh ngoại tuyến, gắn với mã máy, và bắt đầu tính hạn lúc cấp.
Bộ này không có chức năng thu hồi key qua mạng.
