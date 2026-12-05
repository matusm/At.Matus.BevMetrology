using System;

namespace At.Matus.BevMetrology
{
    public static partial class BevCie
    {
        // Spectral mismatch correction factor relativ to CIE Illuminant A.
        // specResponse: Relative spectral responsivity of photometer.
        // specPower: Spectral power distribution of test source.
        public static double CcfStar(Func<int, double> specResponse, Func<int, double> specPower)
        {
            double a = Integrate(CieIlluminantA, specResponse);
            double b = Integrate(specPower, CieV);
            double c = Integrate(CieIlluminantA, CieV); // this is a constant: 10789.55755440180000
            double d = Integrate(specPower, specResponse);
            return a * b / (c * d);
        }

        // Spectral mismatch correction factor relativ to CIE Illuminant A.
        // specResponse: Relative spectral responsivity of photometer.
        // temperature: Distribution temperature of test source.
        public static double CcfStar(Func<int, double> specResponse, double temperature)
        {
            double plank(int i) => LPlanck(temperature, i);
            return CcfStar(specResponse, plank);
        }

        public static double Integrate(Func<int, double> spec, Func<int, double> weight, Func<int, double> source)
        {
            double weightedSpec(int i) => spec(i) * weight(i) * source(i);
            return Integrate(weightedSpec);
        }

        public static double Integrate(Func<int, double> spec, Func<int, double> weight)
        {
            double weightedSpec(int i) => spec(i) * weight(i);
            return Integrate(weightedSpec);
        }

        // Integrate the given function over the defined wavelength range.
        // The integration is performed using a simple summation method,
        // which is suitable for discrete data points.
        // changing to decimal instead of double will be more accurate but slower,
        // so we keep double for performance reasons.
        public static double Integrate(Func<int, double> spec)
        {
            double integral = 0.0;
            for (int i = lowerIntegrationLimit; i <= upperIntegrationLimit; i++)
            {
                integral += spec(i);
            }
            return integral;
        }

        // The integration limits are defined as constants for clarity and maintainability.
        // The lower limit is set to 360 nm, and the upper limit is set to 830 nm,
        // which are standard ranges for visible light in colorimetry.
        // However, A, D65 and D50 illuminants are defined in the range of 300 nm to 830 nm!
        private const int lowerIntegrationLimit = 360;
        private const int upperIntegrationLimit = 830;

    }
}
