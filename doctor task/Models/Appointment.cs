namespace doctor_task.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; }
        public string Name { get; internal set; }
        public string Specialization { get; internal set; }
    }
}
