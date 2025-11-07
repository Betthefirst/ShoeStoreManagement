using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoeStoreManagement.Data;
using ShoeStoreManagement.Models;

namespace ShoeStoreManagement.Services
{
    public class AuthService
    {
        private readonly Repository _repository;
        private User _currentUser;

        public AuthService()
        {
            _repository = new Repository();
        }

        public User CurrentUser => _currentUser;
        public bool IsLoggedIn => _currentUser != null;

        public bool Login(string login, string password)
        {
            var user = _repository.GetUserByLogin(login);
            if (user != null && user.Password == password)
            {
                _currentUser = user;
                return true;
            }
            return false;
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public bool CanViewProducts => IsLoggedIn || true; // Гость всегда может смотреть
        public bool CanManageProducts => CurrentUser?.Role == "Администратор";
        public bool CanViewOrders => CurrentUser?.Role == "Менеджер" || CurrentUser?.Role == "Администратор";
        public bool CanManageOrders => CurrentUser?.Role == "Администратор";
    }
}
