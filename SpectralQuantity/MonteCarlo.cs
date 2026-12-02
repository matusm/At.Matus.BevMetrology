namespace At.Matus.BevMetrology
{
    public static class MonteCarlo
    {
        public static SpectralQuantity Randomize(this SpectralQuantity spectralQuantity, bool correlated = false)
        {
            var randomizedSpectralQuantity = new SpectralQuantity($"{spectralQuantity.Name} - randomized");
            double draw = RandomUtil.GetGaussianNoise(1.0);
            foreach (var sv in spectralQuantity.spectralValues)
            {
                if (!correlated)
                {
                    draw = RandomUtil.GetGaussianNoise(1.0);
                }
                double newValue = sv.Value + draw * sv.Uncertainty;
                if (newValue < 0) newValue = 0.0;
                randomizedSpectralQuantity.AddValue(sv.Lambda, newValue);
            }
            return randomizedSpectralQuantity;
        }

    }
}
