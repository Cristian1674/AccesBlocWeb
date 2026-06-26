using AccesBlocWeb.Data;
using AccesBlocWeb.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 52428800;
    options.MultipartHeadersLengthLimit = 52428800;
    options.ValueLengthLimit = 52428800;
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 52428800;
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=accesbloc.db"));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Admin/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<AccesBlocWeb.Services.EmailService>();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS Produse (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nume TEXT NOT NULL DEFAULT '',
            Descriere TEXT NOT NULL DEFAULT '',
            Pret REAL NOT NULL DEFAULT 0,
            Stoc INTEGER NOT NULL DEFAULT 0,
            Categorie TEXT NOT NULL DEFAULT '',
            ImagePath TEXT,
            Activ INTEGER NOT NULL DEFAULT 1,
            DataAdaugare TEXT NOT NULL DEFAULT ''
        );
        CREATE TABLE IF NOT EXISTS Comenzi (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nume TEXT NOT NULL DEFAULT '',
            Email TEXT NOT NULL DEFAULT '',
            Telefon TEXT NOT NULL DEFAULT '',
            Adresa TEXT NOT NULL DEFAULT '',
            Oras TEXT NOT NULL DEFAULT '',
            MetodaPlata TEXT NOT NULL DEFAULT '',
            Status TEXT NOT NULL DEFAULT 'Noua',
            Total REAL NOT NULL DEFAULT 0,
            DataComanda TEXT NOT NULL DEFAULT '',
            StripePaymentId TEXT
        );
        CREATE TABLE IF NOT EXISTS LiniiComanda (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ComandaId INTEGER NOT NULL,
            ProdusId INTEGER NOT NULL,
            NumeProdus TEXT NOT NULL DEFAULT '',
            PretUnitar REAL NOT NULL DEFAULT 0,
            Cantitate INTEGER NOT NULL DEFAULT 1,
            ImagePath TEXT,
            Nume TEXT,
            FOREIGN KEY (ComandaId) REFERENCES Comenzi(Id),
            FOREIGN KEY (ProdusId) REFERENCES Produse(Id)
        );
    ");
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();