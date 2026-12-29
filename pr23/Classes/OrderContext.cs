using pr23.Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;

namespace pr23.Classes
{
    public class OrderContext
    {
        public List<GiftOrder> AllOrders()
        {
            List<GiftOrder> orders = new List<GiftOrder>();

            using (OleDbConnection connection = DBConnection.Connection())
            using (OleDbCommand command = new OleDbCommand("SELECT [Id], [CustomerName], [Message], [DeliveryAddress], [SendAt], [Email] FROM [Orders] ORDER BY [Id]", connection))
            using (OleDbDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    orders.Add(new GiftOrder
                    {
                        Id = Convert.ToInt32(reader[0]),
                        CustomerName = Convert.ToString(reader[1]),
                        Message = Convert.ToString(reader[2]),
                        DeliveryAddress = Convert.ToString(reader[3]),
                        SendAt = Convert.ToDateTime(reader[4]),
                        Email = Convert.ToString(reader[5])
                    });
                }
            }

            return orders;
        }

        public void Save(GiftOrder order, bool update = false)
        {
            string query = update
                ? "UPDATE [Orders] SET [CustomerName]=?, [Message]=?, [DeliveryAddress]=?, [SendAt]=?, [Email]=? WHERE [Id]=?"
                : "INSERT INTO [Orders] ([CustomerName], [Message], [DeliveryAddress], [SendAt], [Email]) VALUES (?, ?, ?, ?, ?)";

            using (OleDbConnection connection = DBConnection.Connection())
            using (OleDbCommand command = new OleDbCommand(query, connection))
            {
                command.Parameters.Add("name", OleDbType.VarWChar, 150).Value = order.CustomerName;
                command.Parameters.Add("message", OleDbType.LongVarWChar).Value = order.Message;
                command.Parameters.Add("address", OleDbType.VarWChar, 255).Value = order.DeliveryAddress;
                command.Parameters.Add("date", OleDbType.Date).Value = order.SendAt;
                command.Parameters.Add("email", OleDbType.VarWChar, 254).Value = order.Email;

                if (update)
                    command.Parameters.Add("id", OleDbType.Integer).Value = order.Id;

                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (OleDbConnection connection = DBConnection.Connection())
            using (OleDbCommand command = new OleDbCommand("DELETE FROM [Orders] WHERE [Id]=?", connection))
            {
                command.Parameters.Add("id", OleDbType.Integer).Value = id;
                command.ExecuteNonQuery();
            }
        }
    }
}
