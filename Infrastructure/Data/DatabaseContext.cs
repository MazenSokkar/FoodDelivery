using Core.Entities;
using Infrastructure.Config;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public class DatabaseContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<AddressType> AddressTypes => Set<AddressType>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Favourite> Favourites => Set<Favourite>();
        public DbSet<Ingredient> Ingredients => Set<Ingredient>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<ItemImage> ItemImages => Set<ItemImage>();
        public DbSet<ItemSize> ItemSizes => Set<ItemSize>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
        public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<PaymentProvider> PaymentProviders => Set<PaymentProvider>();
        public DbSet<Restaurant> Restaurants => Set<Restaurant>();
        public DbSet<RestaurantBranch> RestaurantBranches => Set<RestaurantBranch>();
        public DbSet<RestaurantImage> RestaurantImages => Set<RestaurantImage>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Size> Sizes => Set<Size>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Wallet> Wallets => Set<Wallet>();
        public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ItemConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(WalletConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(WalletTransactionConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AddressConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CartConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CartItemConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CategoryConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConversationConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FavouriteConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MessageConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderItemConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderStatusHistoryConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PaymentMethodConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestaurantConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReviewConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ItemSizeConfiguration).Assembly);
        }
    }
}
