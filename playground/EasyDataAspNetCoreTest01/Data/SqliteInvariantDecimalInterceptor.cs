using System.Data.Common;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EasyDataBasicDemo
{
    /// <summary>
    /// Replaces EF Core's EF_DECIMAL collation with one that parses in the invariant culture.
    /// </summary>
    /// <remarks>
    /// SQLite keeps decimal columns as text ("18.0"), and EF Core sorts them with the EF_DECIMAL
    /// collation. Up to EF Core 10 (10.0.15 included) that collation calls decimal.Parse(string),
    /// which reads the text in the current culture: under one with a comma decimal separator
    /// (uk-UA, de-DE, ...) any ORDER BY on a decimal column throws "The input string '18.0' was
    /// not in a correct format". Products, sorted by UnitPrice by default, could not load.
    /// EF Core's main branch parses in the invariant culture; remove this class once the
    /// playground uses a release that does.
    /// </remarks>
    public sealed class SqliteInvariantDecimalInterceptor : DbConnectionInterceptor
    {
        private const NumberStyles DecimalStyles = NumberStyles.Number | NumberStyles.AllowExponent;

        public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
            => Register(connection);

        public override Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData,
            CancellationToken cancellationToken = default)
        {
            Register(connection);
            return Task.CompletedTask;
        }

        private static void Register(DbConnection connection)
        {
            if (connection is SqliteConnection sqlite) {
                sqlite.CreateCollation("EF_DECIMAL", (x, y) => decimal.Compare(
                    decimal.Parse(x, DecimalStyles, CultureInfo.InvariantCulture),
                    decimal.Parse(y, DecimalStyles, CultureInfo.InvariantCulture)));
            }
        }
    }
}
