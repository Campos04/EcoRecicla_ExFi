namespace EcoRecicla.Models
{
    // Clase base para compartir el identificador y aplicar abstraccion.
    public abstract class EntityBase
    {
        public int Id { get; set; }
        public abstract string GetDisplayName();
    }
}
