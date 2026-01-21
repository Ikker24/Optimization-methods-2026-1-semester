using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Ship
{
    public partial class Form1 : Form
    {
        // Создадим структуру для хранения результата, чтобы не запутаться
        public struct OptimizationResult
        {
            public int F, T, P;
            public double Profit;
        }

        public Form1()
        {
            InitializeComponent();
            SetupDataGrid();

            // Настройка NumericUpDown под бюджет
            numericUpDown1.Maximum = 1000;
            numericUpDown1.Value = 80; // бюджет по умолчанию
            numericUpDown1.Minimum = 30;
        }

        private void SetupDataGrid()
        {
            // Настраиваем колонки таблицы
            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "Тип груза";
            dataGridView1.Columns[1].Name = "Доход (млн)";
            dataGridView1.Columns[2].Name = "Расход (тыс)";
            dataGridView1.Columns[3].Name = "На складе";
            dataGridView1.Columns[4].Name = "Штраф (млн)";

            // Заполняем данными из задачи
            dataGridView1.Rows.Add("Продовольствие", 4.8, 35, 1500, Math.Round(5.0 / 28.0, 3));
            dataGridView1.Rows.Add("Быт. техника", 5.8, 40, 1300, 1.0);
            dataGridView1.Rows.Add("Производство", 7.9, 50, 1200, 1.0);

            dataGridView1.AllowUserToAddRows = false; // Чтобы пользователь не наплодил лишних строк
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double budget = (double)numericUpDown1.Value;
                int capacity = 2100;

                // Запускаем расчет
                var noPenalty = Solve(false, budget, capacity);
                var withPenalty = Solve(true, budget, capacity);

                // Вывод результата
                ShowResults(noPenalty, withPenalty);

                // Фишка: прогресс-бар показывает загрузку корабля (без штрафов)
                int totalLoaded = noPenalty.F + noPenalty.T + noPenalty.P;
                progressBar1.Maximum = capacity;
                progressBar1.Value = totalLoaded;

                MessageBox.Show("Расчет завершен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Проверьте данные в таблице! " + ex.Message);
            }
        }

        private OptimizationResult Solve(bool applyPenalty, double budget, int capacity)
        {
            // Считываем всё из таблицы динамически
            double incF = GetVal(0, 1); double costF = GetVal(0, 2) / 1000.0; int maxF = (int)GetVal(0, 3); double penF = GetVal(0, 4);
            double incT = GetVal(1, 1); double costT = GetVal(1, 2) / 1000.0; int maxT = (int)GetVal(1, 3); double penT = GetVal(1, 4);
            double incP = GetVal(2, 1); double costP = GetVal(2, 2) / 1000.0; int maxP = (int)GetVal(2, 3); double penP = GetVal(2, 4);

            OptimizationResult best = new OptimizationResult();
            best.Profit = double.MinValue;

            // Твой оптимизированный алгоритм перебора
            for (int f = 0; f <= maxF; f++)
            {
                if (f * costF > budget) break;
                for (int t = 0; t <= maxT; t++)
                {
                    int currentWeight = f + t;
                    if (currentWeight > capacity || (f * costF + t * costT) > budget) break;

                    // Вычисляем максимум для третьего товара сразу, без третьего цикла (для скорости)
                    int pLimitByCap = capacity - currentWeight;
                    int pLimitByStorage = maxP;
                    double remainingBudget = budget - (f * costF + t * costT);
                    int pLimitByBudget = (int)(remainingBudget / costP);

                    int p = Math.Min(pLimitByCap, Math.Min(pLimitByStorage, pLimitByBudget));
                    if (p < 0) p = 0;

                    double currentProfit = f * (incF - costF) + t * (incT - costT) + p * (incP - costP);

                    if (applyPenalty)
                    {
                        currentProfit -= (maxF - f) * penF + (maxT - t) * penT + (maxP - p) * penP;
                    }

                    if (currentProfit > best.Profit)
                    {
                        best.Profit = currentProfit;
                        best.F = f; best.T = t; best.P = p;
                    }
                }
            }
            best.Profit = Math.Round(best.Profit, 2);
            return best;
        }

        private double GetVal(int row, int col) => Convert.ToDouble(dataGridView1.Rows[row].Cells[col].Value);

        private void ShowResults(OptimizationResult res1, OptimizationResult res2)
        {
            // Вместо обычного текста сделаем красивое окно или выведем в MessageBox
            // Но лучше добавить Label на форму. Пока выведем сводку:
            string info = $"РЕЗУЛЬТАТЫ:\n\n" +
                          $"Без штрафов:\n- Прибыль: {res1.Profit} млн\n- Состав: {res1.F}/{res1.T}/{res1.P}\n\n" +
                          $"Со штрафами:\n- Прибыль: {res2.Profit} млн\n- Состав: {res2.F}/{res2.T}/{res2.P}";

            // Если хочешь оставить TextBox, просто раскомментируй:
            // txtResult.Text = info; 
            MessageBox.Show(info, "Итоговые показатели");
        }
    }
}