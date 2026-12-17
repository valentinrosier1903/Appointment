using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Appointment.API.Infrastructure
{
    /// <summary>
    /// Migration'lar SQL Server içindir; EnsureCreated ise var olan SQLite dosyasına dokunmaz.
    /// Bu sınıf eski bir SQLite dosyasındaki eksik tablo, sütun ve dizinleri modele göre ekler.
    /// Hiçbir şey silmez; değişiklikten önce dosyanın yanına yedek alır.
    /// </summary>
    public static class SqliteSchemaUpdater
    {
        private record SchemaItem(string Type, string Name, string Sql);
        private record Column(string Name, string Type, bool NotNull, string? Default);

        /// <returns>Şemada değişiklik yapıldıysa true.</returns>
        public static async Task<bool> UpdateAsync(DbContext db, ILogger logger)
        {
            // Olması gereken şema, modelden bellekte üretilir.
            await using var target = new SqliteConnection("Data Source=:memory:");
            await target.OpenAsync();
            Execute(target, null, db.Database.GenerateCreateScript());

            await db.Database.OpenConnectionAsync();
            try
            {
                var connection = (SqliteConnection)db.Database.GetDbConnection();
                var wanted = ReadItems(target);
                var existing = ReadItems(connection).Select(i => (i.Type, i.Name)).ToHashSet();

                var statements = new List<string>();
                foreach (var table in wanted.Where(i => i.Type == "table"))
                {
                    if (existing.Contains((table.Type, table.Name))) statements.AddRange(MissingColumns(db.Model, table.Name, target, connection, logger));
                    else statements.Add(table.Sql);
                }
                statements.AddRange(wanted.Where(i => i.Type == "index" && !existing.Contains((i.Type, i.Name))).Select(i => i.Sql));
                if (statements.Count == 0) return false;

                var backup = Backup(connection);
                try
                {
                    using var transaction = connection.BeginTransaction();
                    foreach (var sql in statements) Execute(connection, transaction, sql);
                    transaction.Commit();
                }
                catch (SqliteException e)
                {
                    throw new InvalidOperationException(
                        $"SQLite veritabanı güncellenemedi, dosya değiştirilmedi: {connection.DataSource}. " +
                        "Verilere ihtiyacınız yoksa dosyayı silip API'yi yeniden başlatın; yeni dosya oluşturulur.", e);
                }
                logger.LogWarning("SQLite veritabanı eski sürümdendi; {Count} eksik tamamlandı. Yedek: {Backup}", statements.Count, backup ?? "yok (bellek içi)");
                return true;
            }
            finally
            {
                await db.Database.CloseConnectionAsync();
            }
        }

        private static IEnumerable<string> MissingColumns(IModel model, string table, SqliteConnection target, SqliteConnection connection, ILogger logger)
        {
            var wanted = ReadColumns(target, table);
            var existing = ReadColumns(connection, table).ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var column in wanted)
            {
                if (existing.TryGetValue(column.Name, out var old))
                {
                    if (old.Type != column.Type || old.NotNull != column.NotNull)
                        logger.LogWarning("{Table}.{Column} sütununun tanımı değişmiş; otomatik dönüştürülmez.", table, column.Name);
                    continue;
                }
                var sql = $"ALTER TABLE {Quote(table)} ADD COLUMN {Quote(column.Name)} {column.Type}";
                if (column.NotNull) sql += $" NOT NULL DEFAULT {DefaultFor(model, table, column)}";
                yield return sql + Reference(target, table, column.Name);
            }

            foreach (var extra in existing.Values.Where(c => c.NotNull && c.Default is null && wanted.All(w => !w.Name.Equals(c.Name, StringComparison.OrdinalIgnoreCase))))
                logger.LogWarning("{Table}.{Column} artık kullanılmıyor ama zorunlu; yeni kayıt eklenemeyebilir.", table, extra.Name);
        }

        /// <summary>Eski satırların alacağı değer: varlık sınıfının kendi başlangıç değeri (ör. ülke kodu "+90").</summary>
        private static string DefaultFor(IModel model, string table, Column column)
        {
            if (column.Default is not null) return $"({column.Default})";

            var store = StoreObjectIdentifier.Table(table);
            var property = model.GetEntityTypes().Where(e => e.GetTableName() == table)
                .SelectMany(e => e.GetProperties()).First(p => p.GetColumnName(store) == column.Name);

            object? value = null;
            if (property.PropertyInfo is { } info && Activator.CreateInstance(property.DeclaringType.ClrType, nonPublic: true) is { } entity)
                value = info.GetValue(entity);
            value ??= property.ClrType.IsValueType ? Activator.CreateInstance(property.ClrType) : property.ClrType == typeof(string) ? "" : null;
            return property.GetRelationalTypeMapping().GenerateSqlLiteral(value);
        }

        private static string Reference(SqliteConnection target, string table, string column)
        {
            using var command = target.CreateCommand();
            command.CommandText = "SELECT \"table\", \"to\", on_delete FROM pragma_foreign_key_list($table) WHERE \"from\" = $column";
            command.Parameters.AddWithValue("$table", table);
            command.Parameters.AddWithValue("$column", column);
            using var reader = command.ExecuteReader();
            return reader.Read() ? $" REFERENCES {Quote(reader.GetString(0))} ({Quote(reader.GetString(1))}) ON DELETE {reader.GetString(2)}" : "";
        }

        private static string? Backup(SqliteConnection connection)
        {
            var path = connection.DataSource;
            if (!File.Exists(path)) return null;
            var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture);
            var backup = Path.Combine(Path.GetDirectoryName(path)!, $"{Path.GetFileNameWithoutExtension(path)}.yedek-{stamp}.db");
            using var command = connection.CreateCommand();
            command.CommandText = "VACUUM INTO $path";
            command.Parameters.AddWithValue("$path", backup);
            command.ExecuteNonQuery();
            return backup;
        }

        private static List<SchemaItem> ReadItems(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT type, name, sql FROM sqlite_master WHERE sql IS NOT NULL AND name NOT LIKE 'sqlite\\_%' ESCAPE '\\'";
            using var reader = command.ExecuteReader();
            var items = new List<SchemaItem>();
            while (reader.Read()) items.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2)));
            return items;
        }

        private static List<Column> ReadColumns(SqliteConnection connection, string table)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT name, type, \"notnull\", dflt_value FROM pragma_table_info($table)";
            command.Parameters.AddWithValue("$table", table);
            using var reader = command.ExecuteReader();
            var columns = new List<Column>();
            while (reader.Read()) columns.Add(new(reader.GetString(0), reader.GetString(1), reader.GetBoolean(2), reader.IsDBNull(3) ? null : reader.GetString(3)));
            return columns;
        }

        private static void Execute(SqliteConnection connection, SqliteTransaction? transaction, string sql)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        private static string Quote(string name) => $"\"{name.Replace("\"", "\"\"")}\"";
    }
}
