using System;

namespace EcoRecicla.Models
{
    public class User : EntityBase
    {
        private string name;
        private string email;

        public string Name
        {
            get { return name; }
            set { name = string.IsNullOrWhiteSpace(value) ? "Sin nombre" : value.Trim(); }
        }

        public string Email
        {
            get { return email; }
            set { email = value == null ? string.Empty : value.Trim(); }
        }

        public string Community { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public override string GetDisplayName()
        {
            return Name;
        }
    }
}
