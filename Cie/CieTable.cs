namespace At.Matus.BevMetrology
{
    public class CieTable
    {
        public string Name { get; }
        public int MinWavelength { get; } = 0;
        public double[] TableValues { get; }
        public int MaxWavelength => MinWavelength + TableValues.Length - 1;
        public int Length => TableValues.Length;

        public CieTable(string name, int minWavelength, double[] tableValues)
        {
            Name = name;
            MinWavelength = minWavelength;
            TableValues = tableValues;
        }

        // Convert an array of values to a function that returns the value for a given integer wavelength
        public double ToFunction(int lambda)
        {
            int index = lambda - MinWavelength;
            if (index < 0)
                return 0.0;
            if (index >= TableValues.Length)
                return 0.0;
            return TableValues[index];
        }

        public decimal SumAllValuesOfTable()
        {
            decimal sum = 0.0m;
            foreach (var value in TableValues)
                sum += (decimal)value;
            return sum;
        }
    }
}
