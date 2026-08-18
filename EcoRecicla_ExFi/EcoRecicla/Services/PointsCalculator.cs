namespace EcoRecicla.Services
{
    public interface IPointsCalculator
    {
        int Calculate(decimal weightKg, decimal pointsPerKg);
    }

    public class StandardPointsCalculator : IPointsCalculator
    {
        public int Calculate(decimal weightKg, decimal pointsPerKg)
        {
            decimal result = weightKg * pointsPerKg;
            return (int)System.Math.Round(result, System.MidpointRounding.AwayFromZero);
        }
    }
}
