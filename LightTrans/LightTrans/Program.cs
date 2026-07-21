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


            double uFixed = 0.07;
            double uRel = 0.065;
            int nTries = 500;
            StatisticPod sp = new StatisticPod();
            SpectralQuantity specMC;


            using (StreamWriter writer = new StreamWriter(OutFilePath))
            {
                writer.WriteLine("Temperature [K], CCT [K], u(CCT) [K]");
                for (double t = 1500; t <= 4000; t += 10)
                {
                    SpectralQuantity spectralPlanck = SpectralQuantity.FromPlanck(t, 555);
                    SpectralQuantity spectralIrradiance = SpectralQuantity.Multiply(spectralPlanck, sensitivity);
                    sp.Restart();

                    for (int i = 0; i <= nTries; i++)
                    {
                        specMC = spectralIrradiance.Randomize(0, uRel);

                        if (i % 10 == 0)
                            Console.Write("|");
                        else
                            Console.Write("-");
                        double cct = specMC.CCT;
                        sp.Update(cct);
                    }

                    string csvLine = $"{t,4:F0}, {sp.AverageValue:F1}, {sp.StandardDeviation,4:F1}";
                    Console.WriteLine(  );
                    Console.WriteLine(csvLine);
                    writer.WriteLine(csvLine);
                    writer.Flush();
                }
            }

            return 0;
        }
    }
}
