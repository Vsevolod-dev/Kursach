using System;
using System.Windows.Forms;
using kamparmok.Models;
using kamparmok.Services;

namespace kamparmok
{
    public partial class MainForm : Form
    {
        private string _fileName;
        private DataSet _data;
        private readonly StatisticsCalculator _calc = new StatisticsCalculator();

        public MainForm()
        {
            InitializeComponent();
        }

        private void fOpen_File_Click(object sender, EventArgs e)
        {
            try
            {
                fInput_table.Rows.Clear();
                fInput_table.Columns.Clear();
                fResult_table.Rows.Clear();
                fResult_table.Columns.Clear();

                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = ".CSV файлы (*.csv)|*.csv|All files(*.*)|*.*";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                _fileName = dialog.FileName;
                this.Text = "Файл: " + _fileName;

                _data = new CsvReader().Read(_fileName);

                for (int i = 0; i < _data.ColumnCount; i++)
                    fInput_table.Columns.Add("", "");
                for (int i = 0; i < _data.RowCount; i++)
                {
                    fInput_table.Rows.Add();
                    for (int j = 0; j < _data.ColumnCount; j++)
                        fInput_table[j, i].Value = _data.Values[i, j];
                }
                dialog.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("При открытии файла произошла следующая ошибка \n" + ex.Message);
            }
        }

        private void fCalculation_button_Click(object sender, EventArgs e)
        {
            try
            {
                fResult_table.Rows.Clear();
                fResult_table.Columns.Clear();

                _data.NumberOfIntervals = Convert.ToInt32(fCount_interval.Text);
                int alphaIndex = checkedListBoxAlpha.SelectedIndex;

                var result = _calc.CalculateNormal(_data, alphaIndex);

                fResult_table.Columns.Add("", "Интервал лев.");
                fResult_table.Columns.Add("", "Интервал пр.");
                fResult_table.Columns.Add("", "Частоты");
                fResult_table.Columns.Add("", "Середины");
                fResult_table.Columns.Add("", "Вспом.");
                fResult_table.Columns.Add("", "Теор. частоты");

                for (int i = 0; i < _data.NumberOfIntervals; i++)
                    fResult_table.Rows.Add(
                        result.IntervalLeftBorders[i],
                        result.IntervalRightBorders[i],
                        result.EmpiricalFrequencies[i],
                        result.MiddleIntervals[i],
                        Math.Pow(result.MiddleIntervals[i] - result.MeanValue, 2) * result.EmpiricalFrequencies[i],
                        result.TheoreticalFrequencies[i]
                    );

                labelForIntervals.Text = result.ResultMessage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка при рассчетах \n" + ex.Message);
            }
        }

        private void buttonUniform_Click_1(object sender, EventArgs e)
        {
            try
            {
                fResult_table.Rows.Clear();
                fResult_table.Columns.Clear();

                _data.NumberOfIntervals = Convert.ToInt32(fCount_interval.Text);
                int alphaIndex = checkedListBoxAlpha.SelectedIndex;

                var result = _calc.CalculateUniform(_data, alphaIndex);

                fResult_table.Columns.Add("", "Интервал лев.");
                fResult_table.Columns.Add("", "Интервал пр.");
                fResult_table.Columns.Add("", "Хи-квадрат");

                for (int i = 0; i < _data.NumberOfIntervals; i++)
                    fResult_table.Rows.Add(
                        result.IntervalLeftBorders[i],
                        result.IntervalRightBorders[i],
                        Math.Pow(result.EmpiricalFrequencies[i] - result.TheoreticalFrequencies[i], 2) / result.TheoreticalFrequencies[i]
                    );

                labelForIntervals.Text = result.ResultMessage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка при рассчетах \n" + ex.Message);
            }
        }

        private void fBinominal_button_Click(object sender, EventArgs e)
        {
            try
            {
                fResult_table.Rows.Clear();
                fResult_table.Columns.Clear();

                _data.NumberOfIntervals = Convert.ToInt32(fCount_interval.Text);

                var result = _calc.CalculateBinomial(_data);

                fResult_table.Columns.Add("", "Интервал лев.");
                fResult_table.Columns.Add("", "Интервал пр.");
                fResult_table.Columns.Add("", "P(X=i)");
                fResult_table.Columns.Add("", "Теор. частоты");
                fResult_table.Columns.Add("", "Хи-квадрат");

                for (int i = 0; i < _data.NumberOfIntervals; i++)
                    fResult_table.Rows.Add(
                        result.IntervalLeftBorders[i],
                        result.IntervalRightBorders[i],
                        Math.Round(result.TheoreticalFrequencies[i] / (_data.RowCount * _data.ColumnCount), 4),
                        result.TheoreticalFrequencies[i],
                        Math.Pow(result.EmpiricalFrequencies[i] - result.TheoreticalFrequencies[i], 2) / result.TheoreticalFrequencies[i]
                    );

                labelForIntervals.Text = result.ResultMessage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка при рассчетах \n" + ex.Message);
            }
        }

        private void buttonChart_Click_1(object sender, EventArgs e)
        {
            try
            {
                fResult_table.Rows.Clear();
                fResult_table.Columns.Clear();
                chartIntervals.Series[0].Points.Clear();

                _data.NumberOfIntervals = Convert.ToInt32(fCount_interval.Text);
                double[] frequencies = _calc.BuildHistogram(_data);

                fResult_table.Columns.Add("", "Интервал лев.");
                fResult_table.Columns.Add("", "Интервал пр.");
                fResult_table.Columns.Add("", "Частоты");

                double left = _data.Min;
                for (int i = 0; i < _data.NumberOfIntervals; i++)
                {
                    double right = Math.Round(left + _data.Step, 2);
                    double middle = (left + right) / 2;
                    fResult_table.Rows.Add(left, right, frequencies[i]);
                    chartIntervals.Series[0].Points.AddXY(middle, frequencies[i]);
                    left = right;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка при рассчетах \n" + ex.Message);
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Csv файлы (*.csv)|*.csv|All files(*.*)|*.*";
            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;
            try
            {
                _fileName = saveFileDialog.FileName;
                this.Text = _fileName;
                using (var wr = new System.IO.StreamWriter(_fileName, false, System.Text.Encoding.GetEncoding(1251)))
                {
                    for (int i = 0; i < fResult_table.Rows.Count; i++)
                    {
                        for (int j = 0; j < fResult_table.Columns.Count; j++)
                        {
                            wr.Write(fResult_table[j, i].Value);
                            wr.Write(";");
                        }
                        wr.Write("\n");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chartIntervals_Click(object sender, EventArgs e) { }

        private void splitContainer1_Panel2_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }

        private void splitContainer1_Panel2_Paint_1(object sender, System.Windows.Forms.PaintEventArgs e) { }

        private void Clear_input_table_Click(object sender, EventArgs e)
        {
            fInput_table.Rows.Clear();
            fInput_table.Columns.Clear();
        }

        private void Clear_result_table_Click_1(object sender, EventArgs e)
        {
            fResult_table.Rows.Clear();
            fResult_table.Columns.Clear();
        }

        private void clearChart_Click(object sender, EventArgs e)
        {
            chartIntervals.Series[0].Points.Clear();
        }

        private void fInput_table_CellContentClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e) { }
    }
}
