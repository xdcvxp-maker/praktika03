using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace BankAppVersion2
{
    public partial class Form1 : Form
    {
        private DataTable scheduleTable;
        private string jsonPath = Path.Combine(Application.StartupPath, "credit_schedule.json");

        public Form1()
        {
            InitializeComponent();
            InitializeScheduleTable();
        }

        private void InitializeScheduleTable()
        {
            scheduleTable = new DataTable("CreditSchedule");
            scheduleTable.Columns.Add("№ Месяца", typeof(int));
            scheduleTable.Columns.Add("Платеж (руб)", typeof(double));
            scheduleTable.Columns.Add("Погашение процентов", typeof(double));
            scheduleTable.Columns.Add("Погашение долга", typeof(double));
            scheduleTable.Columns.Add("Остаток долга", typeof(double));

            dataGridViewSchedule.DataSource = scheduleTable;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(jsonPath))
                {
                    scheduleTable.Clear();
                    scheduleTable.ReadXml(jsonPath);
                }
            }
            catch { /* Пропуск, если файл пустой */ }
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            // 1. Проверка ввода
            if (!double.TryParse(textBoxSum.Text, out double loanAmount) || loanAmount <= 0)
            {
                MessageBox.Show("Введите корректную сумму кредита!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(textBoxRate.Text, out double annualRate) || annualRate <= 0)
            {
                MessageBox.Show("Введите корректную процентную ставку!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int months = (int)numericMonths.Value;

            // 2. Сложный вычислительный процесс (Расчет аннуитета)
            double monthlyRate = annualRate / 12 / 100; // Месячная процентная ставка
            double monthlyPayment = loanAmount * (monthlyRate * Math.Pow(1 + monthlyRate, months)) / (Math.Pow(1 + monthlyRate, months) - 1);

            if (double.IsNaN(monthlyPayment) || double.IsInfinity(monthlyPayment))
            {
                monthlyPayment = loanAmount / months; // Если ставка 0%
            }

            // Выводим общие итоги
            double totalPaid = monthlyPayment * months;
            double overpayment = totalPaid - loanAmount;

            labelResult.Text = $"Ежемесячный платеж: {monthlyPayment:F2} руб.";
            labelOverpayment.Text = $"Переплата по кредиту: {overpayment:F2} руб.";

            // 3. Формирование динамической таблицы графика платежей в цикле
            scheduleTable.Rows.Clear();
            double remainingDebt = loanAmount;

            for (int i = 1; i <= months; i++)
            {
                double interestPayment = remainingDebt * monthlyRate; // Сколько идет на проценты
                double principalPayment = monthlyPayment - interestPayment; // Сколько идет на основной долг
                remainingDebt -= principalPayment; // Уменьшаем остаток долга

                if (remainingDebt < 0 || i == months) remainingDebt = 0; // Корректировка округления в последний месяц

                DataRow row = scheduleTable.NewRow();
                row["№ Месяца"] = i;
                row["Платеж (руб)"] = Math.Round(monthlyPayment, 2);
                row["Погашение процентов"] = Math.Round(interestPayment, 2);
                row["Погашение долга"] = Math.Round(principalPayment, 2);
                row["Остаток долга"] = Math.Round(remainingDebt, 2);
                scheduleTable.Rows.Add(row);
            }

            // 4. Автономное сохранение результатов
            try
            {
                scheduleTable.WriteXml(jsonPath, XmlWriteMode.WriteSchema);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения сессии: " + ex.Message);
            }
        }
    }
}

