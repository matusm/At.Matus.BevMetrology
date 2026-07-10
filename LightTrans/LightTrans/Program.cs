using System;
using System.Globalization;
using System.IO;
using At.Matus.BevMetrology;
using At.Matus.StatisticPod;

namespace LightTrans
{
    class Program
    {
        static int Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            #region filename logic
            string filename = string.Empty;
            if (args.Length==0)
            {
                filename = @"C:\temp\CSS_sens.csv";
            }
            if (args.Length == 1)
                filename = args[0];
            #endregion
            
            string OutFilePath = @"C:\temp\result.csv";

            SpectralQuantity sensitivity = SpectralQuantity.LoadFromCsv(filename);

            using (StreamWriter writer = new StreamWriter(OutFilePath))
            {
                writer.WriteLine("Temperature [K], CCT [K], TD (400nm-750nm) [K], x, y");
                for (double t = 1500; t <= 4000; t += 10)
                {
                    SpectralQuantity spectralPlanck = SpectralQuantity.FromPlanck(t, 555);
                    SpectralQuantity spectralIrradiance = SpectralQuantity.Multiply(spectralPlanck, sensitivity);
                    
                    var color = spectralIrradiance.Color;
                    string csvLine = $"{t,4:F0}, {spectralIrradiance.CCT:F1}, {spectralIrradiance.TD:F1}, {color.x:F4}, {color.y:F4}";
                    Console.WriteLine(csvLine);
                    writer.WriteLine(csvLine);
                    writer.Flush();
                }
            }

            #region Pretty useless Monte Carlo simulation
            //double uFixed = 0.15;
            //int nTries = 100;
            //StatisticPod sp = new StatisticPod();
            //SpectralQuantity specMC;
            //Console.WriteLine("Pretty useless Monte Carlo simulation");
            //for (int i = 0; i <= nTries; i++)
            //{
            //    specMC = spectralTransmission.Randomize(uFixed, 0.0);
            //    if (i % 10 == 0)
            //        Console.Write("|");
            //    else
            //        Console.Write("-");
            //    double zMC = BevCie.Integrate(specMC.GetValueFor, BevCie.CieIlluminantA, BevCie.CieV);
            //    sp.Update(zMC / n);
            //}
            //Console.WriteLine();
            //Console.WriteLine($"MC (u_fixed = {uFixed:F2} %) : {sp.AverageValue:F4} ({2*sp.StandardDeviation:F4}) %");
            //Console.WriteLine();
            #endregion

            return 0;
        }
    }
}
