using doctor_task.date;
using doctor_task.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace doctor_task.Controllers
{
    public class DOCTORController : Controller
    {

        private readonly ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index()
        {
            var Doctoras = _dbContext.Doctoras.Include(e=>e.Schedules) ;

            return View(Doctoras.ToList());
        }


        public IActionResult Appointments ( int id)
        {

            var Doctoras = _dbContext.Doctoras.Find(id) ;
            


            return View(Doctoras);
        }

        [HttpPost]
        public IActionResult Appointments(int id, string Name, string Specialization, DateTime Date)
        {
            Appointment appointment = new Appointment
            {
                Id = id,
                Name = Name,
                Specialization = Specialization,
                Date = Date,

            };



            //var Doctoras = _dbContext.Doctoras.Find(id);



            return View();
        }
    }

}
