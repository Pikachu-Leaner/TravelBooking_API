# Hướng dẫn deploy TravelBooking API lên Render

## 1. Nội dung đã chỉnh sửa

API đã được sắp xếp theo đúng thứ tự major:

1. Authentication
2. User
3. Booking
4. Property
5. Travel
6. Extra services
7. Payment
8. Wishlist
9. Promotions & Referrals
10. Rewards & Ranking
11. Support
12. Review & Comment
13. Messaging
14. Trip Sharing

Swagger/OpenAPI đã được cấu hình để:

- Mỗi major có tên và mô tả chức năng.
- Mỗi endpoint có dạng `METHOD /Tên-major/Tên-chức-năng-con - mô tả chức năng`.
- Phần `Parameters` không hiển thị tham số.
- `Request body` có phần mô tả API sẽ làm gì khi chạy.
- `Request body` chỉ dùng `application/json`.
- `Example Value | Schema` có ví dụ JSON theo model đầu vào.
- `Responses` có các status phổ biến: `200`, `201`, `400`, `401`, `403`, `404`, `409`, `500`.
- `Responses` chỉ dùng media type `application/json`.
- Swagger mở sẵn ở `/swagger`; root `/` tự chuyển hướng sang `/swagger`.

## 2. Chạy local trước khi deploy

Cài .NET 8 SDK, sau đó chạy:

```bash
cd TravelBooking
dotnet restore TravelBooking_API.sln
dotnet build TravelBooking_API.sln
dotnet run --project TravelBooking.API/TravelBooking.API.csproj
```

Mở Swagger:

```text
http://localhost:5000/swagger
```

Hoặc cổng khác tùy launch profile của máy bạn.

## 3. Biến môi trường cần cấu hình

Trong Render, vào phần **Environment** và thêm:

```text
ASPNETCORE_ENVIRONMENT=Production
Jwt__Issuer=TravelBookingAPI
Jwt__Audience=TravelBookingClient
Jwt__Key=<chuỗi bí mật ít nhất 32 ký tự>
ConnectionStrings__DefaultConnection=<SQL Server connection string>
```

Ví dụ connection string SQL Server:

```text
Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<database>;Persist Security Info=False;User ID=<user>;Password=<password>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

Không commit `Jwt__Key` hoặc connection string thật vào GitHub.

## 4. Deploy bằng Render Dashboard

1. Đẩy thư mục `TravelBooking` lên một GitHub/GitLab/Bitbucket repository.
2. Vào Render Dashboard.
3. Chọn **New +** → **Web Service**.
4. Kết nối repository chứa project này.
5. Ở phần runtime/language, chọn **Docker**.
6. Nếu Render hỏi Dockerfile Path, nhập:

```text
./Dockerfile
```

7. Thêm các biến môi trường ở mục 3.
8. Bấm **Create Web Service**.
9. Chờ build/deploy hoàn tất.
10. Mở URL Render cấp, ví dụ:

```text
https://travelbooking-api.onrender.com/swagger
```

## 5. Deploy bằng Blueprint `render.yaml`

Repo đã có sẵn file `render.yaml`.

1. Đẩy code lên GitHub/GitLab/Bitbucket.
2. Trong Render, chọn **New +** → **Blueprint**.
3. Chọn repository.
4. Render sẽ đọc `render.yaml` và tạo web service `travelbooking-api`.
5. Điền các biến có `sync: false`:
   - `Jwt__Key`
   - `ConnectionStrings__DefaultConnection`
6. Apply blueprint và chờ deploy.

## 6. Lưu ý cổng chạy trên Render

Render cấp biến môi trường `PORT`. File `Program.cs` đã được chỉnh để đọc `PORT` và bind vào:

```text
http://0.0.0.0:<PORT>
```

Vì vậy không cần hard-code cổng trong production.

## 7. Kiểm tra sau deploy

Sau khi deploy xong, kiểm tra các URL:

```text
https://<service-name>.onrender.com/
https://<service-name>.onrender.com/swagger
https://<service-name>.onrender.com/swagger/v1/swagger.json
```

Nếu `/swagger/v1/swagger.json` trả JSON và `/swagger` hiển thị tài liệu API thì deploy thành công.

## 8. Lỗi thường gặp

### Build fail vì thiếu biến môi trường

Kiểm tra đã thêm đủ:

```text
Jwt__Key
ConnectionStrings__DefaultConnection
```

### API không kết nối database

Kiểm tra connection string, firewall của SQL Server, username/password và tùy chọn `Encrypt=True`.

### Render báo không detect được port

Đảm bảo `Program.cs` còn đoạn đọc biến `PORT`, và Dockerfile chạy đúng `TravelBooking.API.dll`.

### Swagger không hiển thị đủ endpoint

Chạy lại local:

```bash
dotnet build TravelBooking_API.sln
dotnet run --project TravelBooking.API/TravelBooking.API.csproj
```

Sau đó kiểm tra lỗi compile hoặc route bị trùng.
