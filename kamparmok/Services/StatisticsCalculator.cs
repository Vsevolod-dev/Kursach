using System;
using System.Numerics;
using System.Text;
using kamparmok.Models;

namespace kamparmok.Services
{
    public class StatisticsCalculator
    {
        private readonly double[,] _pirsonTable = new double[6, 10]
        {
            { 6.6, 9.2, 11.3, 13.3, 15.1, 16.8, 18.5, 20.1, 21.7, 23.2 },
            { 5.0, 7.4, 9.4, 11.1, 12.8, 14.4, 16.0, 17.5, 19.0, 20.5 },
            { 3.8, 6.0, 7.8, 9.5, 11.1, 12.6, 14.1, 15.5, 16.9, 18.3 },
            { 0.0039, 0.103, 0.352, 0.711, 1.15, 1.64, 2.17, 2.73, 3.33, 3.94 },
            { 0.00098, 0.051, 0.216, 0.484, 0.831, 1.24, 1.69, 2.18, 2.70, 3.25 },
            { 0.00016, 0.020, 0.115, 0.297, 0.554, 0.872, 1.24, 1.65, 2.09, 2.56 }
        };

        private void ComputeIntervals(DataSet data)
        {
            double min = data.Values[0, 0];
            double max = data.Values[0, 0];
            for (int i = 0; i < data.RowCount; i++)
                for (int j = 0; j < data.ColumnCount; j++)
                {
                    double v = data.Values[i, j];
                    if (v > max) max = v;
                    if (v < min) min = v;
                }
            data.Min = min;
            data.Max = max;
            data.RangeOfVariation = max - min;
            data.Step = data.RangeOfVariation / data.NumberOfIntervals;
        }

        private double[] BuildLeftBorders(DataSet data)
        {
            double[] left = new double[data.NumberOfIntervals];
            left[0] = data.Min;
            for (int i = 1; i < data.NumberOfIntervals; i++)
                left[i] = Math.Round(left[i - 1] + data.Step, 2);
            return left;
        }

        private double[] BuildRightBorders(double[] left, double step, int count)
        {
            double[] right = new double[count];
            for (int i = 0; i < count; i++)
                right[i] = Math.Round(left[i] + step, 2);
            return right;
        }

        private double[] CountEmpiricalFrequencies(DataSet data, double[] left, double[] right)
        {
            double[] freq = new double[data.NumberOfIntervals];
            for (int i = 0; i < data.NumberOfIntervals; i++)
                for (int r = 0; r < data.RowCount; r++)
                    for (int c = 0; c < data.ColumnCount; c++)
                    {
                        double v = data.Values[r, c];
                        if (v >= left[i] && v <= right[i])
                            freq[i]++;
                    }
            return freq;
        }

        private double[] BuildMiddles(double[] left, double[] right)
        {
            double[] middles = new double[left.Length];
            for (int i = 0; i < left.Length; i++)
                middles[i] = (left[i] + right[i]) / 2;
            return middles;
        }

        public CalculationResult CalculateNormal(DataSet data, int alphaIndex)
        {
            ComputeIntervals(data);
            double[] left = BuildLeftBorders(data);
            double[] right = BuildRightBorders(left, data.Step, data.NumberOfIntervals);
            double[] middles = BuildMiddles(left, right);
            double[] empirical = CountEmpiricalFrequencies(data, left, right);

            int totalCount = data.RowCount * data.ColumnCount;
            double frequencySum = 0;
            double meanValue = 0;
            for (int i = 0; i < data.NumberOfIntervals; i++)
            {
                frequencySum += empirical[i];
                meanValue += middles[i] * empirical[i];
            }
            meanValue /= frequencySum;

            double sumHelp = 0;
            for (int i = 0; i < data.NumberOfIntervals; i++)
                sumHelp += Math.Pow(middles[i] - meanValue, 2) * empirical[i];

            double stdDev = Math.Sqrt(sumHelp / totalCount);

            double[] theoretical = new double[data.NumberOfIntervals];
            double sumTheoretical = 0;
            double Xemp = 0;
            for (int i = 0; i < data.NumberOfIntervals; i++)
            {
                double normDistr = (1 / (Math.Sqrt(2 * 3.14159265) * stdDev)) *
                    Math.Pow(2.71828, (-Math.Pow(middles[i] - meanValue, 2)) / (2 * Math.Pow(stdDev, 2)));
                theoretical[i] = normDistr * totalCount * data.Step;
                sumTheoretical += theoretical[i];
                Xemp += Math.Pow(empirical[i] - theoretical[i], 2) / theoretical[i];
            }

            int degreesFreedom = data.NumberOfIntervals - 3;
            double Xtheor = _pirsonTable[alphaIndex, degreesFreedom];
            bool fits = Xemp <= Xtheor;

            var sb = new StringBuilder();
            sb.AppendLine("Количество частот: " + frequencySum);
            sb.AppendLine("Среднее значение середин интервалов: " + meanValue);
            sb.AppendLine("Стандартное отклонение: " + stdDev);
            sb.AppendLine("Шаг: " + data.Step);
            sb.AppendLine("Сумма теор. частот: " + sumTheoretical);
            sb.AppendLine("Число степеней свободы: " + degreesFreedom);
            sb.AppendLine("Число Alpha: " + alphaIndex);
            sb.AppendLine("Х^2 эмперическая: " + Xemp);
            sb.AppendLine("Х^2 теоретическая: " + Xtheor);
            sb.AppendLine(fits ? "Выборка подчиняется нормальному закону распределения!"
                               : "Выборка не подчиняется нормальному закону распределения!");

            return new CalculationResult
            {
                Xemp = Xemp, Xtheor = Xtheor,
                EmpiricalFrequencies = empirical,
                TheoreticalFrequencies = theoretical,
                MiddleIntervals = middles,
                IntervalLeftBorders = left,
                IntervalRightBorders = right,
                MeanValue = meanValue, StdDev = stdDev,
                SumTheoreticalFrequencies = sumTheoretical,
                FitsDistribution = fits,
                ResultMessage = sb.ToString()
            };
        }

        public CalculationResult CalculateUniform(DataSet data, int alphaIndex)
        {
            ComputeIntervals(data);
            double[] left = BuildLeftBorders(data);
            double[] right = BuildRightBorders(left, data.Step, data.NumberOfIntervals);
            double[] empirical = CountEmpiricalFrequencies(data, left, right);

            int totalCount = data.RowCount * data.ColumnCount;
            double theorFreq = (1.0 / data.NumberOfIntervals) * totalCount;
            double[] theoretical = new double[data.NumberOfIntervals];
            double Xemp = 0;
            for (int i = 0; i < data.NumberOfIntervals; i++)
            {
                theoretical[i] = theorFreq;
                Xemp += Math.Pow(empirical[i] - theorFreq, 2) / theorFreq;
            }

            int degreesFreedom = data.NumberOfIntervals - 1;
            double Xtheor = _pirsonTable[alphaIndex, degreesFreedom];
            bool fits = Xemp <= Xtheor;

            return new CalculationResult
            {
                Xemp = Xemp, Xtheor = Xtheor,
                EmpiricalFrequencies = empirical,
                TheoreticalFrequencies = theoretical,
                MiddleIntervals = BuildMiddles(left, right),
                IntervalLeftBorders = left,
                IntervalRightBorders = right,
                FitsDistribution = fits,
                ResultMessage = fits ? "Выборка подчиняется равномерному закону распределения!"
                                     : "Выборка не подчиняется равномерному закону распределения!"
            };
        }

        public CalculationResult CalculateBinomial(DataSet data)
        {
            ComputeIntervals(data);
            double[] left = BuildLeftBorders(data);
            double[] right = BuildRightBorders(left, data.Step, data.NumberOfIntervals);
            double[] empirical = CountEmpiricalFrequencies(data, left, right);

            int totalCount = data.RowCount * data.ColumnCount;
            double M = 0;
            for (int i = 0; i < data.RowCount; i++)
                for (int j = 0; j < data.ColumnCount; j++)
                    M += data.Values[i, j];
            M = Math.Round(M / totalCount, 5);
            double p = M / totalCount;
            double q = 1 - p;

            double[] theoretical = new double[data.NumberOfIntervals];
            double Xemp = 0;
            for (int i = 0; i < data.NumberOfIntervals; i++)
            {
                BigInteger P1 = Factorial(totalCount) / (Factorial(i) * Factorial(totalCount - i));
                double P = (double)P1 * Math.Pow(p, i) * Math.Pow(q, totalCount - i);
                theoretical[i] = P * totalCount;
                Xemp += Math.Pow(empirical[i] - theoretical[i], 2) / theoretical[i];
            }

            int k = data.NumberOfIntervals - 3;
            double Xtheor = Pirson(k);
            bool fits = Xemp <= Xtheor;

            return new CalculationResult
            {
                Xemp = Xemp, Xtheor = Xtheor,
                EmpiricalFrequencies = empirical,
                TheoreticalFrequencies = theoretical,
                MiddleIntervals = BuildMiddles(left, right),
                IntervalLeftBorders = left,
                IntervalRightBorders = right,
                FitsDistribution = fits,
                ResultMessage = fits ? "Выборка подчиняется биномиальному закону распределения!"
                                     : "Выборка не подчиняется биномиальному закону распределения!"
            };
        }

        public double[] BuildHistogram(DataSet data)
        {
            ComputeIntervals(data);
            double[] left = BuildLeftBorders(data);
            double[] right = BuildRightBorders(left, data.Step, data.NumberOfIntervals);
            return CountEmpiricalFrequencies(data, left, right);
        }

        private BigInteger Factorial(int value)
        {
            BigInteger result = new BigInteger(1);
            if (value <= 1) return result;
            for (int i = 1; i < value; i++)
                result += result * i;
            return result;
        }

        private double Pirson(int k)
        {
            double[] t01 = {
                2.706,  4.605,  6.251,  7.779,  9.236,
                10.645, 12.017, 13.362, 14.684, 15.987,
                17.275, 18.549, 19.812, 21.064, 22.307,
                23.542, 24.769, 25.989, 27.204, 28.412,
                29.615, 30.813, 32.007, 33.196, 34.382,
                35.563, 36.741, 37.916, 39.087, 40.256
            };
            return t01[k - 1];
        }
    }
}
