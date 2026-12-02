using System;

namespace At.Matus.BevMetrology
{
    public static partial class BevCie
    {

        public static double K_cd = 683.0; // lm/W

        // Spectral radiance of a black body
        // T: Thermodynamic temperature in K
        // wavelength: Wavelength in air, in nm
        // returns: Spectral radiance in W.m^-2.nm^-1.sr^-1
        // Reference: PTB Mitteilungen 107 6/97, p.397
        // Lichtgeschwindigkeit:     c  = 299 792458 m/s
        // Brechzahl fuer Normalluft n  = 1.00028
        // 1.Strahlungskonstante     c1 = 3.7417749e-16 W.s^2
        // 2.Strahlungskonstante     c2 = 1.438769e-2 m.K
        // Update! SI 2019
        // Wellenlänge in Vakuum
        // 1.Strahlungskonstante     c1 = 1.191 042 972 E-16 W m^2 sr^-1
        // 2.Strahlungskonstante     c2 = 1.438 776 877 5 E-2 m K
        public static double LPlanck(double T, double wavelength)
        {
            const double c1 = 1.191_042_972e20; // ob wirklich?
            const double c2 = 1.438_776_877_5e7;
            double L = c1 / (wavelength * wavelength * wavelength * wavelength * wavelength * (Math.Exp(c2 / (wavelength * T)) - 1.0));
            return L;
        }
        public static double LPlanck(double T, int wavelength) => LPlanck(T, (double)wavelength);

        // CIE Illuminant A
        // ÖNORM EN ISO/CIE 11664-2:2023
        // entspricht T = 2855.496 K
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: CIE Standard Illuminants for Colorimetry
        public static double CieIlluminantA(double wavelength)
        {
            double nwn = 560.0 / wavelength;
            double nwn5 = nwn * nwn * nwn * nwn * nwn;
            //return nwn5 * 100 * (Math.Exp(1435000.0 / 159488.0) - 1.0) / (Math.Exp(14350000.0 / (2848.0 * wavelength)) - 1.0);
            return nwn5 * 808219.20955666085244714 / (Math.Exp(5038.623595505617977528089887640 / wavelength) - 1.0);
        }
        public static double CieIlluminantA(int wavelength) => CieIlluminantA((double)wavelength);

        // CIE Illuminant D65
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: ÖNORM EN ISO/CIE 11664-2:2023
        public static double CieIlluminantD65(int wavelength) => ConvertArrayToFunction(wavelength, _cieD65, 300);

        // CIE Illuminant D50
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: ÖNORM EN ISO/CIE 11664-2:2023
        public static double CieIlluminantD50(int wavelength) => ConvertArrayToFunction(wavelength, _cieD50, 300);

        // CIE Illuminant L41
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: CIE 251:2023
        public static double CieIlluminantL41(int wavelength) => ConvertArrayToFunction(wavelength, _cieL41, 360);

        // Spectral luminous efficiency for photopic vision
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: Rapport BIPM-2019/05
        public static double CieV(int wavelength) => ConvertArrayToFunction(wavelength, _cieV, 360);

        // Spectral luminous efficiency for scotopic vision
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: Rapport BIPM-2019/05
        public static double CieVs(int wavelength) => ConvertArrayToFunction(wavelength, _cieVs, 380);

        // CIE 1931 colour-matching function, x_bar
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: Rapport BIPM-2019/05
        public static double CieX2(int wavelength) => ConvertArrayToFunction(wavelength, _cieX2, 360);

        // CIE 1931 colour-matching function, y_bar
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: Rapport BIPM-2019/05
        public static double CieY2(int wavelength) => CieV(wavelength);

        // CIE 1931 colour-matching function, z_bar
        // wavelength: Wavelength in air, in nm
        // returns: Value for given wavelength
        // Reference: Rapport BIPM-2019/05
        public static double CieZ2(int wavelength) => ConvertArrayToFunction(wavelength, _cieZ2, 360);

        public static double CieX10(int wavelength) => ConvertArrayToFunction(wavelength, _cieX10, 360);
        public static double CieY10(int wavelength) => ConvertArrayToFunction(wavelength, _cieY10, 360);
        public static double CieZ10(int wavelength) => ConvertArrayToFunction(wavelength, _cieZ10, 360);
        public static double CieV10(int wavelength) => CieY10(wavelength);

        // Spectral mismatch correction factor relativ to CIE Illuminant A.
        // specResponse: Relative spectral responsivity of photometer.
        // specPower: Spectral power distribution of test source.
        public static double CcfStar(Func<int, double> specResponse, Func<int, double> specPower)
        {
            double a = Integrate(CieIlluminantA, specResponse);
            double b = Integrate(specPower, CieV);
            double c = Integrate(CieIlluminantA, CieV); // this is a constant!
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

        public static double Integrate(Func<int, double> spec)
        {
            double integral = 0.0;
            for (int i = lowerIntegrationLimit; i <= upperIntegrationLimit; i++)
            {
                integral += spec(i);
            }
            return integral;
        }

        private const int lowerIntegrationLimit = 360;
        private const int upperIntegrationLimit = 830;
    }
}
