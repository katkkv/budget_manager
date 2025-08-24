using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository.Interface;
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

namespace BudgetPlannerApp
{
    public partial class EditWindow : Window
    {
        private Incomes _selectedIncome;
        private readonly IIncomesRepository _incomeRepository;

        public bool IsUpdated { get; private set; }

        internal  EditWindow(Incomes selectedIncome, IIncomesRepository incomeRepository)
        {
            InitializeComponent();
            _selectedIncome = selectedIncome;
            _incomeRepository = incomeRepository;
            Description.Text = selectedIncome.Description;
            Amount.Text = selectedIncome.Amount.ToString();
            DataPicker.SelectedDate = selectedIncome.IncomeDate;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsUpdated = false)
            {
                Description.Text = _selectedIncome.Description;
                Amount.Text = _selectedIncome.Amount.ToString();
                DataPicker.SelectedDate = _selectedIncome.IncomeDate;
            }
            Close();
        }


        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
                try
                {
                    _selectedIncome.Description = Description.Text;
                    _selectedIncome.Amount = decimal.Parse(Amount.Text);
                    _selectedIncome.IncomeDate = DataPicker.SelectedDate ?? DateTime.MinValue;

                    if (string.IsNullOrEmpty(Amount.Text) ||
                    string.IsNullOrEmpty(DataPicker.Text))
                    {
                        MessageBox.Show(Messages.MissingInfo, "Fail",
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

                    if (Description.Text.Length > 250)
                    {
                        System.Windows.MessageBox.Show(Messages.DescriptionLength, "Failed",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (Description.Text.StartsWith(" "))
                    {
                        System.Windows.MessageBox.Show(Messages.TitleSpace, "Failed",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }


                var result = _incomeRepository.UpdateIncome(_selectedIncome);

                    if (result)
                    {
                        MessageBox.Show("Доходы успешно обновлены.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        IsUpdated = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка обновления доходов.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Что-то пошло не так. Ошибка обновления доходов.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
        }
    }
}
