using Microsoft.EntityFrameworkCore;
using AungTaKhonPOSAPI.Models;

namespace AungTaKhonPOSAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<InterestAccrual> InterestAccruals { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanItem> LoanItems { get; set; }
        public DbSet<LoanRepayment> LoanRepayments { get; set; } = null!;
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductPriceHistory> ProductPriceHistories { get; set; }
        public DbSet<Purchase> Purchases { get; set; } = null!;
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; } = null!;
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<Account> Accounts { get; set; }

        public DbSet<Shift> Shiifts { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Brand>()
                        .HasMany(m => m.Products)
                        .WithOne(c => c.Brand)
                        .HasForeignKey(o => o.BrandId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                        .HasMany(m => m.Products)
                        .WithOne(c => c.Category)
                        .HasForeignKey(o => o.CategoryId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                        .HasMany(p => p.Sales)
                        .WithOne(u => u.Customer)
                        .HasForeignKey(p => p.CustomerId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                        .HasMany(r => r.Loans)
                        .WithOne(u => u.Customer)
                        .HasForeignKey(r => r.CustomerId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InterestAccrual>()
                        .HasOne(r => r.Loan)
                        .WithMany(u => u.InterestAccruals)
                        .HasForeignKey(r => r.LoanId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                        .HasMany(r => r.LoanRepayments)
                        .WithOne(o => o.Loan)
                        .HasForeignKey(r => r.LoanId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                        .HasOne(l => l.Sale)
                        .WithMany()
                        .HasForeignKey(l => l.SaleId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                        .HasOne(l => l.ParentLoan)
                        .WithMany()
                        .HasForeignKey(l => l.ParentLoanId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanItem>()
                        .HasOne(li => li.Loan)
                        .WithMany(l => l.LoanItems)
                        .HasForeignKey(li => li.LoanId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanItem>()
                        .HasOne(li => li.SaleDetail)
                        .WithMany()
                        .HasForeignKey(li => li.SaleDetailId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanItem>()
                        .HasOne(li => li.Product)
                        .WithMany()
                        .HasForeignKey(li => li.ProductId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanRepayment>()
                        .HasOne(r => r.LoanItem)
                        .WithMany(li => li.LoanRepayments)
                        .HasForeignKey(r => r.LoanItemId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanRepayment>()
                        .HasOne(r => r.RolloverLoan)
                        .WithMany()
                        .HasForeignKey(r => r.RolloverLoanId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                        .HasMany(r => r.StockMovements)
                        .WithOne(o => o.Product)
                        .HasForeignKey(r => r.ProductId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductPriceHistory>()
                        .HasOne(p => p.Product)
                        .WithMany()
                        .HasForeignKey(p => p.ProductId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                        .HasOne(r => r.Supplier)
                        .WithMany(o => o.Purchases)
                        .HasForeignKey(r => r.SupplierId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                        .HasMany(r => r.PurchaseDetails)
                        .WithOne(o => o.Purchase)
                        .HasForeignKey(r => r.PurchaseId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                        .HasMany(r => r.SaleDetails)
                        .WithOne(o => o.Sale)
                        .HasForeignKey(r => r.SaleId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleDetail>()
                        .HasOne(r => r.Product)
                        .WithMany(o => o.SaleDetail)
                        .HasForeignKey(r => r.ProductId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Shop>()
                        .HasMany(s => s.Accounts)
                        .WithOne(o => o.Shop)
                        .HasForeignKey(s => s.ShopId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Shop>()
                        .HasMany(s => s.Shifts)
                        .WithOne(o => o.Shop)
                        .HasForeignKey(s => s.ShopId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Expense>()
                        .HasOne(s => s.Shift)
                        .WithMany(o => o.Expenses)
                        .HasForeignKey(s => s.ShiftId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Shift>()
                        .HasMany(s => s.LoanRepayments)
                        .WithOne(o => o.Shift)
                        .HasForeignKey(s => s.ShiftId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Shift>()
                        .HasMany(s => s.Sales)
                        .WithOne(o => o.Shift)
                        .HasForeignKey(s => s.ShiftId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Shift>()
                        .HasMany(s => s.Purchases)
                        .WithOne(o => o.Shift)
                        .HasForeignKey(s => s.ShiftId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Shift>()
                        .HasMany(s => s.Transactions)
                        .WithOne(o => o.Shift)
                        .HasForeignKey(s => s.ShiftId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Account>()
                        .HasMany(s => s.Transactions)
                        .WithOne(o => o.Account)
                        .HasForeignKey(s => s.AccountId)
                        .OnDelete(DeleteBehavior.Restrict);
        }
    }

}