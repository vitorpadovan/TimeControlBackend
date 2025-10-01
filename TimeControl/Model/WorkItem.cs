namespace TimeControl.Model
{
    public class WorkItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string State { get; set; }
        public string AssignedTo { get; set; }
        public string WorkItemType { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ChangedDate { get; set; }
    }
}
