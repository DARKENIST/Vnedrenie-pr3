using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using pr3.Models;
using pr3.Helpers;

namespace pr3.Services
{
    public class AuthService
    {
        public bool TryLogin(string login, string password, out string error)
        {
            error = "";
            using (var db = new ProdLogisticsDBEntities())
            {
                var user = db.Users
                    .Include("UserRoles.Role")
                    .FirstOrDefault(u => u.Login == login && u.IsActive);

                if (user == null) { error = "Пользователь не найден"; return false; }
                if (!PasswordHasher.Verify(password, user.PasswordHash))
                { error = "Неверный пароль"; return false; }

                SessionService.Instance.SetUser(
                    user.UserId, user.Login, user.FullName,
                    user.UserRoles.Select(ur => ur.Role.RoleName).ToList());
                return true;
            }
        }
    }
}