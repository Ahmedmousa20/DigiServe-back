using System.Data;
using System.Reflection;
using Infrastructure.Persistence.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Services.Helper.ConnectionSP;

public class ConnectionSP
{
    private ApplicationDBContext _dbContext;

    public ConnectionSP(ApplicationDBContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
    }

    public static DataTable ExcuteStoreProcedureReturnOne(
        string SpName,
        Dictionary<string, object> parameters
    )
    {
        DataTable table1 = new DataTable();

        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        DataSet ds = new DataSet();
        connection.Close();

        return table1;
    }

    public static Tuple<DataTable, DataTable> ExcuteStoreProcedure(
        string SpName,
        Dictionary<string, object> parameters
    )
    {
        DataTable table1 = new DataTable();
        DataTable table2 = new DataTable();
        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        if (dataSet.Tables.Count > 1)
            table2 = dataSet.Tables[1];
        DataSet ds = new DataSet();
        connection.Close();

        return Tuple.Create(table1, table2);
    }

    public static Tuple<DataTable, DataTable, DataTable> ExcuteStoreProcedureReturnThree(
        string SpName,
        Dictionary<string, object> parameters
    )
    {
        DataTable table1 = new DataTable();
        DataTable table2 = new DataTable();
        DataTable table3 = new DataTable();

        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        if (dataSet.Tables.Count > 1)
            table2 = dataSet.Tables[1];
        if (dataSet.Tables.Count > 2)
            table3 = dataSet.Tables[2];
        DataSet ds = new DataSet();
        connection.Close();

        return Tuple.Create(table1, table2, table3);
    }

    public static Tuple<DataTable, DataTable, DataTable, DataTable> ExcuteStoreProcedureReturnFour(
        string SpName,
        Dictionary<string, object> parameters
    )
    {
        DataTable table1 = new DataTable();
        DataTable table2 = new DataTable();
        DataTable table3 = new DataTable();
        DataTable table4 = new DataTable();

        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        if (dataSet.Tables.Count > 1)
            table2 = dataSet.Tables[1];
        if (dataSet.Tables.Count > 2)
            table3 = dataSet.Tables[2];
        if (dataSet.Tables.Count > 3)
            table4 = dataSet.Tables[3];
        DataSet ds = new DataSet();
        connection.Close();

        return Tuple.Create(table1, table2, table3, table4);
    }

    public static Tuple<
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable
    > ExcuteStoreProcedureReturnFive(string SpName, Dictionary<string, object> parameters)
    {
        DataTable table1 = new DataTable();
        DataTable table2 = new DataTable();
        DataTable table3 = new DataTable();
        DataTable table4 = new DataTable();
        DataTable table5 = new DataTable();

        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        if (dataSet.Tables.Count > 1)
            table2 = dataSet.Tables[1];
        if (dataSet.Tables.Count > 2)
            table3 = dataSet.Tables[2];
        if (dataSet.Tables.Count > 3)
            table4 = dataSet.Tables[3];
        if (dataSet.Tables.Count > 4)
            table5 = dataSet.Tables[4];
        DataSet ds = new DataSet();
        connection.Close();

        return Tuple.Create(table1, table2, table3, table4, table5);
    }

    public static Tuple<
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable
    > ExcuteStoreProcedureReturnSix(string SpName, Dictionary<string, object> parameters)
    {
        DataTable table1 = new DataTable();
        DataTable table2 = new DataTable();
        DataTable table3 = new DataTable();
        DataTable table4 = new DataTable();
        DataTable table5 = new DataTable();
        DataTable table6 = new DataTable();

        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        if (dataSet.Tables.Count > 1)
            table2 = dataSet.Tables[1];
        if (dataSet.Tables.Count > 2)
            table3 = dataSet.Tables[2];
        if (dataSet.Tables.Count > 3)
            table4 = dataSet.Tables[3];
        if (dataSet.Tables.Count > 4)
            table5 = dataSet.Tables[4];
        if (dataSet.Tables.Count > 5)
            table6 = dataSet.Tables[5];
        DataSet ds = new DataSet();
        connection.Close();

        return Tuple.Create(table1, table2, table3, table4, table5, table6);
    }

    public static Tuple<
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable
    > ExcuteStoreProcedureReturnSeven(string SpName, Dictionary<string, object> parameters)
    {
        DataTable table1 = new DataTable();
        DataTable table2 = new DataTable();
        DataTable table3 = new DataTable();
        DataTable table4 = new DataTable();
        DataTable table5 = new DataTable();
        DataTable table6 = new DataTable();
        DataTable table7 = new DataTable();

        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        if (dataSet.Tables.Count > 1)
            table2 = dataSet.Tables[1];
        if (dataSet.Tables.Count > 2)
            table3 = dataSet.Tables[2];
        if (dataSet.Tables.Count > 3)
            table4 = dataSet.Tables[3];
        if (dataSet.Tables.Count > 4)
            table5 = dataSet.Tables[4];
        if (dataSet.Tables.Count > 5)
            table6 = dataSet.Tables[5];
        if (dataSet.Tables.Count > 6)
            table7 = dataSet.Tables[6];
        DataSet ds = new DataSet();
        connection.Close();

        return Tuple.Create(table1, table2, table3, table4, table5, table6, table7);
    }

    public static Tuple<
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        DataTable,
        Tuple<DataTable>
    > ExcuteStoreProcedureReturnEight(string SpName, Dictionary<string, object> parameters)
    {
        DataTable table1 = new DataTable();
        DataTable table2 = new DataTable();
        DataTable table3 = new DataTable();
        DataTable table4 = new DataTable();
        DataTable table5 = new DataTable();
        DataTable table6 = new DataTable();
        DataTable table7 = new DataTable();
        DataTable table8 = new DataTable();

        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = SpName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters != null)
            foreach (KeyValuePair<string, object> kvp in parameters)
                command.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
        //set sproc params

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        if (dataSet.Tables.Count > 0)
            table1 = dataSet.Tables[0];
        if (dataSet.Tables.Count > 1)
            table2 = dataSet.Tables[1];
        if (dataSet.Tables.Count > 2)
            table3 = dataSet.Tables[2];
        if (dataSet.Tables.Count > 3)
            table4 = dataSet.Tables[3];
        if (dataSet.Tables.Count > 4)
            table5 = dataSet.Tables[4];
        if (dataSet.Tables.Count > 5)
            table6 = dataSet.Tables[5];
        if (dataSet.Tables.Count > 6)
            table7 = dataSet.Tables[6];
        if (dataSet.Tables.Count > 7)
            table8 = dataSet.Tables[7];
        DataSet ds = new DataSet();
        connection.Close();

        return Tuple.Create(table1, table2, table3, table4, table5, table6, table7, table8);
    }

    private static List<T> ConvertDataTable<T>(DataTable dt)
    {
        List<T> data = new List<T>();
        foreach (DataRow row in dt.Rows)
        {
            T item = GetItem<T>(row);
            data.Add(item);
        }
        return data;
    }

    private static T GetItem<T>(DataRow dr)
    {
        Type temp = typeof(T);
        T obj = Activator.CreateInstance<T>();

        foreach (DataColumn column in dr.Table.Columns)
        {
            foreach (PropertyInfo pro in temp.GetProperties())
            {
                if (pro.Name == column.ColumnName)
                    pro.SetValue(obj, dr[column.ColumnName], null);
                else
                    continue;
            }
        }
        return obj;
    }

    public static int ExecuteStoreProcedureReturnCount(
        string procedureName,
        Dictionary<string, object> parameters
    )
    {
        var EnviromentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var EnviromentFile = "appSettings." + EnviromentName + ".json";
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(EnviromentFile, optional: true, reloadOnChange: true);
        IConfiguration _configuration = builder.Build();
        var connectionString = _configuration.GetConnectionString("myConnection");

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            using (var command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Add parameters to the command
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                }

                // Execute the stored procedure and get the count
                var count = (int)command.ExecuteScalar();
                return count;
            }
        }
    }
}
