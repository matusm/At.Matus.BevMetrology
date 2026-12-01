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

        public static SpectralQuantity Multiply(SpectralQuantity x1, SpectralQuantity x2)
        {
            SpectralQuantity spectrum = new SpectralQuantity("x1 * x2");
            int minWavelength = (int)Math.Max(x1.MinWavelength, x2.MinWavelength);
            int maxWavelength = (int)Math.Min(x1.MaxWavelength, x2.MaxWavelength);
            for (int l = minWavelength; l <= maxWavelength; l++)
            {
                double value = x1.GetValueFor(l) * x2.GetValueFor(l);
                spectrum.AddValue(new SpectralQuantityValue((double)l, value));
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

        public SpectralQuantity Randomize(double constPart, double relPart)
        {
            var randomizedSpectralQuantity = new SpectralQuantity($"{Name} - randomized");
            foreach (var value in spectralValues)
            {
                double r1 = RandomUtil.GetUniformNoise(relPart);
                double r2 = RandomUtil.GetUniformNoise(constPart);
                double newValue = value.Value * (1.0 + r1) + r2;
                if (newValue < 0) newValue = 0.0;
                randomizedSpectralQuantity.AddValue(value.Lambda, newValue);
            }
            return randomizedSpectralQuantity;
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

        private ColorCoordinates CalculateColor()
        {
            double X2 = BevCie.Integrate(GetValueFor, BevCie.CieX2);
            double Y2 = BevCie.Integrate(GetValueFor, BevCie.CieY2);
            double Z2 = BevCie.Integrate(GetValueFor, BevCie.CieZ2);
            return new ColorCoordinates(X2, Y2, Z2);
        }

        #region Correlated color temperature (CCT) stuff
        private ColorTemperature CalculateCct()
        {
            double cctTemp = EstimateCCT(Color, 500, 100000, 100);
            double[] tPrec = { 100, 10, 1, 0.1, 0.01 };
            foreach (var deltaT in tPrec)
            {
                cctTemp = EstimateCCT(Color, cctTemp - deltaT, cctTemp + deltaT, deltaT / 10);
            }
            ColorCoordinates colorT = CalculateColorPlanck(cctTemp);
            double distance = ChromaDistance(colorT.uPrime, colorT.vPrime, Color.uPrime, Color.vPrime);
            return new ColorTemperature(cctTemp, distance);
        }

        private double EstimateCCT(ColorCoordinates color, double tMin, double tMax, double deltat)
        {
            double distanceMin = double.PositiveInfinity;
            double CCT = double.NaN;

            for (double T = tMin; T <= tMax; T = T + deltat)
            {
                ColorCoordinates colorT = SpectralQuantity.CalculateColorPlanck(T);
                double distance = ChromaDistance(colorT.uPrime, colorT.vPrime, color.uPrime, color.vPrime);

                if (distance < distanceMin)
                {
                    distanceMin = distance;
                    CCT = T;
                }
            }
            return CCT;
        }

        private static double ChromaDistance(double up, double vp, double u, double v)
        {
            double us = (up - u) * (up - u);
            double vs = (vp - v) * (vp - v);
            return Math.Sqrt(us + vs * (4.0 / 9.0));
        }

        private static ColorCoordinates CalculateColorPlanck(double t)
        {
            double LPlanck(int lamb) => BevCie.LPlanck(t, lamb);
            double X2 = BevCie.Integrate(LPlanck, BevCie.CieX2);
            double Y2 = BevCie.Integrate(LPlanck, BevCie.CieY2);
            double Z2 = BevCie.Integrate(LPlanck, BevCie.CieZ2);
            return new ColorCoordinates(X2, Y2, Z2);
        }
        #endregion

        #region Distribution temperature (TD) stuff

        //private const double lowerWavelengthLimitTD = 360;
        //private const double upperWavelengthLimitTD = 830;
        private const double lowerWavelengthLimitTD = 400;
        private const double upperWavelengthLimitTD = 750;
        private const double scalingWavelengthTD = 560;

        private DistributionTemperature CalculateTD()
        {
            double dtTemp = FitTD(500, 100000, 100);
            double[] tPrec = { 100, 10, 1, 0.1, 0.01 };
            foreach (var deltaT in tPrec)
            {
                dtTemp = FitTD(dtTemp - deltaT, dtTemp + deltaT, deltaT / 10);
            }
            double maxDev = MaxDeviationOfFit(dtTemp);
            return new DistributionTemperature(dtTemp, maxDev);
        }

        private double MaxDeviationOfFit(double temperature)
        {
            double a = ScalingFactor(temperature, scalingWavelengthTD);
            double maxDev = 0;
            double dev;
            foreach (var sqv in spectralValues)
            {
                if (sqv.Lambda < lowerWavelengthLimitTD || sqv.Lambda > upperWavelengthLimitTD)
                {
                    dev = 0;
                }
                else
                {
                    dev = Math.Abs((sqv.Value - a * BevCie.LPlanck(temperature, sqv.Lambda)) / sqv.Value);
                }
                if (dev > maxDev)
                {
                    maxDev = dev;
                }

            }
            return maxDev;
        }

        private double FitTD(double tMin, double tMax, double deltat)
        {
            double distanceMin = double.PositiveInfinity;
            double TD = double.NaN;

            for (double T = tMin; T <= tMax; T = T + deltat)
            {
                double distance = GoodnessTD(T);
                if (distance < distanceMin)
                {
                    distanceMin = distance;
                    TD = T;
                }
            }
            return TD;
        }

        private double ScalingFactor(double temperature, double wavelength)
        {
            double st = GetValueFor(wavelength);
            double sp = BevCie.LPlanck(temperature, wavelength);
            return st / sp; // TODO DANGER!
        }

        private double GoodnessTD(double temperature)
        {
            double a = ScalingFactor(temperature, scalingWavelengthTD);
            return BevCie.Integrate(FitFunction);

            double FitFunction(int wavelength) //TODO will not work for UV, IR !
            {
                if (wavelength < lowerWavelengthLimitTD) return 0;
                if (wavelength > upperWavelengthLimitTD) return 0;
                double st = GetValueFor(wavelength);
                double sp = BevCie.LPlanck(temperature, wavelength);
                return (1 - st / (a * sp)) * (1 - st / (a * sp));
            }
        }
        #endregion

        private readonly List<SpectralQuantityValue> spectralValues = new List<SpectralQuantityValue>();
    }
}
