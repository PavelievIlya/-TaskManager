namespace TaskManager.Models
{
    /// <summary>
    /// Категория (проект/группа), к которой относится задача.
    /// </summary>
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public Category Clone()
        {
            return new Category
            {
                Id = Id,
                Name = Name,
                Description = Description
            };
        }

        public override string ToString() => Name;
    }
}
