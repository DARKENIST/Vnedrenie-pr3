using pr3.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace pr3.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _auth = new AuthService();
        private string _login = "";
        private string _error = "";

        public string Login { get => _login; set => Set(ref _login, value); }
        public string Error { get => _error; set => Set(ref _error, value); }
        public ICommand LoginCommand { get; }
        public Action OnSuccess { get; set; }
        public Func<string> PasswordProvider { get; set; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(_ => DoLogin());
        }

        private void DoLogin()
        {
            if (string.IsNullOrWhiteSpace(Login)) { Error = "Введите логин"; return; }
            var pwd = PasswordProvider?.Invoke() ?? "";
            if (_auth.TryLogin(Login, pwd, out var err)) OnSuccess?.Invoke();
            else Error = err;
        }
    }
}