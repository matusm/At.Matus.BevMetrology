using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace At.Matus.BevMetrology
{
    public static class SpectralQuantityTools
    {
        public static SpectralQuantity LoadFromCsv(string filename)
        {
            SpectralQuantity spectrum = new SpectralQuantity(Path.GetFileNameWithoutExtension(filename));
            var reader = new StreamReader(File.OpenRead(filename));
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                char[] delimiter = { ',', ';', ' ', '\t' };
                var tokens = line.Split(delimiter, StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length == 2)
                {
                    double x = MyParse(tokens[0]);
                    double y = MyParse(tokens[1]);
                    if (!double.IsNaN(x) && !double.IsNaN(y))
                    {
                        spectrum.AddValue(new SpectralQuantityValue(x, y));
                    }
                }
                if (tokens.Length >= 3)
                {
                    double x = MyParse(tokens[0]);
                    double y = MyParse(tokens[1]);
                    double u = MyParse(tokens[2]);
                    if (!double.IsNaN(x) && !double.IsNaN(y) && !double.IsNaN(u))
                    {
                        spectrum.AddValue(new SpectralQuantityValue(x, y, u));
                    }
                }
            }
            reader.Close();
            return spectrum;
        }

        private static double MyParse(string token)
        {
            if (double.TryParse(token, out double value))
                return value;
            else
                return double.NaN;
        }
    }
}
