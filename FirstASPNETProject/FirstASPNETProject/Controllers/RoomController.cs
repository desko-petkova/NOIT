using ASP_MVC.Models;
using FirstASPNETProject.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ASP_MVC.Controllers
{
    public class RoomController : Controller
    {
        RoomRepository repository = new RoomRepository();

        //List<Room> rooms = new()
        //    {
        //       new Room(1,"A1", 28, 3, false),
        //       new Room(2, "K3", 16, 1, true),
        //       new Room(3, "Physics",28,2,false)
        //    };
        public IActionResult Index()
        {
            List<Room> rooms = repository.GetAll();
            return View(rooms);
        }

        public IActionResult ComputerRooms()
        {
            List<Room> rooms = repository.GetAll();
            List<Room> compRooms = new();
            foreach (Room room in rooms)
            {
                if(room.HasComputers)
                    compRooms.Add(room);
            }

            List<Room> comp = rooms.Where(r => r.HasComputers).ToList();

            return View("Index",comp);
        }

        [HttpGet]
        public IActionResult CreateRoom()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateRoom(Room room)
        {
            if (!ModelState.IsValid)
            {
                return View(room);
            }

            repository.Add(room);

            return RedirectToAction("Index");
        }


    }
}
