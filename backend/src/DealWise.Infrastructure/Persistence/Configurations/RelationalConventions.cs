using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal static class RelationalConventions
{
    private static readonly ValueConverter<Guid, byte[]> Uuid = new(
        id => id.ToByteArray(true), bytes => new Guid(bytes, true));

    internal static void ApplyAccountConventions(this ModelBuilder model)
    {
        foreach (var entity in model.Model.GetEntityTypes())
        {
            var table = entity.GetTableName();
            foreach (var field in entity.GetProperties())
            {
                if (field.GetColumnName() == field.Name)
                    field.SetColumnName(JsonNamingPolicy.SnakeCaseLower.ConvertName(field.Name));
                if (field.ClrType == typeof(Guid))
                {
                    field.SetValueConverter(Uuid);
                    field.SetColumnType("binary(16)");
                }
            }

            entity.FindPrimaryKey()?.SetName($"pk_{table}");
            foreach (var index in entity.GetIndexes())
            {
                var prefix = index.IsUnique ? "uq" : "ix";
                var columns = string.Join("_", index.Properties.Select(f => f.GetColumnName()));
                index.SetDatabaseName($"{prefix}_{table}_{columns}");
            }
            foreach (var fk in entity.GetForeignKeys())
            {
                var parent = fk.PrincipalEntityType.GetTableName();
                var role = fk.Properties[0].GetColumnName();
                var name = $"fk_{table}_{parent}_{role}";
                // MySQL limits identifiers to 64 characters. The column already names the parent.
                fk.SetConstraintName(name.Length <= 64 ? name : $"fk_{table}_{role}");
            }
        }
    }
}
