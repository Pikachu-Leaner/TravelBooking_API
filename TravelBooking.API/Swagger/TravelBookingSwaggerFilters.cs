using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TravelBooking.API.Swagger;

public static class TravelBookingApiGroups
{
    public static readonly (string Tag, string Description)[] OrderedGroups =
    {
        ("Authentication", "Quản lý đăng ký, đăng nhập, đăng xuất, OTP, đặt lại mật khẩu và cấp lại JWT token cho người dùng."),
        ("User", "Quản lý hồ sơ cá nhân, lịch sử xem, tùy chọn thông báo, vai trò và quyền truy cập người dùng."),
        ("Booking", "Quản lý vòng đời đặt chỗ: tạo booking, xem chi tiết, hủy, hoàn tất và quản lý người đi cùng."),
        ("Property", "Quản lý nơi lưu trú: tạo listing, tìm kiếm, cập nhật trạng thái, hình ảnh và thông tin chỗ ở."),
        ("Travel", "Quản lý gói du lịch/chuyến đi: tạo, tìm kiếm, cập nhật lịch trình, giá và trạng thái gói travel."),
        ("Extra services", "Quản lý dịch vụ bổ sung như đưa đón sân bay, bữa ăn, thuê xe, tour riêng và các tiện ích cộng thêm."),
        ("Payment", "Quản lý phương thức thanh toán, giao dịch, xác nhận thanh toán, hoàn tiền và ví travel credit."),
        ("Wishlist", "Quản lý danh sách yêu thích cho property, travel và extra service; hỗ trợ thêm/xóa mục yêu thích."),
        ("Promotions & Referrals", "Quản lý mã khuyến mãi, chiến dịch giảm giá, giới thiệu bạn bè và theo dõi trạng thái referral."),
        ("Rewards & Ranking", "Quản lý điểm thưởng, hạng thành viên, điểm tích lũy và lịch sử cộng/trừ điểm."),
        ("Support", "Quản lý ticket hỗ trợ, FAQ, phản hồi xử lý và trạng thái chăm sóc khách hàng."),
        ("Review & Comment", "Quản lý đánh giá, bình luận, phản hồi của người dùng cho booking, property và travel."),
        ("Messaging", "Quản lý hội thoại, tin nhắn, người tham gia thread và quick reply giữa các người dùng."),
        ("Trip Sharing", "Quản lý chia sẻ chuyến đi, lời mời tham gia, co-traveler và phân chia chi phí."),
    };

    public static string ResolveTag(string controllerName) => controllerName switch
    {
        "Auth" => "Authentication",
        "User" or "Role" => "User",
        "Booking" => "Booking",
        "Property" => "Property",
        "Travel" => "Travel",
        "ExtraService" => "Extra services",
        "Payment" or "PaymentMethod" => "Payment",
        "Wishlist" => "Wishlist",
        "Promo" or "Referral" => "Promotions & Referrals",
        "Reward" => "Rewards & Ranking",
        "Support" => "Support",
        "Review" => "Review & Comment",
        "Message" => "Messaging",
        "Trip" => "Trip Sharing",
        _ => controllerName
    };

    public static string? DescriptionFor(string tag) => OrderedGroups.FirstOrDefault(x => x.Tag == tag).Description;
}

public sealed class TravelBookingDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        swaggerDoc.Tags = TravelBookingApiGroups.OrderedGroups
            .Select(x => new OpenApiTag { Name = x.Tag, Description = x.Description })
            .ToList();

        var orderedPaths = new OpenApiPaths();
        foreach (var group in TravelBookingApiGroups.OrderedGroups)
        {
            var prefix = "/" + group.Tag
                .Replace(" & ", "-")
                .Replace(" ", "-");
            foreach (var path in swaggerDoc.Paths.Where(p => p.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).OrderBy(p => p.Key))
                orderedPaths.Add(path.Key, path.Value);
        }
        foreach (var path in swaggerDoc.Paths.OrderBy(p => p.Key))
            if (!orderedPaths.ContainsKey(path.Key)) orderedPaths.Add(path.Key, path.Value);
        swaggerDoc.Paths = orderedPaths;
    }
}

public sealed class TravelBookingOperationFilter : IOperationFilter
{
    private const string Json = "application/json";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var controller = context.ApiDescription.ActionDescriptor.RouteValues.TryGetValue("controller", out var c) ? c ?? string.Empty : string.Empty;
        var tag = TravelBookingApiGroups.ResolveTag(controller);
        operation.Tags = new List<OpenApiTag> { new() { Name = tag } };

        var method = (context.ApiDescription.HttpMethod ?? "GET").ToUpperInvariant();
        var path = "/" + (context.ApiDescription.RelativePath ?? string.Empty).Split('?')[0];
        var actionName = context.ApiDescription.ActionDescriptor.RouteValues.TryGetValue("action", out var a) ? a : null;
        var xmlSummary = operation.Summary;
        operation.Summary = $"{method} {path} - {xmlSummary ?? actionName ?? "Thực thi chức năng"}";

        var majorDescription = TravelBookingApiGroups.DescriptionFor(tag);
        operation.Description = $"{tag}: {majorDescription}\n\nChức năng này sẽ chạy nghiệp vụ {actionName ?? method} cho nhóm {tag}, kiểm tra dữ liệu đầu vào, gọi tầng Service/Repository/Data tương ứng và trả kết quả JSON thống nhất.";

        // Theo yêu cầu: phần Parameters luôn không có dữ liệu.
        operation.Parameters = new List<OpenApiParameter>();

        if (operation.RequestBody != null)
        {
            operation.RequestBody.Required = true;
            operation.RequestBody.Description = $"Khi chạy, API sẽ nhận JSON đầu vào, validate theo model, xử lý nghiệp vụ {actionName ?? method}, ghi/đọc dữ liệu qua Service và trả về ApiResponse dạng JSON.";
            operation.RequestBody.Content = OnlyJson(operation.RequestBody.Content);
            foreach (var item in operation.RequestBody.Content)
            {
                item.Value.Example = ExampleForRequest(context.SchemaRepository.Schemas, item.Value.Schema?.Reference?.Id);
            }
        }

        EnsureResponses(operation, method, context);
        foreach (var response in operation.Responses)
        {
            response.Value.Description = DescriptionForStatus(response.Key, response.Value.Description);
            response.Value.Content = OnlyJson(response.Value.Content);
            foreach (var media in response.Value.Content)
                media.Value.Example = ExampleForResponse(response.Key, tag, actionName ?? method);
        }
    }

    private static OpenApiObject ExampleForRequest(IDictionary<string, OpenApiSchema> schemas, string? schemaId)
    {
        return schemaId switch
        {
            "UserM" => new OpenApiObject { ["user_id"] = new OpenApiString("usr_001"), ["email"] = new OpenApiString("customer@example.com"), ["first_name"] = new OpenApiString("Nguyen"), ["last_name"] = new OpenApiString("An"), ["phone"] = new OpenApiString("0901234567"), ["image_url"] = new OpenApiString("https://cdn.example.com/avatar.jpg"), ["role_id"] = new OpenApiString("role_customer") },
            "BookingM" => new OpenApiObject { ["booking_id"] = new OpenApiString("bk_001"), ["user_id"] = new OpenApiString("usr_001"), ["booking_date"] = new OpenApiString("2026-05-21T10:00:00Z"), ["check_in_date"] = new OpenApiString("2026-06-01T14:00:00Z") },
            "PropertyM" => new OpenApiObject { ["property_id"] = new OpenApiString("prop_001"), ["hoster_id"] = new OpenApiString("usr_host_001"), ["property_name"] = new OpenApiString("Sea View Apartment"), ["address"] = new OpenApiString("Da Nang, Viet Nam") },
            "TravelM" => new OpenApiObject { ["travel_id"] = new OpenApiString("trv_001"), ["hoster_id"] = new OpenApiString("usr_host_001"), ["travel_name"] = new OpenApiString("Da Nang City Tour"), ["description"] = new OpenApiString("One day private tour") },
            "ExtraServiceM" => new OpenApiObject { ["service_id"] = new OpenApiString("svc_001"), ["service_name"] = new OpenApiString("Airport pickup"), ["price"] = new OpenApiDouble(25), ["status"] = new OpenApiString("ACTIVE") },
            "PaymentTransactionM" => new OpenApiObject { ["transaction_id"] = new OpenApiString("pay_001"), ["booking_id"] = new OpenApiString("bk_001"), ["amount"] = new OpenApiDouble(150), ["status"] = new OpenApiString("PAID") },
            "PaymentMethodM" => new OpenApiObject { ["method_id"] = new OpenApiString("pm_001"), ["user_id"] = new OpenApiString("usr_001"), ["method_type"] = new OpenApiString("VISA"), ["is_default"] = new OpenApiBoolean(true) },
            "WishlistM" => new OpenApiObject { ["wishlist_id"] = new OpenApiString("wl_001"), ["user_id"] = new OpenApiString("usr_001"), ["name"] = new OpenApiString("Summer trip"), ["is_shared"] = new OpenApiBoolean(false) },
            "PromotionM" => new OpenApiObject { ["promotion_id"] = new OpenApiString("promo_001"), ["code"] = new OpenApiString("SUMMER20"), ["discount_percent"] = new OpenApiInteger(20), ["status"] = new OpenApiString("ACTIVE") },
            "ReferralM" => new OpenApiObject { ["referral_id"] = new OpenApiString("ref_001"), ["referrer_user_id"] = new OpenApiString("usr_001"), ["referred_email"] = new OpenApiString("friend@example.com"), ["status"] = new OpenApiString("PENDING") },
            "RewardPointM" => new OpenApiObject { ["reward_point_id"] = new OpenApiString("rw_001"), ["user_id"] = new OpenApiString("usr_001"), ["points"] = new OpenApiInteger(100), ["reason"] = new OpenApiString("BOOKING_COMPLETED") },
            "SupportTicketM" => new OpenApiObject { ["ticket_id"] = new OpenApiString("sup_001"), ["user_id"] = new OpenApiString("usr_001"), ["subject"] = new OpenApiString("Payment issue"), ["description"] = new OpenApiString("Need help with payment confirmation") },
            "ReviewM" => new OpenApiObject { ["review_id"] = new OpenApiString("rv_001"), ["booking_id"] = new OpenApiString("bk_001"), ["rating"] = new OpenApiInteger(5), ["content"] = new OpenApiString("Great experience") },
            "MessageM" => new OpenApiObject { ["message_id"] = new OpenApiString("msg_001"), ["thread_id"] = new OpenApiString("th_001"), ["sender_id"] = new OpenApiString("usr_001"), ["content"] = new OpenApiString("Hello, is this property available?") },
            "TripInvitationM" => new OpenApiObject { ["invitation_id"] = new OpenApiString("inv_001"), ["booking_id"] = new OpenApiString("bk_001"), ["invitee_email"] = new OpenApiString("friend@example.com"), ["status"] = new OpenApiString("PENDING") },
            "OtpM" => new OpenApiObject { ["email"] = new OpenApiString("customer@example.com"), ["otp_code"] = new OpenApiString("123456"), ["otp_type"] = new OpenApiString("PASSWORD_RESET") },
            "AccountSessionM" => new OpenApiObject { ["refresh_token"] = new OpenApiString("jwt-refresh-token") },
            _ => new OpenApiObject { ["id"] = new OpenApiString("sample_001"), ["name"] = new OpenApiString("Sample value"), ["status"] = new OpenApiString("ACTIVE") }
        };
    }

    private static OpenApiObject ExampleForResponse(string status, string tag, string action)
    {
        var ok = status is "200" or "201";
        IOpenApiAny data = ok
            ? new OpenApiObject { ["id"] = new OpenApiString("sample_001"), ["status"] = new OpenApiString("ACTIVE"), ["created_at"] = new OpenApiString("2026-05-21T10:00:00Z") }
            : new OpenApiNull();
        IOpenApiAny errors = ok
            ? new OpenApiArray()
            : new OpenApiArray { new OpenApiString("Detailed error message") };

        return new OpenApiObject
        {
            ["statusCode"] = new OpenApiInteger(int.TryParse(status, out var code) ? code : 200),
            ["message"] = new OpenApiString(ok ? $"{tag} {action} processed successfully" : DescriptionForStatus(status, "Error")),
            ["data"] = data,
            ["errors"] = errors
        };
    }

    private static void EnsureResponses(OpenApiOperation operation, string method, OperationFilterContext context)
    {
        if (!operation.Responses.ContainsKey("200") && !operation.Responses.ContainsKey("201"))
        {
            operation.Responses[method == "POST" ? "201" : "200"] = new OpenApiResponse { Description = method == "POST" ? "Created" : "OK" };
        }
        foreach (var code in new[] { "400", "401", "403", "404", "409", "500" })
            if (!operation.Responses.ContainsKey(code)) operation.Responses[code] = new OpenApiResponse { Description = DescriptionForStatus(code, string.Empty) };
    }

    private static Dictionary<string, OpenApiMediaType> OnlyJson(IDictionary<string, OpenApiMediaType>? content)
    {
        OpenApiMediaType media;
        if (content != null && content.TryGetValue(Json, out var existing)) media = existing;
        else media = new OpenApiMediaType();
        return new Dictionary<string, OpenApiMediaType> { [Json] = media };
    }

    private static string DescriptionForStatus(string status, string? current) => status switch
    {
        "200" => "200 OK - Yêu cầu chạy thành công, dữ liệu trả về đúng theo model trong code.",
        "201" => "201 Created - Tạo dữ liệu mới thành công và trả về bản ghi vừa tạo.",
        "400" => "400 Bad Request - JSON đầu vào không hợp lệ hoặc thiếu dữ liệu bắt buộc.",
        "401" => "401 Unauthorized - Thiếu token, token sai hoặc phiên đăng nhập hết hạn.",
        "403" => "403 Forbidden - Người dùng đã đăng nhập nhưng không có quyền chạy chức năng này.",
        "404" => "404 Not Found - Không tìm thấy tài nguyên theo yêu cầu.",
        "409" => "409 Conflict - Dữ liệu bị trùng hoặc xung đột trạng thái nghiệp vụ.",
        "500" => "500 Internal Server Error - Lỗi hệ thống hoặc lỗi xử lý ngoài dự kiến ở server.",
        _ => string.IsNullOrWhiteSpace(current) ? "Response trả về dạng application/json." : current!
    };
}
