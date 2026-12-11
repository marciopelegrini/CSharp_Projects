using Blog.Models;
using Dapper;
using Dapper.Contrib.Extensions;
using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace Blog
{
    public class Program
    {
        //private const string CONNECTION_STRING = @"Server=localhost;Database=Blog;User Id=sa;Password=1q2w3e4r@#$;Encrypt=True;TrustServerCertificate=True";
        private const string CONNECTION_STRING = @"Server=localhost,1433;Database=Blog;User ID=sa;Password=1q2w3e4r@#$;Trusted_Connection=False; TrustServerCertificate=True;";
        static void Main(string[] args)
        {            
            ReadUsers();
        }

        public static void ReadUsers()
        {
            using (var connection = new SqlConnection(CONNECTION_STRING))
            {
                var users = connection.GetAll<User>();
                foreach (var user in users)
                {
                    Console.WriteLine($"Id: {user.Id}, Name: {user.Name}, Email: {user.Email}");
                }
            }
        }
    }
}
