namespace Appointment.Core.Common
{
    public interface IEntity
    {
        int No { get; set; }
    }

    public abstract class Entity : IEntity
    {
        public int No { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>Silindiğinde kaydı fiziksel olarak silmek yerine işaretlenen varlıklar.</summary>
    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }
    }
}
