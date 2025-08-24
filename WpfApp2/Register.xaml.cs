using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository;
using BudgetPlannerApp.Repository.Interface;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BudgetPlannerApp
{
    public partial class Register
    {
        private readonly IUserRepository _userRepository = new UserRepository();

        public Register()
        {
            InitializeComponent();
            var context = new BudgetPlannerAppContext();
            _userRepository = new UserRepository(context);
        }

        private void ButtonMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void ButtonClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Login_Clicked(object sender, RoutedEventArgs e)
        {
            NavigateToLogin();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterUser();
        }

        private void NavigateToLogin()
        {
            var login = new Login();
            login.Show();
            Close();
        }

        private void OnKeyDownHandler(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                RegisterUser();
            }
        }

        private void RegisterUser()
        {
            if (string.IsNullOrEmpty(UserName.Text) || string.IsNullOrEmpty(PasswordText.Password))
            {
                MessageBox.Show(Messages.MissingField, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (UserName.Text.StartsWith(" "))
            {
                MessageBox.Show(Messages.UserNameSpace, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (PasswordText.Password.StartsWith(" "))
            {
                MessageBox.Show(Messages.UserNameSpace, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            if (UserName.Text.Length > 24)
            {
                MessageBox.Show(Messages.UserNameLength, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string trimmedUsername = UserName.Text.TrimEnd();

            if (!Regex.IsMatch(trimmedUsername, @"^[a-zA-Zа-яА-Я][a-zA-Zа-яА-Я0-9 _\-]*$"))
            {
                MessageBox.Show(Messages.UserNameValid, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var regexPassword = new Regex("^[a-zA-Zа-яА-Я0-9]{4,12}$");
            if (!regexPassword.IsMatch(PasswordText.Password))
            {
                MessageBox.Show(Messages.PasswordValid, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_userRepository.IsUserExist(UserName.Text))
            {
                MessageBox.Show(Messages.UserAlreadyExit, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = _userRepository.RegisterUser(UserName.Text, PasswordText.Password);
            if (result)
            {
                NavigateToLogin();
            }
            else
            {
                MessageBox.Show(Messages.SomethingWrong, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UserName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}