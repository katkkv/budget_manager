using System.Windows;
using System.Windows.Input;
using System.Text.RegularExpressions;
using System.Data;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace BudgetPlannerApp
{
    public partial class ConverterWindow : Window
    {
        private Root val = new Root();

        public ConverterWindow()
        {
            InitializeComponent();
            ClearControls();
            GetValue();
        }

        private async void GetValue()
        {
            val = await GetDataGetMethod<Root>("https://openexchangerates.org/api/latest.json?app_id=69cb235f2fe74f03baeec270066587cf");
            BindCurrency();
        }

        public static async Task<Root> GetDataGetMethod<T>(string url)
        {
            var ss = new Root();
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(1);
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var ResponceString = await response.Content.ReadAsStringAsync();
                        var ResponceObject = JsonConvert.DeserializeObject<Root>(ResponceString);
                        return ResponceObject;
                    }
                    return ss;
                }
            }
            catch
            {
                return ss;
            }
        }

        private void BindCurrency()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Text");
            dt.Columns.Add("Rate");

            dt.Rows.Add("--SELECT--", 0);
            dt.Rows.Add("BYN", val.rates.BYN);
            dt.Rows.Add("RUB", val.rates.RUB);
            dt.Rows.Add("INR", val.rates.INR);
            dt.Rows.Add("USD", val.rates.USD);
            dt.Rows.Add("NZD", val.rates.NZD);
            dt.Rows.Add("JPY", val.rates.JPY);
            dt.Rows.Add("EUR", val.rates.EUR);
            dt.Rows.Add("CAD", val.rates.CAD);
            dt.Rows.Add("ISK", val.rates.ISK);
            dt.Rows.Add("PHP", val.rates.PHP);
            dt.Rows.Add("DKK", val.rates.DKK);
            dt.Rows.Add("CZK", val.rates.CZK);
            dt.Rows.Add("RON", val.rates.RON);


            cmbFromCurrency.ItemsSource = dt.DefaultView;
            cmbFromCurrency.DisplayMemberPath = "Text";
            cmbFromCurrency.SelectedValuePath = "Rate";
            cmbFromCurrency.SelectedIndex = 0;

            cmbToCurrency.ItemsSource = dt.DefaultView;
            cmbToCurrency.DisplayMemberPath = "Text";
            cmbToCurrency.SelectedValuePath = "Rate";
            cmbToCurrency.SelectedIndex = 0;
        }

        private void ClearControls()
        {
            txtCurrency.Text = string.Empty;
            if (cmbFromCurrency.Items.Count > 0)
                cmbFromCurrency.SelectedIndex = 0;
            if (cmbToCurrency.Items.Count > 0)
                cmbToCurrency.SelectedIndex = 0;
            lblResult.Text = "";  // Очищаем метку результата
            txtCurrency.Focus();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void Convert_Click(object sender, RoutedEventArgs e)
        {
            double ConvertedValue;

            if (string.IsNullOrWhiteSpace(txtCurrency.Text))
            {
                MessageBox.Show("Пожалуйста, введите сумму", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                txtCurrency.Focus();
                return;
            }

            if (cmbFromCurrency.SelectedIndex == 0 || cmbToCurrency.SelectedIndex == 0)
            {
                MessageBox.Show("Пожалуйста, выберите валюту", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string fromRateString = cmbFromCurrency.SelectedValue.ToString();
            string toRateString = cmbToCurrency.SelectedValue.ToString();

            double fromRate = double.Parse(fromRateString);
            double toRate = double.Parse(toRateString);
            double amount = double.Parse(txtCurrency.Text);

            ConvertedValue = (toRate / fromRate) * amount;

            // Обновляем метку с результатом
            lblResult.Text = $"{cmbToCurrency.Text}: {ConvertedValue:N2}";  // Форматируем вывод
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ClearControls();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        public class Root
        {
            public Rate rates { get; set; }
        }

        public class Rate
        {
            public double BYN { get; set; }

            public double RUB { get; set; }

            public double INR { get; set; }
            public double JPY { get; set; }
            public double USD { get; set; }
            public double NZD { get; set; }
            public double EUR { get; set; }
            public double CAD { get; set; }
            public double ISK { get; set; }
            public double PHP { get; set; }
            public double DKK { get; set; }
            public double CZK { get; set; }
            public double RON { get; set; }
        }
    }
}