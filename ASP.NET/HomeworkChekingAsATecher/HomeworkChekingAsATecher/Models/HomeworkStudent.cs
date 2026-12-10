namespace HomeworkChekingAsATecher.Models
{
    public class HomeworkStudent
    {
        public int HomeworkId { get; set; }
        public int StudentId { get; set; }

        // Navigation properties
        public virtual Homework? Homework { get; set; }
        public virtual Student? Student { get; set; }
    }
}
