namespace MyPortfolio.DAL.Entities
{
    public class ToDoList
    {
        public int ToDoListId { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public DateTime date { get; set; }
        public bool Status { get; set; }
    }
}
