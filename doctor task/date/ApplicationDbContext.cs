using doctor_task.Models;
using Microsoft.EntityFrameworkCore;

namespace doctor_task.date
{
    public class ApplicationDbContext : DbContext
    {



        public DbSet<Doctor> Doctoras { get; set; }
        public DbSet<Schedule> Schedule { get; set; }
        public DbSet<Appointment> Appointment { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);


            optionsBuilder.UseSqlServer("Data Source=DESKTOP-EG5E5AG\\SQLEXPRESS;Initial Catalog=DOCTORTASK; ;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr. John Smith", ImageUrl = "doctor1.jpg", Specialization = "Cardiology" },
                new Doctor { Id = 2, Name = "Dr. Emily Johnson", ImageUrl = "doctor2.jpg", Specialization = "Dermatology" },
                new Doctor { Id = 3, Name = "Dr. Michael Brown", ImageUrl = "doctor3.jpg", Specialization = "Pediatrics" },
                new Doctor { Id = 4, Name = "Dr. Sarah Davis", ImageUrl = "doctor4.jpg", Specialization = "Orthopedics" },
                new Doctor { Id = 5, Name = "Dr. David Wilson", ImageUrl = "doctor5.jpg", Specialization = "Neurology" },
                new Doctor { Id = 6, Name = "Dr. Lisa Taylor", ImageUrl = "doctor6.jpg", Specialization = "Gastroenterology" }

            );
            modelBuilder.Entity<Schedule>().HasData(
                new Schedule { Id = 1, StartTime = new DateTime(2024, 6, 1, 9, 0, 0), EndTime = new DateTime(2024, 6, 1, 17, 0, 0), DoctorId = 1 },
                new Schedule { Id = 2, StartTime = new DateTime(2024, 6, 2, 9, 0, 0), EndTime = new DateTime(2024, 6, 2, 17, 0, 0), DoctorId = 2 },
                new Schedule { Id = 3, StartTime = new DateTime(2024, 6, 3, 9, 0, 0), EndTime = new DateTime(2024, 6, 3, 17, 0, 0), DoctorId = 3 },
                new Schedule { Id = 4, StartTime = new DateTime(2024, 6, 4, 9, 0, 0), EndTime = new DateTime(2024, 6, 4, 17, 0, 0), DoctorId = 4 },
                new Schedule { Id = 5, StartTime = new DateTime(2024, 6, 5, 9, 0, 0), EndTime = new DateTime(2024, 6, 5, 17, 0, 0), DoctorId = 1 },
                new Schedule { Id = 6, StartTime = new DateTime(2024, 6, 6, 9, 0, 0), EndTime = new DateTime(2024, 6, 6, 17, 0, 0), DoctorId = 2 },
                new Schedule { Id = 7, StartTime = new DateTime(2024, 6, 7, 9, 0, 0), EndTime = new DateTime(2024, 6, 7, 17, 0, 0), DoctorId = 3 },
                new Schedule { Id = 8, StartTime = new DateTime(2024, 6, 8, 9, 0, 0), EndTime = new DateTime(2024, 6, 8, 17, 0, 0), DoctorId = 4 },
                new Schedule { Id = 9, StartTime = new DateTime(2024, 6, 9, 9, 0, 0), EndTime = new DateTime(2024, 6, 9, 17, 0, 0), DoctorId = 5 },
                new Schedule { Id = 10, StartTime = new DateTime(2024, 6, 10, 9, 0, 0), EndTime = new DateTime(2024, 6, 10, 17, 0, 0), DoctorId = 6 },
                new Schedule { Id = 11, StartTime = new DateTime(2024, 6, 11, 9, 0, 0), EndTime = new DateTime(2024, 6, 11, 17, 0, 0), DoctorId = 1 },
                new Schedule { Id = 12, StartTime = new DateTime(2024, 6, 12, 9, 0, 0), EndTime = new DateTime(2024, 6, 12, 17, 0, 0), DoctorId = 2 }
                );
         





                
         

              
                
                
         

        }


    }
}
