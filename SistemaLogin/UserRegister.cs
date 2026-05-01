using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLogin
{
    internal static class UserRegister
    {
        private static User[] _usersArray =
        {
            new User {Username = "Joao", Password = "1234"},
            new User {Username = "Maria", Password = "abcd"}
        };

        public static User UserLoged { get; private set; }

        public static bool VerifyRegister(string username, string password)
        {
            foreach(User user in _usersArray)
            {
                if(user.Username == username && user.Password == password)
                {
                    UserLoged = user;

                    return true;
                }
            }

            return false;
        }

        public static void LogoutUser()
        {
            UserLoged = null;
        }
    }
}
