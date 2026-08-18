namespace EcoRecicla.Models
{
    public class RecyclableMaterial : EntityBase
    {
        private decimal pointsPerKg;

        public string Name { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }

        public decimal PointsPerKg
        {
            get { return pointsPerKg; }
            set { pointsPerKg = value < 0 ? 0 : value; }
        }

        public override string GetDisplayName()
        {
            return Name + " - " + Category;
        }
    }
}
