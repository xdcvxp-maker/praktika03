using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace BankAppVersion1
{
    public partial class Form1 : Form
    {
        // Создаем собственную виртуальную таблицу в памяти
        private DataTable localTable;
        private string jsonPath = Path.Combine(Application.StartupPath, "bank_data.json");

        public Form1()
        {
            InitializeComponent();
            InitializeLocalTable();
        }

        // Настраиваем структуру таблицы точно как в вашей БД
        private void InitializeLocalTable()
        {
            localTable = new DataTable("Calculations");

            DataColumn idColumn = new DataColumn("ID", typeof(int));
            idColumn.AutoIncrement = true;
            idColumn.AutoIncrementSeed = 1;
            idColumn.AutoIncrementStep = 1;

            localTable.Columns.Add(idColumn);
            localTable.Columns.Add("SumVal", typeof(double));
            localTable.Columns.Add("RateVal", typeof(double));
            localTable.Columns.Add("ResultVal", typeof(double));

            // Привязываем таблицу к вашей DataGridView на форме
            dataGridView1.DataSource = localTable;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Отключаем автоматический код от мастера Visual Studio, чтобы он не вызывал ошибку OLE DB
            // Наш проект теперь загружает данные из локального текстового файла сохраненных расчетов
            try
            {
                if (File.Exists(jsonPath))
                {
                    localTable.Clear();
                    localTable.ReadXml(jsonPath);
                }
            }
            catch { /* Если файл пустой или поврежден, просто начнем с пустой таблицы */ }
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            // 1. Валидация данных
            if (!double.TryParse(textBoxSum.Text, out double sumVal) || sumVal < 0)
            {
                MessageBox.Show("Введите корректное число в поле Сумма", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(textBoxRate.Text, out double rateVal) || rateVal < 0)
            {
                MessageBox.Show("Введите корректное число в поле Ставка", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Легкий вычислительный процесс
            double resultVal = sumVal * (1 + (rateVal / 100));
            labelResult.Text = $"Результат: {resultVal:F2}";

            // 3. Сохранение без OLE DB
            try
            {
                // Добавляем строку в нашу локальную таблицу
                DataRow newRow = localTable.NewRow();
                newRow["SumVal"] = Math.Round(sumVal, 2);
                newRow["RateVal"] = Math.Round(rateVal, 2);
                newRow["ResultVal"] = Math.Round(resultVal, 2);
                localTable.Rows.Add(newRow);

                // Сохраняем всю таблицу в локальный файл
                localTable.WriteXml(jsonPath, XmlWriteMode.WriteSchema);

                textBoxSum.Clear();
                textBoxRate.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
