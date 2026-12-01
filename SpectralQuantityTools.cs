using System;
using System.IO;

namespace At.Matus.BevMetrology
{
    public static class SpectralQuantityTools
    {

        // Multiplies two SpectralQuantity instances point by point, wavelength by wavelength.
        // The resulting spectrum covers only the overlapping wavelength range (integer nanometers)
        // common to both input spectra. Values are obtained via GetValueFor and multiplied pairwise.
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

        // Loads a SpectralQuantity from a CSV file.
        // Each line may contain 2 tokens (wavelength, value) or 3 tokens (wavelength, value, uncertainty).
        // Supported delimiters are comma, semicolon, space and tab.
        // Lines with unparsable or incomplete data are silently skipped.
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
