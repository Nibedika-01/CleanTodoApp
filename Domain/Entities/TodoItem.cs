using System;

namespace Domain.Entities
{
    public class TodoItem
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Title { get; private set; } = string.Empty;
        public bool IsCompleted { get; private set; } = false;

        private TodoItem() { }

        public TodoItem(string title)
        {
            Title = title ?? throw new ArgumentNullException(nameof(title));
        }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
        }
    }
}