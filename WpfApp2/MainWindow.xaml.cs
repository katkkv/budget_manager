using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Repository;
using BudgetPlannerApp.Repository.Interface;
using System.Windows;
using System.Windows.Controls;

namespace BudgetPlannerApp
{
    public partial class MainWindow
    {
        private readonly IExpenseCategoryRepository _toDoListRepository = new ExpenseCategoryRepository();

        public MainWindow()
        {
            InitializeComponent();
            LoadToDoLists();
        }

        private void LoadToDoLists()
        {
            RemoveStackPanelItems();
            var result = _toDoListRepository.GetExpenseCategoriesList();
            foreach (var item in result)
            {
                var newBtn = new Button
                {
                    Content = item.Name,
                    Name = "_" + item.Id,
                    Style = FindResource("RandomButtonStyle") as Style
                    //Tag = new SolidColorBrush(Color.FromRgb((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256)))
                };
                newBtn.Click += ToDoButton_Click;
                StackPanel.Children.Add(newBtn);
            }
        }


        private void RemoveStackPanelItems()
        {
            while (StackPanel.Children.Count > 0)
            {
                StackPanel.Children.RemoveAt(StackPanel.Children.Count - 1);
            }
        }



        private void ExitItem_Click(object sender, RoutedEventArgs e)
        {
            var login = new Login();
            login.Show();
            Close();
        }

        private void SeeBudgetStatus_Click(object sender, RoutedEventArgs e)
        {
            var budget = new StatisticWindow();
            budget.Show();
            Close();
        }

        private void PlanBudget_Click(object sender, RoutedEventArgs e)
        {
            var plan = new BudgetPlanWindow();
            plan.Show();
            Close();
        }

        private void SeeConverter_Click(object sender, RoutedEventArgs e)
        {
            var converter = new ConverterWindow();
            converter.Show();
            Close();
        }



        private void NewListItem_Click(object sender, RoutedEventArgs e)
        {
            var newList = new NewList();
            if (newList.ShowDialog() != true) return;
            MessageBox.Show(Messages.NewListAdded, "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);
            LoadToDoLists();
        }



        private void ToDoButton_Click(object sender, RoutedEventArgs e)
        {
            var id = int.Parse(((Button)sender).Name.TrimStart('_'));
            var text = ((Button)sender).Content;
            var toDoDetails = new ToDoDetails(id, text.ToString());
            toDoDetails.Show();
            Close();
        }

        private void Add_Incomes(object sender, RoutedEventArgs e)
        {
            var incomes = new IncomesWindow();
            incomes.Show();
            Close();
        }
    }
}