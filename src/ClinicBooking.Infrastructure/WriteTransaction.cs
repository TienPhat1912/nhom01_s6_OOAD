using System.Data;
using Microsoft.Data.SqlClient;

namespace ClinicBooking.Infrastructure;

public static class WriteTransaction
{
    public static T Run<T>(SqlConnection connection, Func<SqlTransaction, T> action)
    {
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        using var command = new SqlCommand("""
            declare @rc int;
            exec @rc=sys.sp_getapplock @Resource=N'ClinicBooking.Write', @LockMode=N'Exclusive',
                @LockOwner=N'Transaction', @LockTimeout=5000, @DbPrincipal=N'public';
            select @rc;
            """, connection, transaction);
        if ((int)command.ExecuteScalar()! < 0)
            throw new InvalidOperationException("Dữ liệu đang được cập nhật. Vui lòng thử lại.");
        var result = action(transaction);
        transaction.Commit();
        return result;
    }
}
