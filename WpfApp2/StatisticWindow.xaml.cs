using BudgetPlannerApp.Repository.Interface;
using BudgetPlannerApp.Repository;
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
using BudgetPlannerApp.Consts;
using System.Numerics;
using BudgetPlannerApp.Model;
using LiveCharts;
using LiveCharts.Wpf;
using ControlzEx.Theming;
using System.Drawing;
using Microsoft.VisualBasic.ApplicationServices;
using System.ComponentModel;


namespace BudgetPlannerApp
{
    public partial class StatisticWindow : Window,INotifyPropertyChanged
    {
        private readonly IItemRepository _itemRepository;
        private readonly IIncomesRepository _incomeRepository;
        private readonly IExpenseCategoryRepository _expenseCategoryRepository;
        private SeriesCollection _seriesCollection;

        public SeriesCollection SeriesCollection {
            get{ return _seriesCollection; }
            set { 
                _seriesCollection = value;
                OnPropertyChanged(nameof(SectionsCollection));}
            }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public StatisticWindow()
        {
            InitializeComponent();
            _itemRepository = new ItemRepository();
            _incomeRepository = new IncomesRepository();
            _expenseCategoryRepository = new ExpenseCategoryRepository();
            CalculateTotalExpense();
            CalculateTotalIncomes();
            CalculateTotalBalance();
            DataContext = this;

            endDatePicker.SelectedDateChanged += DatePicker_SelectedDateChanged;
            startDatePicker.SelectedDateChanged += DatePicker_SelectedDateChanged;

            LoadExpenseCatigories();
            LoadCategoryList();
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

        //сумма расходов
        private void CalculateTotalExpense()
        {
            DateTime startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime endDate = DateTime.MaxValue;

            int currentUserId = SessionInfo.UserId;
            decimal totalExpense = _itemRepository.GetTotalExpenseByDate(currentUserId, startDate,endDate);

            var totalExpenseLabel = (TextBlock)FindName("totalExpenseLabel");

            if (totalExpenseLabel != null)
            {
                totalExpenseLabel.Text = $"{totalExpense:C2}";
            }
        }


        //сумма расходов по дате
        private void CalculateTotalExpenseByDate() {
            DateTime startDate = startDatePicker.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = endDatePicker.SelectedDate ?? DateTime.MaxValue;

            int currentUserId = SessionInfo.UserId;
            decimal totalExpense = _itemRepository.GetTotalExpenseByDate(currentUserId, startDate,endDate);

            var totalExpenseLabel = (TextBlock)FindName("totalExpenseLabel");

            if (totalExpenseLabel != null)
            {
                totalExpenseLabel.Text = $"{totalExpense:C2}";
            }
        }


        //сумма доходов
        private void CalculateTotalIncomes()
        {
            DateTime startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime endDate = DateTime.MaxValue;

            int currentUserId = SessionInfo.UserId;
            decimal totalIncomes = _incomeRepository.GetTotalIncomesByDate(currentUserId, startDate, endDate);
            var totalIncomesLabel = (TextBlock)FindName("totalIncomesLabel");
            if(totalIncomesLabel != null)
            {
                totalIncomesLabel.Text = $"{totalIncomes:C2}";
            }
        }


        //сумма доходов по дате
        private void CalculateTotalIncomesByDate()
        {
            DateTime startDate = startDatePicker.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = endDatePicker.SelectedDate ?? DateTime.MaxValue;

            int currentUserId = SessionInfo.UserId;
            decimal totalIncomes = _incomeRepository.GetTotalIncomesByDate(currentUserId, startDate,endDate);
            var totalIncomesLabel = (TextBlock)FindName("totalIncomesLabel");
            if (totalIncomesLabel != null)
            {
                totalIncomesLabel.Text = $"{totalIncomes:C2}";
            }
        }


        //баланс
        private void CalculateTotalBalance()
        {
            DateTime startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime endDate = DateTime.MaxValue;

            int currentUserId = SessionInfo.UserId;
            decimal totalIncomes = _incomeRepository.GetTotalIncomesByDate(currentUserId,startDate,endDate);
            decimal totalExpense = _itemRepository.GetTotalExpenseByDate(currentUserId,startDate,endDate);
            decimal balance = totalIncomes - totalExpense;

            var currentBalance = (TextBlock)FindName("CurrentBalance");
            if (currentBalance != null)
            {
                currentBalance.Text = $"{balance:C2}";
            }
        }


        //баланс по дате
        private void CalculateTotalBalanceByDate()
        {
            DateTime startDate = startDatePicker.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = endDatePicker.SelectedDate ?? DateTime.MaxValue;

            int currentUserId = SessionInfo.UserId;
            decimal totalIncomes = _incomeRepository.GetTotalIncomesByDate(currentUserId,startDate,endDate);
            decimal totalExpense = _itemRepository.GetTotalExpenseByDate(currentUserId, startDate, endDate);
            decimal balance = totalIncomes - totalExpense;

            var currentBalance = (TextBlock)FindName("CurrentBalance");
            if (currentBalance != null)
            {
                currentBalance.Text = $"{balance:C2}";
            }
        }


        private void LoadExpenseCatigories()
        {
            List<ExpenseCategory> expeseCategories = _expenseCategoryRepository.GetExpenseCategoriesList();

            SeriesCollection = new SeriesCollection();

            var colors = new List<System.Windows.Media.Color>
            {
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF00FF"),
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#99FF33"),
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#9900FF"),
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFF00"),
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#3333FF"),
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CC99FF"),
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#9999FF")
            };

            int colorIndex = 0;

            DateTime startDate = startDatePicker.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = endDatePicker.SelectedDate ?? DateTime.MaxValue;

            DateTime currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            if (startDate == DateTime.MinValue || endDate == DateTime.MaxValue)
            {
                foreach (var category in expeseCategories)
                {
                    var sectorColor = colors[colorIndex % colors.Count];
                    var totalExpense = _itemRepository.GetTotalExpenseByCategoryIdAndDate(SessionInfo.UserId, category.Id,currentMonth,endDate);
                    SeriesCollection.Add(new PieSeries
                    {
                        Title = category.Name,
                        Values = new ChartValues<decimal> { totalExpense },
                        Fill = new SolidColorBrush(sectorColor)
                    });
                    colorIndex++;
                }
            }
            else
            {
                foreach (var category in expeseCategories)
                {
                    var sectorColor = colors[colorIndex % colors.Count];
                    var totalExpense = _itemRepository.GetTotalExpenseByCategoryIdAndDate(SessionInfo.UserId, category.Id, startDate, endDate);
                    SeriesCollection.Add(new PieSeries
                    {
                        Title = category.Name,
                        Values = new ChartValues<decimal> { totalExpense },
                        Fill = new SolidColorBrush(sectorColor)
                    });
                    colorIndex++;
                }
            }
            OnPropertyChanged(nameof(SeriesCollection));
        }



        private void DatePicker_SelectedDateChanged(object sender, EventArgs e)
        {
            CalculateTotalIncomesByDate();
            CalculateTotalExpenseByDate();
            CalculateTotalBalanceByDate();
            LoadCategoryList();
            LoadExpenseCatigories();
        }

        private void LoadCategoryList()
        {
            DateTime startDate = startDatePicker.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = endDatePicker.SelectedDate ?? DateTime.MaxValue;
            DateTime currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);


            if (startDate == DateTime.MinValue && endDate == DateTime.MaxValue)
            {
                List<ExpenseCategory> monthCategories = _expenseCategoryRepository.GetExpenseCategoriesList();
                List<CategoryExpenseData> categoryExpenseCurrentList = new List<CategoryExpenseData>();

                foreach (var category in monthCategories)
                {
                    var totalExpense = _itemRepository.GetTotalExpenseByCategoryIdAndDate(SessionInfo.UserId, category.Id, currentMonth, endDate);
                    categoryExpenseCurrentList.Add(new CategoryExpenseData
                    {
                        CategoryName = category.Name,
                        TotalExpense = totalExpense
                    });

                }
                categoryListView.ItemsSource = categoryExpenseCurrentList;
            }
            else
            {
                List<ExpenseCategory> categories = _expenseCategoryRepository.GetExpenseCategoriesList();
                List<CategoryExpenseData> categoryExpenseDataList = new List<CategoryExpenseData>();


                foreach (var category in categories)
                {
                    var totalExpense = _itemRepository.GetTotalExpenseByCategoryIdAndDate(SessionInfo.UserId, category.Id, startDate, endDate);
                    categoryExpenseDataList.Add(new CategoryExpenseData
                    {
                        CategoryName = category.Name,
                        TotalExpense = totalExpense
                    });

                }
                categoryListView.ItemsSource = categoryExpenseDataList;
            }

           
        }

        private void categoryListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }

    public class CategoryExpenseData
    {
        public string CategoryName { get; set; }
        public decimal TotalExpense { get; set; }
    }
}
