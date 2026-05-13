using GymMangementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymMangementPL.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }


        public async Task<ActionResult> Index()
        {
            var trainers = await _trainerService.GetAllTrainerAsync();

            return View(trainers);
        }

        public ActionResult GetTrainers()
        {
            return View();
        }

        public ActionResult CreateTrainer()
        {
            return View();
        }
    }
}
