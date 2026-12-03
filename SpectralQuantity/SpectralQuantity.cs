using System;
using System.Collections.Generic;
using System.Linq;

namespace At.Matus.BevMetrology
{
    public partial class SpectralQuantity
    {
        public SpectralQuantity(string name) => Name = name.Trim();

        public string Name { get; private set; }
        public double MinWavelength => spectralValues.First().Lambda;
        public double MaxWavelength => spectralValues.Last().Lambda;
        public double MinValue => GetMinValue();
        public double MaxValue => GetMaxValue();
        public int NumberOfValues => spectralValues.Count;

        public double CCT => ColorTemperature.CCT;
        public double TD => DistributionTemperature.TD;
        public ColorCoordinates Color => CalculateColor();
        public ColorTemperature ColorTemperature => CalculateCct();
        public DistributionTemperature DistributionTemperature => CalculateTD();

        public void AddValue(SpectralQuantityValue spectralValue)
        {
            spectralValues.Add(spectralValue);
            spectralValues.Sort();
        }

        public void AddValue(double wavelength, double value) => AddValue(new SpectralQuantityValue(wavelength, value));

        public void AddValue(double wavelength, double value, double uncertainty) => AddValue(new SpectralQuantityValue(wavelength, value, uncertainty));

        public void SetUncertainties(double fixedUncertainty, double relativeUncertainty)
        {
            foreach (var sqv in spectralValues)
            {
                double fixedUncertaintySquared = fixedUncertainty * fixedUncertainty;
                double relativeUncertaintySquared = relativeUncertainty * sqv.Value * relativeUncertainty * sqv.Value;
                sqv.Uncertainty = Math.Sqrt(fixedUncertaintySquared + relativeUncertaintySquared);
            }
        }

        public double GetValueFor(double wavelength)
        {
            // linear interpolation between adjecent data points
            if (wavelength < MinWavelength)
                return double.NaN;
            if (wavelength > MaxWavelength)
                return double.NaN;

            int index0 = spectralValues.FindLastIndex(x => x.Lambda <= wavelength);
            if (index0 < 0)
                return double.NaN;
            int index1 = spectralValues.FindIndex(x => x.Lambda >= wavelength);
            if (index1 < 0)
                return double.NaN;

            // we hit a existing wavelength value by chance
            if (index0 == index1)
                return spectralValues[index0].Value;

            double x0 = spectralValues[index0].Lambda;
            double x1 = spectralValues[index1].Lambda;
            double y0 = spectralValues[index0].Value;
            double y1 = spectralValues[index1].Value;

            // two values with the same wavelength
            if (x0 == x1)
                return (y0 + y1) / 2.0;

            double y = y0 + ((wavelength - x0) * (y1 - y0) / (x1 - x0));

            return y;
        }

        public double GetValueFor(int wavelength) => GetValueFor((double)wavelength);

        public double GetUncertaintyFor(double wavelength)
        {
            // linear interpolation between adjecent data points
            if (wavelength < MinWavelength)
                return double.NaN;
            if (wavelength > MaxWavelength)
                return double.NaN;

            int index0 = spectralValues.FindLastIndex(x => x.Lambda <= wavelength);
            if (index0 < 0)
                return double.NaN;
            int index1 = spectralValues.FindIndex(x => x.Lambda >= wavelength);
            if (index1 < 0)
                return double.NaN;

            // we hit a existing wavelength value by chance
            if (index0 == index1)
                return spectralValues[index0].Uncertainty;

            double x0 = spectralValues[index0].Lambda;
            double x1 = spectralValues[index1].Lambda;
            double y0 = spectralValues[index0].Uncertainty;
            double y1 = spectralValues[index1].Uncertainty;

            // two values with the same wavelength
            if (x0 == x1)
                return (y0 + y1) / 2.0;

            double y = y0 + ((wavelength - x0) * (y1 - y0) / (x1 - x0));

            return y;
        }

        public double GetUncertaintyFor(int wavelength) => GetUncertaintyFor((double)wavelength);

        public void ClearAllValues() => spectralValues.Clear();

        public static SpectralQuantity FromCieIlluminantA()
        {
            SpectralQuantity spectrum = new SpectralQuantity("CIE Illuminant A");
            for (int l = 300; l <= 830; l++)
            {
                spectrum.AddValue(new SpectralQuantityValue((double)l, BevCie.CieIlluminantA(l)));
            }
            return spectrum;
        }

        public static SpectralQuantity FromCieIlluminantD50()
        {
            SpectralQuantity spectrum = new SpectralQuantity("CIE Illuminant D50");
            for (int l = 300; l <= 830; l++)
            {
                spectrum.AddValue(new SpectralQuantityValue((double)l, BevCie.CieIlluminantD50(l)));
            }
            return spectrum;
        }

        public static SpectralQuantity FromPlanck(double temperature, double scalingWavelength)
        {
            SpectralQuantity spectrum = new SpectralQuantity($"Planck spectrum (T={temperature} K)");
            double a = 1.0 / BevCie.LPlanck(temperature, scalingWavelength);
            for (int l = 300; l <= 830; l++)
            {
                spectrum.AddValue(new SpectralQuantityValue((double)l, a * BevCie.LPlanck(temperature, l)));
            }
            return spectrum;
        }

        private double GetMinValue()
        {
            double temp = double.MaxValue;
            foreach (var s in spectralValues)
            {
                if (s.Value < temp) temp = s.Value;
            }
            return temp;
        }

        private double GetMaxValue()
        {
            double temp = double.MinValue;
            foreach (var s in spectralValues)
            {
                if (s.Value > temp) temp = s.Value;
            }
            return temp;
        }


        internal readonly List<SpectralQuantityValue> spectralValues = new List<SpectralQuantityValue>();
    }
}
