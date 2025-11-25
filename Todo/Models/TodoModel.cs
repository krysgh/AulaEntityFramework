namespace Todo.API.Models
{
    public class TodoModel
    {

        public Guid Id { get; set; }

        public string Title { get; set; }

        public bool IsCompleted { get; set; }

        public TodoModel(string title)
        {
            this.Id = Guid.NewGuid();
            this.Title = title;
            this.IsCompleted = false;
        }
    }
}
