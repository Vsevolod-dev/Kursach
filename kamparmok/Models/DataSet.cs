namespace kamparmok.Models
{
    public class DataSet
    {
        public double[,] Values { get; set; }
        public int RowCount { get; set; }
        public int ColumnCount { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public double RangeOfVariation { get; set; }
        public int NumberOfIntervals { get; set; }
        public double Step { get; set; }
    }
}
