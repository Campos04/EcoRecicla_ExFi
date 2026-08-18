using System;

namespace EcoRecicla.Models
{
    public class RecyclingRecord : EntityBase
    {
        public int UserId { get; set; }
        public int MaterialId { get; set; }
        public decimal WeightKg { get; set; }
        public int PointsEarned { get; set; }
        public DateTime RecordDate { get; set; }

        public override string GetDisplayName()
        {
            return "Registro #" + Id;
        }
    }
}
