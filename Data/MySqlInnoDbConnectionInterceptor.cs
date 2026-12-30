using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Recrutement.Web.Data;

/// <summary>
/// The local WampServer instance defaults to MyISAM, which silently ignores
/// foreign keys. Select InnoDB for every EF connection, including migrations.
/// </summary>
public sealed class MySqlInnoDbConnectionInterceptor : DbConnectionInterceptor
{
    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SET SESSION default_storage_engine = InnoDB;";
        command.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SET SESSION default_storage_engine = InnoDB;";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
