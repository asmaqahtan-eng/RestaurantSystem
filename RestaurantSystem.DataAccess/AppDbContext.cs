using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<EmployeeProfile> EmployeeProfiles => Set<EmployeeProfile>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Table> Tables => Set<Table>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // المفتاح الأساسي المركب لجدول UserRoles (يمنع تكرار الدور للمستخدم)
        modelBuilder.Entity<UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        // One-to-One: كل مستخدم له ملف موظف واحد فقط
        modelBuilder.Entity<EmployeeProfile>()
            .HasIndex(ep => ep.UserId)
            .IsUnique();

        // One-to-One: كل طلب له دفعة واحدة فقط
        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.OrderId)
            .IsUnique();

        // قيم الحقول الدقيقة للأسعار والمبالغ
        modelBuilder.Entity<MenuItem>()
            .Property(m => m.Price)
            .HasPrecision(10, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(10, 2);

        // منع حذف الفئة إذا كان فيها أصناف
        modelBuilder.Entity<MenuItem>()
            .HasOne(m => m.Category)
            .WithMany(c => c.MenuItems)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // منع حذف الصنف إذا كان موجوداً في طلبات سابقة
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.MenuItem)
            .WithMany(m => m.OrderItems)
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // اسم الدور فريد، فلا يتكرر دور Admin مثلاً
        modelBuilder.Entity<Role>()
            .HasIndex(r => r.Name)
            .IsUnique();

        // اسم المستخدم والبريد فريدان
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // منع الحذف المتسلسل: حذف الطاولة أو الزبون لا يحذف الطلبات أو الحجوزات تلقائياً
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Table)
            .WithMany(t => t.Orders)
            .HasForeignKey(o => o.TableId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Table)
            .WithMany(t => t.Reservations)
            .HasForeignKey(r => r.TableId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Customer)
            .WithMany(c => c.Reservations)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Role>().HasData(
    new Role { Id = 1, Name = "Admin" },
    new Role { Id = 2, Name = "Manager" },
    new Role { Id = 3, Name = "Cashier" },
    new Role { Id = 4, Name = "Chef" },
    new Role { Id = 5, Name = "Employee" }
);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "قهوة", Description = "مشروبات القهوة الساخنة" },
            new Category { Id = 2, Name = "حلويات", Description = "قطع حلوى وكيك طازجة" },
            new Category { Id = 3, Name = "مشروبات باردة", Description = "عصائر ومشروبات مثلجة" }
        );

        modelBuilder.Entity<MenuItem>().HasData(
    new MenuItem { Id = 1, Name = "قهوة لاتيه", Price = 12.50m, CategoryId = 1 },
    new MenuItem { Id = 2, Name = "إسبريسو", Price = 5.00m, CategoryId = 1 },
    new MenuItem { Id = 3, Name = "كابتشينو", Price = 9.00m, CategoryId = 1 },
    new MenuItem { Id = 4, Name = "تشيز كيك", Price = 15.00m, CategoryId = 2 },
    new MenuItem { Id = 5, Name = "كيكة شوكولاتة", Price = 14.00m, CategoryId = 2 },
    new MenuItem { Id = 6, Name = "عصير برتقال", Price = 10.00m, CategoryId = 3 }
);

        modelBuilder.Entity<Table>().HasData(
    new Table { Id = 1, TableNumber = 1, Seats = 2, Status = "Available" },
    new Table { Id = 2, TableNumber = 2, Seats = 4, Status = "Available" },
    new Table { Id = 3, TableNumber = 3, Seats = 4, Status = "Available" },
    new Table { Id = 4, TableNumber = 4, Seats = 6, Status = "Available" },
    new Table { Id = 5, TableNumber = 5, Seats = 8, Status = "Available" }
);
    }


}