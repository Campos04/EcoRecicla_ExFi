namespace EcoRecicla.Models
{
    public class Reward : EntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int RequiredPoints { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; }

        public override string GetDisplayName()
        {
            return Name;
        }
    }
}
