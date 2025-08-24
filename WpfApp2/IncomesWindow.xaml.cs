using BudgetPlannerApp;
using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Repository.Interface;
using BudgetPlannerApp.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using BudgetPlannerApp.Repository;
using BudgetPlannerApp.Model;
using System.Security.Cryptography;

namespace BudgetPlannerApp
{
    /// <summary>
    /// Логика взаимодействия для IncomesWindow.xaml
    /// </summary>
    public partial class IncomesWindow : Window
    {
        private readonly IIncomesRepository _incomeRepository = new IncomesRepository();
        private readonly int _incomeId;
        private readonly int _id;

        public IncomesWindow()
        {
            InitializeComponent();
            LoadToDoIncomes();
        }
        public IncomesWindow(int id,int incomeId)
        {
            //InitializeComponent();
            _incomeId = incomeId;
            _id = id;
            //LoadToDoIncomes();
            DataPicker.Text = DateTime.Now.ToShortDateString();
        }

        private void NavigateToMainPage()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToMainPage();
        }


        private void AddIncomesButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Amount.Text) ||
                string.IsNullOrEmpty(DataPicker.Text))
            {
                MessageBox.Show(Messages.MissingInfo, "Fail",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Description.Text.StartsWith(" "))
            {
                System.Windows.MessageBox.Show(Messages.TitleSpace, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Description.Text.Length > 250)
            {
                System.Windows.MessageBox.Show(Messages.DescriptionLength, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(Amount.Text, out decimal budgetValue))
            {
                System.Windows.MessageBox.Show(Messages.InvalidBudgetFormat, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (budgetValue <= 0)
            {
                System.Windows.MessageBox.Show(Messages.NegativeBudget, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (budgetValue > 1000000000)
            {
                System.Windows.MessageBox.Show(Messages.LimitBudget, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (DateTime.Parse(DataPicker.Text) > DateTime.Now)
            {
                MessageBox.Show("Выберите дату, которая не позже текущей даты.", "Fail",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = _incomeRepository.AddNewIncome(new Incomes
            {
                IncomeDate = DateTime.Parse(DataPicker.Text),
                Description = Description.Text,
                Amount = Decimal.Parse(Amount.Text),
                IncomesListId = _incomeId
            });

            if (result)
            {
                MessageBox.Show(Messages.NewIncomeAdded, "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Description.Text = "";
                DataPicker.Text = "";
                Amount.Text = "";

                LoadToDoIncomes();
            }
            else
            {
                MessageBox.Show(Messages.SomethingWrong, "Fail",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
            }
        }

        public void LoadToDoIncomes()
        {
            var result = _incomeRepository.GetIncomes(SessionInfo.UserId,_id);
            IncomesListView.ItemsSource = result;
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = IncomesListView.SelectedItem;
            if (selectedItem != null)
            {
                var selectedIncome = (Incomes)selectedItem;
                int userId = SessionInfo.UserId; 

                var result = _incomeRepository.DeleteIncomes(selectedIncome.Id, userId);
                if (result)
                {
                    MessageBox.Show(Messages.ItemRemoved, "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadToDoIncomes();
                }
                else
                {
                    MessageBox.Show(Messages.SomethingWrong, "Fail",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show(Messages.ChooseItem, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditItemButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = IncomesListView.SelectedItem;
            if (selectedItem != null)
            {
                var selectedToDoItem = (Incomes)selectedItem;

                EditWindow editWindow = new EditWindow(selectedToDoItem, _incomeRepository);
                editWindow.ShowDialog();

                if (editWindow.IsUpdated)
                {
                    UpdateSelectedItem(selectedToDoItem);
                    LoadToDoIncomes();
                }
            }
            else
            {
                MessageBox.Show(Messages.ChooseItem, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateSelectedItem(Incomes updatedItem)
        {
            var items = IncomesListView.ItemsSource as List<Incomes>;
            var index = items.FindIndex(item => item.Id == updatedItem.Id);
            if (index >= 0)
            {
                items[index] = updatedItem;
            }
        }
    }
}
