using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using AungTaKhonPOSAPI.Migrations;
using AungTaKhonPOSAPI.Models;
using AungTaKhonPOSAPI.Data;

static IEdmModel GetEdmModel()
{
    ODataConventionModelBuilder builder = new();
    builder.EntitySet<Category>("Brands");
    builder.EntitySet<Category>("Categories");
    builder.EntitySet<Customer>("Customers");
    builder.EntitySet<Expense>("Expens");
    builder.EntitySet<InterestAccrual>("InterestAccruals");
    builder.EntitySet<Inventory>("Inventories");
    builder.EntitySet<Loan>("Loans");
    builder.EntitySet<LoanRepayment>("LoanRepayments");
    builder.EntitySet<Product>("Products");
    builder.EntitySet<Purchase>("Purchases");
    builder.EntitySet<PurchaseDetail>("PurchaseDetails");
    builder.EntitySet<Transaction>("Transactions");
    builder.EntitySet<Sale>("Sales");
    builder.EntitySet<SaleDetail>("SaleDetails");
    builder.EntitySet<StockMovement>("StockMovements");
    builder.EntitySet<Supplier>("Suppliers");
    builder.EntitySet<Transaction>("Transactions");

    return builder.GetEdmModel();
}

var builder = WebApplication.CreateBuilder(args);

// ✅ Optional: Add logging for debugging route issues
builder.Logging.ClearProviders();
builder.Logging.AddConsole();


string? ConnectionString = builder.Configuration.GetConnectionString("AungTakhonConnection");


builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(ConnectionString);
});

// ✅ Register controllers and OData routing ONCE
builder.Services.AddControllers().AddOData(opt => opt
    .AddRouteComponents("v1", GetEdmModel())
    .Filter()
    .Count()
    .OrderBy()
    .Select()
    .Expand()
    .SetMaxTop(100)
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Fix for PostgreSQL timestamp behavior
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    int retryCount = 0;
    bool migrated = false;

    while (retryCount < 5 && !migrated) // ၅ ကြိမ်အထိ စမ်းကြည့်မယ်
    {
        try
        {
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }
            migrated = true;
            logger.LogInformation("Database migration completed successfully.");
        }
        catch (Exception ex)
        {
            retryCount++;
            logger.LogWarning($"Migration attempt {retryCount} failed. Waiting for Database... {ex.Message}");
            System.Threading.Thread.Sleep(5000); // ၅ စက္ကန့် စောင့်မယ်
        }
    }
}

// Optional HTTPS redirection
// app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthorization();

// ✅ Route controllers (MUST follow UseRouting)
app.MapControllers();

app.Run();
