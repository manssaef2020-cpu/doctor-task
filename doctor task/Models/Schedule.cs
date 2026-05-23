namespace doctor_task.Models
{
    public class Schedule
    {
        public int Id { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
      
        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; }
    }
}
