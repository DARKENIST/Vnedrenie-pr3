using pr3.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace pr3.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            var vm = new LoginViewModel
            {
                PasswordProvider = () => PwdBox.Password,
                OnSuccess = OpenMain
            };
            DataContext = vm;
        }

        private void OpenMain()
        {
            new MainWindow().Show();
            Close();
        }
    }
}