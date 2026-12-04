using Microsoft.Data.SqlClient;
using System.Data;
namespace DAL;
public static class DBConnection
{
    public static string ConnectionString { get; set; } = @"Server=.\SQLEXPRESS;Database=BilliardsDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;";
    public static SqlConnection Open()
    {
        var c = new SqlConnection(ConnectionString);
        try { c.Open(); return c; } catch { c.Dispose(); throw; }
    }
    internal static SqlCommand Cmd(SqlConnection c, SqlTransaction? t, string sql, params (string Name, object Value)[] args)
    {
        var cmd = new SqlCommand(sql,c,t);
        foreach(var a in args) cmd.Parameters.AddWithValue(a.Name,a.Value);
        return cmd;
    }
    internal static int Exec(SqlConnection c, SqlTransaction? t, string sql, params (string,object)[] args)
    { using var cmd=Cmd(c,t,sql,args); return cmd.ExecuteNonQuery(); }
    internal static object Scalar(SqlConnection c, SqlTransaction? t, string sql, params (string,object)[] args)
    { using var cmd=Cmd(c,t,sql,args); return cmd.ExecuteScalar() ?? DBNull.Value; }
    internal static DataTable Query(SqlConnection c, SqlTransaction? t, string sql, params (string,object)[] args)
    {
        using var cmd=Cmd(c,t,sql,args); using var da=new SqlDataAdapter(cmd);
        var data=new DataTable(); da.Fill(data); return data;
    }
    internal static DataTable Query(string sql, params (string,object)[] args)
    { using var c=Open(); return Query(c,null,sql,args); }
    // Một khóa nghiệp vụ chung giúp các thao tác ghi của ứng dụng không tranh chấp.
    internal static T Atomic<T>(Func<SqlConnection,SqlTransaction,T> work)
    {
        using var c=Open(); using var t=c.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            var result=Convert.ToInt32(Scalar(c,t,"DECLARE @r int; EXEC @r=sp_getapplock @Resource=N'BilliardsClub.Write',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=5000; SELECT @r;"));
            if(result<0) throw new InvalidOperationException("Hệ thống đang bận. Vui lòng thử lại.");
            T value=work(c,t); t.Commit(); return value;
        }
        catch { try { t.Rollback(); } catch { /* Giữ nguyên lỗi gốc. */ } throw; }
    }
}
