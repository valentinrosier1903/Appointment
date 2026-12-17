using Appointment.API.Infrastructure;
using Appointment.Data.Context;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Appointment.Tests
{
    public sealed class SqliteSchemaUpdaterTests : IDisposable
    {
        private readonly string _folder = Directory.CreateTempSubdirectory("appointment-schema-").FullName;

        private AppDbContext Context() =>
            new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={Path.Combine(_folder, "eski.db")}").Options);

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(_folder, recursive: true);
        }

        /// <summary>14 Aralık 2026 sürümündeki Customers tablosu; sonradan gelen tablo ve sütunlar yok.</summary>
        private async Task CreateOldDatabase(int customers = 1)
        {
            await using var db = Context();
            await db.Database.EnsureCreatedAsync();
            await db.Database.ExecuteSqlRawAsync("""
                PRAGMA foreign_keys = OFF;
                DROP TABLE CustomerFavorites;
                DROP TABLE EmployeeTimeOffs;
                DROP TABLE UserNotifications;
                DROP TABLE Customers;
                ALTER TABLE Employees DROP COLUMN CommissionRate;
                CREATE TABLE Customers (
                    "No" INTEGER NOT NULL CONSTRAINT "PK_Customers" PRIMARY KEY AUTOINCREMENT,
                    "Name" TEXT NOT NULL, "Email" TEXT NOT NULL, "MobileNo" TEXT NOT NULL, "PasswordHash" TEXT NOT NULL,
                    "Address" TEXT NULL, "Phone" TEXT NULL, "City" TEXT NULL, "Region" TEXT NULL, "Country" TEXT NULL,
                    "PostalCode" TEXT NULL, "Notes" TEXT NULL, "Company" TEXT NULL, "CompanyPhone" TEXT NULL, "CreatedAt" TEXT NOT NULL);
                """);
            for (var i = 0; i < customers; i++)
                await db.Database.ExecuteSqlRawAsync(
                    "INSERT INTO Customers (Name, Email, MobileNo, PasswordHash, CreatedAt) VALUES ('Eski Müşteri', 'eski@example.com', '5551112233', 'x', '2026-12-14 10:00:00')");
        }

        [Fact]
        public async Task Eski_dosya_veri_kaybetmeden_guncellenir()
        {
            await CreateOldDatabase();

            await using (var db = Context())
            {
                Assert.False(await db.Database.EnsureCreatedAsync());
                await Assert.ThrowsAsync<SqliteException>(() => db.Customers.ToListAsync());
                Assert.True(await SqliteSchemaUpdater.UpdateAsync(db, NullLogger.Instance));
            }

            await using (var db = Context())
            {
                var customer = await db.Customers.SingleAsync();
                Assert.Equal("Eski Müşteri", customer.Name);
                Assert.Equal("+90", customer.PhoneCountryCode);
                Assert.Null(customer.LinkedBusinessId);
                Assert.True(customer.AnnouncementsEnabled);
                Assert.Empty(await db.Employees.IgnoreQueryFilters().ToListAsync());
                Assert.Equal(0, await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM EmployeeTimeOffs").SingleAsync());
                Assert.Equal(1, await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM sqlite_master WHERE name = 'IX_Customers_LinkedBusinessId'").SingleAsync());

                // Güncel dosyaya bir daha dokunulmaz ve yeni yedek alınmaz.
                Assert.False(await SqliteSchemaUpdater.UpdateAsync(db, NullLogger.Instance));
            }
            Assert.Single(Directory.GetFiles(_folder, "eski.yedek-*.db"));
        }

        [Fact]
        public async Task Guncelleme_basarisiz_olursa_dosya_degismez()
        {
            // Aynı e-postalı iki kayıt, eklenecek benzersiz dizini engeller.
            await CreateOldDatabase(customers: 2);

            await using var db = Context();
            await Assert.ThrowsAsync<InvalidOperationException>(() => SqliteSchemaUpdater.UpdateAsync(db, NullLogger.Instance));
            Assert.Equal(0, await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM pragma_table_info('Customers') WHERE name = 'PhoneCountryCode'").SingleAsync());
        }
    }
}
