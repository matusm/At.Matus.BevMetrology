namespace At.Matus.BevMetrology
{
    public class CieTable
    {
        public string Name { get; }
        public int MinWavelength { get; } = 0;
        public double[] Tabulated { get; }
        public int MaxWavelength => MinWavelength + Tabulated.Length - 1;
        public int Length => Tabulated.Length;

        public CieTable(string name, int minWavelength, double[] tabulated)
        {
            Name = name;
            MinWavelength = minWavelength;
            Tabulated = tabulated;
        }

        // Convert an array of values to a function that returns the value for a given integer wavelength
        public double ToFunction(int lambda)
        {
            int index = lambda - MinWavelength;
            if (index < 0)
                return 0.0;
            if (index >= Tabulated.Length)
                return 0.0;
            return Tabulated[index];
        }

        public decimal SumAllValuesOfArray()
        {
            decimal sum = 0.0m;
            foreach (var value in Tabulated)
                sum += (decimal)value;
            return sum;
        }
    }
}
