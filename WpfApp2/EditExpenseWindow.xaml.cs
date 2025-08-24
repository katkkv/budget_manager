using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository;
using BudgetPlannerApp.Repository.Interface;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BudgetPlannerApp
{
    public partial class EditExpenseWindow : Window
    {

        private Item _selectedItem;
        private readonly IItemRepository _itemRepository;

        public bool IsUpdated { get; private set; }

        internal EditExpenseWindow(Item selectedItem, IItemRepository itemRepository)
        {
            InitializeComponent();
            _selectedItem = selectedItem;
            _itemRepository = itemRepository;
            Name.Text = selectedItem.Name;
            Description.Text = selectedItem.Description;
            Price.Text = selectedItem.Price.ToString();
            BuyDate.SelectedDate = selectedItem.BuyDate;
        }

        private void UpdateItem_Click(object sender, RoutedEventArgs e)
        {
            try
                {
                    if (string.IsNullOrEmpty(Name.Text) ||
                        string.IsNullOrEmpty(BuyDate.Text))
                    {
                        MessageBox.Show(Messages.MissingInfo, "Fail",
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

                    if (budgetValue > 1000000000)
                    {
                        System.Windows.MessageBox.Show(Messages.LimitBudget, "Failed",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (DateTime.Parse(BuyDate.Text) > DateTime.Now)
                    {
                        MessageBox.Show("Выберите дату, которая не позже текущей даты.", "Fail",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    _selectedItem.Name = Name.Text;
                    _selectedItem.Description = Description.Text;
                    _selectedItem.Price = decimal.Parse(Price.Text);
                    _selectedItem.BuyDate = BuyDate.SelectedDate ?? DateTime.MinValue;

                    var result = _itemRepository.UpdateItem(_selectedItem);


                    if (result)
                    {
                        MessageBox.Show("Расходы успешно обновлены.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        IsUpdated = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка обновления расходов.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Что-то пошло не так. Ошибка добавления расходов.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if(IsUpdated = false)
            {
                Name.Text = _selectedItem.Name;
                Description.Text = _selectedItem.Description;
                Price.Text = _selectedItem.Price.ToString();
                BuyDate.SelectedDate = _selectedItem.BuyDate;
            }
            Close();
        }

        private void Name_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
