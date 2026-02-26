namespace eventicetask.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }= null!;
        public string Description { get; set; } = null!;
        public int? capacity {  get; set; }
        //public DateTime Date { get; set; }
    }
}
