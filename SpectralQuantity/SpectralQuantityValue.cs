using System;

namespace At.Matus.BevMetrology
{
    public class SpectralQuantityValue : IComparable<SpectralQuantityValue>
    {
        public double Lambda { get; }
        public double Value { get; }
        public double Uncertainty { get; internal set; } = 0.0;

        public SpectralQuantityValue(double lambda, double value) : this(lambda, value, 0.0) { }

        public SpectralQuantityValue(double lambda, double value, double uncertainty)
        {
            Lambda = lambda;
            Value = value;
            Uncertainty = uncertainty;
        }

        public int CompareTo(SpectralQuantityValue other) => Lambda.CompareTo(other.Lambda);
    }
}
