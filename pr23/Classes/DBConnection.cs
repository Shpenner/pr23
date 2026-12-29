using System;
using System.Data.OleDb;
using System.IO;

namespace pr23.Classes
{
    public class DBConnection
    {
        public static OleDbConnection Connection()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database.accdb");
            if (!File.Exists(path))
                throw new FileNotFoundException("Не найден файл Database.accdb.", path);

            OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder();
            builder.Provider = "Microsoft.ACE.OLEDB.12.0";
            builder.DataSource = path;

            OleDbConnection connection = new OleDbConnection(builder.ConnectionString);
            try
            {
                connection.Open();
            }
            catch (InvalidOperationException)
            {
                connection.Dispose();
                builder.Provider = "Microsoft.ACE.OLEDB.16.0";
                connection = new OleDbConnection(builder.ConnectionString);
                try
                {
                    connection.Open();
                }
                catch
                {
                    connection.Dispose();
                    throw;
                }
            }

            return connection;
        }
    }
}
