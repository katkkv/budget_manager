using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Repository;
using BudgetPlannerApp.Repository.Interface;
using OfficeOpenXml.Packaging.Ionic.Zip;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BudgetPlannerApp
{
    public partial class NewList
    {
        private readonly IExpenseCategoryRepository _expenseCategoryRepository = new ExpenseCategoryRepository();

        public NewList()
        {
            InitializeComponent();
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            AddNewList();
        }

        private void OnKeyDownHandler(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddNewList();
            }
        }

        private void AddNewList()
        {
            if (string.IsNullOrEmpty(NewCategoryName.Text))
            {
                System.Windows.MessageBox.Show(Messages.MissingInfo, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (NewCategoryName.Text.StartsWith(" "))
            {
                System.Windows.MessageBox.Show(Messages.TitleSpace, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (NewCategoryName.Text.Length > 24)
            {
                System.Windows.MessageBox.Show(Messages.NameLength, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string trimmedName = NewCategoryName.Text.TrimEnd();

            if (!Regex.IsMatch(trimmedName, @"^[a-zA-Zа-яА-Я][a-zA-Zа-яА-Я0-9 _\-]*$"))
            {
                System.Windows.MessageBox.Show(Messages.TitleText,
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_expenseCategoryRepository.IsExistCategory(NewCategoryName.Text)){
                System.Windows.MessageBox.Show("Категория с таким именем уже присутсвует", "Fail",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = _expenseCategoryRepository.AddExpenseCategory(NewCategoryName.Text);
            DialogResult = result;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}