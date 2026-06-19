using System.ComponentModel;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Controllers
{
    /// <summary>
    /// Контроллер категорий. Обеспечивает CRUD-операции над категориями задач
    /// и уведомляет интерфейс об изменениях (паттерн «Наблюдатель»).
    /// </summary>
    public class CategoryController
    {
        private readonly DataService _dataService;
        private readonly List<Category> _categories;
        private int _nextId;

        public BindingList<Category> View { get; } = new();
        public event EventHandler? Changed;

        public CategoryController(DataService dataService)
        {
            _dataService = dataService;
            _categories = _dataService.LoadCategories();
            _nextId = _categories.Count > 0 ? _categories.Max(c => c.Id) + 1 : 1;
            RefreshView();
        }

        public IReadOnlyList<Category> All => _categories.AsReadOnly();

        public Category Add(Category category)
        {
            category.Id = _nextId++;
            _categories.Add(category);
            Persist();
            return category;
        }

        public void Update(Category category)
        {
            int index = _categories.FindIndex(c => c.Id == category.Id);
            if (index < 0) return;
            _categories[index] = category;
            Persist();
        }

        public void Delete(int id)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            if (category == null) return;
            _categories.Remove(category);
            Persist();
        }

        public Category? GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

        public string GetName(int id) => GetById(id)?.Name ?? "(без категории)";

        private void RefreshView()
        {
            View.RaiseListChangedEvents = false;
            View.Clear();
            foreach (var c in _categories) View.Add(c);
            View.RaiseListChangedEvents = true;
            View.ResetBindings();
        }

        private void Persist()
        {
            _dataService.SaveCategories(_categories);
            RefreshView();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
