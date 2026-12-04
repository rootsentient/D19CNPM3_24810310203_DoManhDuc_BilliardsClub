using Microsoft.Data.SqlClient;
namespace DAL;
public static class DBConnection
{
    public static SqlConnection Open()
    {
        var dir = AppContext.BaseDirectory;
        var local = Path.Combine(dir, "connection.local.txt");
        var config = Path.Combine(dir, "connection.txt");
        var cs = Environment.GetEnvironmentVariable("BILLIARDS_CONNECTION");
        if (string.IsNullOrWhiteSpace(cs)) cs = File.Exists(local) ? File.ReadAllText(local).Trim() : File.ReadAllText(config).Trim();
        var cn = new SqlConnection(cs);
        try { cn.Open(); return cn; } catch { cn.Dispose(); throw; }
    }
    internal static SqlCommand Cmd(SqlConnection cn, string sql, SqlTransaction? tx = null, params (string Name, object Value)[] args)
    {
        var cmd = new SqlCommand(sql, cn, tx);
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }
    internal static T Transaction<T>(Func<SqlConnection, SqlTransaction, T> action)
    {
        using var cn = Open(); using var tx = cn.BeginTransaction();
        try { var result = action(cn, tx); tx.Commit(); return result; }
        catch { try { tx.Rollback(); } catch { /* giữ lỗi ban đầu */ } throw; }
    }
}
