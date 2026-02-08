using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Modell1
    {
        public class User
        {
            public int Id { get; set; }

            public string Name { get; set; } = null;

            public string LastName { get; set; } = null;

            public string Patronimic { get; set; }

            public string Email { get; set; }

            public int UserRoleId { get; set; }

            public string PhoneNumber { get; set; }

            public string ContactData { get; set; }

            public string Login { get; set; }

            public string Password { get; set; }
        }

        public static class UserSession
        {
            public static int Id { get; set; }
            public static string Name { get; set; }
            public static string LastName { get; set; }
            public static string Patronimic { get; set; }
            public static int UserRoleId { get; set; }
            public static string RoleName { get; set; }
            public static string Email { get; set; }
        }
        public class UserRole
        {
            public int Id { get; set; }
            public string Role { get; set; }
        }
        

    }
}
