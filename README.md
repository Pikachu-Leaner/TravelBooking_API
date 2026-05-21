# TravelBooking API

ASP.NET Core 8 Web API cho hệ thống Air BnB / Travel Booking.

## Major API order

Swagger được chỉnh theo đúng thứ tự:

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

Mỗi major có mô tả chức năng. Mỗi API con có format summary:

```text
METHOD /Tên-major/Tên-chức-năng-con - Giải thích chức năng con
```

Toàn bộ request body và response chỉ dùng:

```text
application/json
```

Phần `Parameters` trong Swagger đã được filter để không hiển thị tham số.

## Run local

```bash
dotnet restore TravelBooking_API.sln
dotnet build TravelBooking_API.sln
dotnet run --project TravelBooking.API/TravelBooking.API.csproj
```

Mở Swagger:

```text
http://localhost:5000/swagger
```

## Deploy Render

Xem file:

```text
RENDER_DEPLOYMENT_GUIDE.md
```

Repo đã có sẵn:

```text
Dockerfile
render.yaml
```
