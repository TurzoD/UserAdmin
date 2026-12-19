using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;
using UserAdmin.Models;

namespace UserAdmin.Services
{
    class UserDbService
    {
        public string ConnectionString = "Server=localhost;Database=useradmin;User=root;Password=;";

        public void Add(User user)
        {
            var connection = new MySqlConnection(ConnectionString);     // connecton osztály egy példány

            connection.Open();           // connecton példányon elérhetőek a MySql osztály függvényeit

            string sql = @"INSERT INTO `users`( `username`, `email`, `password`, `registeredAt`)
VALUES (@Username,@Email,@Password,@RegisteredAt)";

            var cmd = new MySqlCommand(sql, connection);

           
            cmd.Parameters.AddWithValue("@Username", user.UserName);            // nem illesztjük be direktbe az adatokat az sql kód stringbe 
            cmd.Parameters.AddWithValue("@Email", user.Email);                  // így védjük az SQL injection ellen a kódot
            cmd.Parameters.AddWithValue("@Password", user.Password);            // sql injectionnál sql kódot írnak be a beviteli mezőkbe, így tudnak betörni a rendszerbe
            cmd.Parameters.AddWithValue("@RegisteredAt", user.RegisterdAt);

            cmd.ExecuteNonQuery();

            connection.Close();
        }
    }
}
