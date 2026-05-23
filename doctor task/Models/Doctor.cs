namespace doctor_task.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;

        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
        public List<Schedule> Schedules { get; set; } = new List<Schedule>(); 
    }
}
