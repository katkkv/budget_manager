using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BudgetPlannerApp
{
    /// <summary>
    /// Логика взаимодействия для BudgetPlanWindow.xaml
    /// </summary>
    public partial class BudgetPlanWindow : Window
    {
        private readonly IItemRepository _itemRepository;
        public BudgetPlanWindow()
        {
            InitializeComponent();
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

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if(startDatePicker.SelectedDate == null || endDatePicker.SelectedDate == null ||
                string.IsNullOrWhiteSpace(DesiredAmount.Text) || string.IsNullOrWhiteSpace(DesiredExpense.Text))
            {
                System.Windows.MessageBox.Show(Messages.MissingField, "Failed",
                   MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DateTime startDate = startDatePicker.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = endDatePicker.SelectedDate ?? DateTime.MaxValue;

            if (endDate <= startDate)
            {
                System.Windows.MessageBox.Show(Messages.ErrorDate, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(DesiredAmount.Text, out decimal desiredIncome))
            {
                System.Windows.MessageBox.Show(Messages.InvalidBudgetFormat, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (desiredIncome <= 0)
            {
                System.Windows.MessageBox.Show(Messages.NegativeBudget, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (desiredIncome > 1000000000)
            {
                System.Windows.MessageBox.Show(Messages.LimitBudget, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(DesiredExpense.Text, out decimal desiredExpense))
            {
                System.Windows.MessageBox.Show(Messages.InvalidBudgetFormat, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (desiredExpense <= 0)
            {
                System.Windows.MessageBox.Show(Messages.NegativeBudget, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (desiredExpense > 1000000000)
            {
                System.Windows.MessageBox.Show(Messages.LimitBudget, "Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using (var dbContext = new BudgetPlannerAppContext())
            {
                int currentUserId = SessionInfo.UserId;

                BudgetPlan existingPlan = dbContext.BudgetPlans
                    .FirstOrDefault(bp => bp.UserId == currentUserId && bp.StartDate == startDate && bp.EndDate == endDate);

                if (existingPlan != null)
                {
                    existingPlan.DesiredIncome = desiredIncome;
                    existingPlan.DesiredExpense = desiredExpense;
                }
                else
                {
                    BudgetPlan newPlan = new BudgetPlan
                    {
                        StartDate = startDate,
                        EndDate = endDate,
                        DesiredIncome = desiredIncome,
                        DesiredExpense = desiredExpense,
                        UserId = currentUserId
                    };

                    dbContext.BudgetPlans.Add(newPlan);
                }

                dbContext.SaveChanges();
            }

            MessageBox.Show("План бюджета успешно сохранен в базе данных.");
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            DateTime startDate = startDatePicker2.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = endDatePicker2.SelectedDate ?? DateTime.MaxValue;

            // Загрузка данных из базы данных
            using (var dbContext = new BudgetPlannerAppContext())
            {
                decimal planIncome = dbContext.BudgetPlans
                    .Where(bp => bp.UserId == SessionInfo.UserId && bp.StartDate == startDate && bp.EndDate == endDate)
                    .Sum(bp => (decimal?)bp.DesiredIncome)?? 0;

                decimal planExpense = dbContext.BudgetPlans
                    .Where(bp => bp.UserId == SessionInfo.UserId &&  bp.StartDate == startDate && bp.EndDate == endDate)
                    .Sum(bp => (decimal?)bp.DesiredExpense)?? 0;

                decimal realIncomes = dbContext.Income.Where(bp => bp.UserId == SessionInfo.UserId && bp.IncomeDate >= startDate && bp.IncomeDate <= endDate)
                    .Sum(bp => (decimal?)bp.Amount) ?? 0;

                decimal realExpenses = dbContext.Items.Where(bp => bp.UserId == SessionInfo.UserId && bp.BuyDate >= startDate && bp.BuyDate <= endDate)
                    .Sum(bp => (decimal?)bp.Price) ?? 0;

                

                DesireIncomes.Text = planIncome.ToString("C");
                DesireExpenses.Text = planExpense.ToString("C");
                realIncome.Text = realIncomes.ToString("C");
                realExpense.Text = realExpenses.ToString("C");
            }
        }
    }
}
