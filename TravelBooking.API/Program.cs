using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TravelBooking.API.Swagger;
using TravelBooking.Data;
using TravelBooking.Repository;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service;
using TravelBooking.Service.Abstract;

var builder = WebApplication.CreateBuilder(args);
var renderPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(renderPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{renderPort}");
}


// ── Database ─────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<TravelBookingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Repositories ──────────────────────────────────────────────────────────────
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<ITravelRepository, TravelRepository>();
builder.Services.AddScoped<IExtraServiceRepository, ExtraServiceRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
builder.Services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>();
builder.Services.AddScoped<ITravelCreditRepository, TravelCreditRepository>();
builder.Services.AddScoped<IMessageThreadRepository, MessageThreadRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<ITripInvitationRepository, TripInvitationRepository>();
builder.Services.AddScoped<ICoTravelerRepository, CoTravelerRepository>();
builder.Services.AddScoped<IPromotionRepository, PromotionRepository>();
builder.Services.AddScoped<IReferralRepository, ReferralRepository>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IWishlistItemRepository, WishlistItemRepository>();
builder.Services.AddScoped<IRewardPointRepository, RewardPointRepository>();
builder.Services.AddScoped<ISupportTicketRepository, SupportTicketRepository>();
builder.Services.AddScoped<IFaqRepository, FaqRepository>();

// ── Services ──────────────────────────────────────────────────────────────────
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPropertyService, PropertyService>();
builder.Services.AddScoped<ITravelService, TravelService>();
builder.Services.AddScoped<IExtraServiceService, ExtraServiceService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<ITripSharingService, TripSharingService>();
builder.Services.AddScoped<IPromotionService, PromotionService>();
builder.Services.AddScoped<IEngagementService, EngagementService>();
builder.Services.AddScoped<ISupportService, SupportService>();

// ── JWT Authentication ────────────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"] ?? "SuperSecretKey_ChangeInProduction_32chars!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// ── Swagger / OpenAPI ─────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.ResolveConflictingActions(a => a.First()); // safety net for ambiguous routes
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Air BnB / Travel Booking API",
        Version = "v1",
        Description = "API được sắp xếp theo 14 major: Authentication, User, Booking, Property, Travel, Extra services, Payment, Wishlist, Promotions & Referrals, Rewards & Ranking, Support, Review & Comment, Messaging, Trip Sharing. Tất cả request/response dùng application/json."
    });
    c.DocumentFilter<TravelBookingDocumentFilter>();
    c.OperationFilter<TravelBookingOperationFilter>();
    c.TagActionsBy(api =>
    {
        var controllerName = api.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller) ? controller ?? string.Empty : string.Empty;
        return new[] { TravelBookingApiGroups.ResolveTag(controllerName) };
    });
    c.OrderActionsBy(apiDesc =>
    {
        var controllerName = apiDesc.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller) ? controller ?? string.Empty : string.Empty;
        var tag = TravelBookingApiGroups.ResolveTag(controllerName);
        var index = Array.FindIndex(TravelBookingApiGroups.OrderedGroups, g => g.Tag == tag);
        return $"{(index < 0 ? 99 : index):D2}_{apiDesc.RelativePath}";
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token. Example: Bearer eyJhbGci..."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddControllers();

var app = builder.Build();

// ── Swagger — always on (not locked to Development) ───────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Travel Booking API v1");
    c.RoutePrefix = "swagger"; // visit: https://localhost:7080/swagger
});

// Redirect root "/" → "/swagger" for convenience
app.MapGet("/", () => Results.Redirect("/swagger")).AllowAnonymous();


app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
