using System;

namespace At.Matus.BevMetrology
{
    public partial class SpectralQuantity
    {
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

    }
}
