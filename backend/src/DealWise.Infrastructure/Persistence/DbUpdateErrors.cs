using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure.Persistence;

// Names the MySQL errors that stores expect when two requests change the same rows.
internal static class DbUpdateErrors
{
    private const int DuplicateEntry = 1062;
    private const int NoReferencedRow = 1452;

    internal static bool IsDuplicateKey(this DbUpdateException error) => HasNumber(error, DuplicateEntry);

    internal static bool IsMissingParent(this DbUpdateException error) => HasNumber(error, NoReferencedRow);

    private static bool HasNumber(DbUpdateException error, int number) =>
        error.GetBaseException() is MySqlException mysql && mysql.Number == number;
}
