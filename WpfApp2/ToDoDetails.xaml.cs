using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository;
using BudgetPlannerApp.Repository.Interface;
using ControlzEx.Standard;
using Microsoft.Identity.Client.NativeInterop;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BudgetPlannerApp
{
    public partial class ToDoDetails
    {
        private readonly IExpenseCategoryRepository _categoriesRepository = new ExpenseCategoryRepository();
        private readonly IItemRepository _itemRepository = new ItemRepository();
        private readonly int _id;

        public ToDoDetails(int id, string text)
        {
            InitializeComponent();
            _id = id;
            TodoName.Content = text;
            LoadToDoItems();
        }

        public void LoadToDoItems()
        {
            var result = _itemRepository.GetItems(SessionInfo.UserId, _id);
            expensesItemsListView.ItemsSource = result;
        }

        public List<Item> LoadSearchList()
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var result = db.Items.Where(p => p.UserId == SessionInfo.UserId && p.ToDoListId == _id && p.Name.Contains(SearchText.Text)).ToList();
                expensesItemsListView.ItemsSource = result;
                return result;
            }
        }

        private void NavigateToMainPage()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void ListRemoveButton_Click(object sender, RoutedEventArgs e)
        {
            var result = System.Windows.MessageBox.Show(Messages.ListRemove, "Remove List",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;
            _categoriesRepository.RemoveExpenseCategory(_id);
            NavigateToMainPage();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToMainPage();
        }

        private void ButtonAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Name.Text) ||
                string.IsNullOrEmpty(BuyDate.Text))
            {
                System.Windows.MessageBox.Show(Messages.MissingInfo, "Fail",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Name.Text.StartsWith(" ") || Description.Text.StartsWith(" "))
            {
                System.Windows.MessageBox.Show(Messages.TitleSpace, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Name.Text.Length > 24)
            {
                System.Windows.MessageBox.Show(Messages.NameLength, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Description.Text.Length > 250)
            {
                System.Windows.MessageBox.Show(Messages.DescriptionLength, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string trimmedName = Name.Text.TrimEnd();

            if (!Regex.IsMatch(trimmedName, @"^[a-zA-Zа-яА-Я][a-zA-Zа-яА-Я0-9 _\-]*$"))
            {
                System.Windows.MessageBox.Show(Messages.TitleText,
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(Price.Text, out decimal budgetValue))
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

            if(budgetValue > 1000000000)
            {
                System.Windows.MessageBox.Show(Messages.LimitBudget, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (DateTime.Parse(BuyDate.Text) > DateTime.Now)
            {
                System.Windows.MessageBox.Show("Выберите дату, которая не позже текущей даты.", "Fail",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = _itemRepository.AddNewItem(new Item
            {
                BuyDate = DateTime.Parse(BuyDate.Text),
                Description = Description.Text,
                Name = Name.Text,
                Price = Decimal.Parse(Price.Text),
                ToDoListId = _id
            });
            if (result)
            {
                System.Windows.MessageBox.Show(Messages.NewListItemAdded, "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Description.Text = "";
                BuyDate.Text = "";
                Price.Text = "";
                Name.Text = "";

                LoadToDoItems();
            }
            else
            {
                System.Windows.MessageBox.Show(Messages.SomethingWrong, "Fail",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = expensesItemsListView.SelectedItem;
            if (selectedItem != null)
            {
                var selectedToDoItem = (Item)selectedItem;
                var result = _itemRepository.DeleteItem(selectedToDoItem);
                if (result)
                {
                    System.Windows.MessageBox.Show(Messages.ItemRemoved, "Success",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    LoadToDoItems();
                }
                else
                {
                    System.Windows.MessageBox.Show(Messages.SomethingWrong, "Fail",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                System.Windows.MessageBox.Show(Messages.ChooseItem, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            LoadSearchList();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SearchText.Text = "";
            LoadToDoItems();
        }

        private void EditItemButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = expensesItemsListView.SelectedItem;
            if (selectedItem != null)
            {
                var selectedToDoItem = (Item)selectedItem;

                EditExpenseWindow editWindow = new EditExpenseWindow(selectedToDoItem, _itemRepository);
                editWindow.ShowDialog();

                if (editWindow.IsUpdated)
                {
                    UpdateSelectedItem(selectedToDoItem);
                    LoadToDoItems();
                }
            }
            else
            {
                System.Windows.MessageBox.Show(Messages.ChooseItem, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateSelectedItem(Item updatedItem)
        {
            var items = expensesItemsListView.ItemsSource as List<Item>;
            var index = items.FindIndex(item => item.Id == updatedItem.Id);
            if (index >= 0)
            {
                items[index] = updatedItem;
            }
        }

        private void expensesItemsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void expensesItemsListView_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }

        private void SearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadSearchList();
        }
    }
}