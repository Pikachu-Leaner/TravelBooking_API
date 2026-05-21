using Microsoft.EntityFrameworkCore;
using TravelBooking.Model;

namespace TravelBooking.Data;

public class TravelBookingDbContext : DbContext
{
    public TravelBookingDbContext(DbContextOptions<TravelBookingDbContext> options) : base(options) { }

    // User & Access Management
    public DbSet<UserModel> Users { get; set; }
    public DbSet<RoleModel> Roles { get; set; }
    public DbSet<PermissionModel> Permissions { get; set; }
    public DbSet<RolePermissionModel> RolePermissions { get; set; }
    public DbSet<AccountSessionModel> AccountSessions { get; set; }
    public DbSet<OtpModel> Otps { get; set; }

    // Properties
    public DbSet<PropertyModel> Properties { get; set; }
    public DbSet<PropertyImageModel> PropertyImages { get; set; }

    // Travel & Extra Services
    public DbSet<TravelModel> Travels { get; set; }
    public DbSet<TravelImageModel> TravelImages { get; set; }
    public DbSet<ExtraServiceModel> ExtraServices { get; set; }

    // Bookings
    public DbSet<BookingModel> Bookings { get; set; }
    public DbSet<BookingPropertyModel> BookingProperties { get; set; }
    public DbSet<BookingTravelModel> BookingTravels { get; set; }
    public DbSet<BookingExtraServiceModel> BookingExtraServices { get; set; }

    // Payments
    public DbSet<PaymentMethodModel> PaymentMethods { get; set; }
    public DbSet<PaymentTransactionModel> PaymentTransactions { get; set; }
    public DbSet<TravelCreditModel> TravelCredits { get; set; }
    public DbSet<ReconcileRecordModel> ReconcileRecords { get; set; }

    // Messaging
    public DbSet<MessageThreadModel> MessageThreads { get; set; }
    public DbSet<ThreadParticipantModel> ThreadParticipants { get; set; }
    public DbSet<MessageModel> Messages { get; set; }
    public DbSet<QuickReplyModel> QuickReplies { get; set; }

    // Reviews & Comments
    public DbSet<ReviewModel> Reviews { get; set; }
    public DbSet<CommentModel> Comments { get; set; }

    // Trip Sharing
    public DbSet<TripInvitationModel> TripInvitations { get; set; }
    public DbSet<CoTravelerModel> CoTravelers { get; set; }

    // Promotions & Referrals
    public DbSet<PromotionModel> Promotions { get; set; }
    public DbSet<ReferralModel> Referrals { get; set; }

    // Engagement
    public DbSet<UserHistoryModel> UserHistories { get; set; }
    public DbSet<RankingTierModel> RankingTiers { get; set; }
    public DbSet<RewardPointModel> RewardPoints { get; set; }
    public DbSet<WishlistModel> Wishlists { get; set; }
    public DbSet<WishlistItemModel> WishlistItems { get; set; }
    public DbSet<NotificationPreferenceModel> NotificationPreferences { get; set; }

    // Support
    public DbSet<SupportTicketModel> SupportTickets { get; set; }
    public DbSet<FaqModel> Faqs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Unique constraints
        modelBuilder.Entity<UserModel>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<TravelCreditModel>().HasIndex(c => c.User_id).IsUnique();
        modelBuilder.Entity<PromotionModel>().HasIndex(p => p.Promo_code).IsUnique();
    }
}
