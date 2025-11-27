using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace menedzer
{
    public partial class MainWindow : Window
    {
        private List<Transaction> transactions = new List<Transaction>();
        private readonly string filePath = "data.json";

        public MainWindow()
        {
            InitializeComponent();
            TransactionGrid.LoadingRow += TransactionGrid_LoadingRow;
            LoadData();
            RefreshUI();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(AmountBox.Text, out decimal kwota))
            {
                MessageBox.Show("Niepoprawna kwota!");
                return;
            }

            var item = new Transaction
            {
                Name = NameBox.Text,
                Amount = kwota,
                Category = (CategoryBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Date = DateBox.SelectedDate ?? DateTime.Today
            };

            transactions.Add(item);
            SaveData();
            RefreshUI();
        }

        private void RefreshUI()
        {
            TransactionGrid.ItemsSource = null;
            TransactionGrid.ItemsSource = transactions;
            IncomeText.Text = transactions.Where(t => t.Amount > 0)
                                          .Sum(t => t.Amount)
                                          .ToString("0.00");

            ExpenseText.Text = Math.Abs(transactions.Where(t => t.Amount < 0)
                                                    .Sum(t => t.Amount))
                                                    .ToString("0.00");

            BalanceText.Text = transactions.Sum(t => t.Amount).ToString("0.00");
        }

        private void TransactionGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is Transaction t)
            {
                e.Row.Foreground = t.Amount >= 0 ? Brushes.Green : Brushes.Red;
            }
        }

        private void SaveData()
        {
            var json = JsonSerializer.Serialize(transactions);
            File.WriteAllText(filePath, json);
        }

        private void LoadData()
        {
            if (!File.Exists(filePath))
                return;

            var json = File.ReadAllText(filePath);
            transactions = JsonSerializer.Deserialize<List<Transaction>>(json) ?? new List<Transaction>();
        }
    }

    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
    }
}