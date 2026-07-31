namespace CACQSR.DOMAIN.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;

        public ICollection<Todo>? Todos { get; set; } = new HashSet<Todo>();
    }
}