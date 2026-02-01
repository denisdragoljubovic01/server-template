namespace Server.Models.Entity
{
    public interface IEntity
    {
        long Id { get; }
        bool IsDeleted { get; set; }
    }
}