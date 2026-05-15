namespace kamparmok.Services
{
    public class CalculationResult
    {
        public double Xemp { get; set; }
        public double Xtheor { get; set; }
        public double[] EmpiricalFrequencies { get; set; }
        public double[] TheoreticalFrequencies { get; set; }
        public double[] MiddleIntervals { get; set; }
        public double[] IntervalLeftBorders { get; set; }
        public double[] IntervalRightBorders { get; set; }
        public double MeanValue { get; set; }
        public double StdDev { get; set; }
        public double SumTheoreticalFrequencies { get; set; }
        public bool FitsDistribution { get; set; }
        public string ResultMessage { get; set; }
    }
}
