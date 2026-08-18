using System;

namespace EcoRecicla.Models
{
    public class Redemption : EntityBase
    {
        public int UserId { get; set; }
        public int RewardId { get; set; }
        public int PointsUsed { get; set; }
        public DateTime RedemptionDate { get; set; }

        public override string GetDisplayName()
        {
            return "Canje #" + Id;
        }
    }
}
