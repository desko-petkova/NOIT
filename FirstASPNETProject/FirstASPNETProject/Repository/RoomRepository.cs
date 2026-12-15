namespace FirstASPNETProject.Repository
{
    using System.Text.Json;
    using System.IO;
    using ASP_MVC.Models;

    public class RoomRepository
    {
        private readonly string filePath = "Data/rooms.json";

        public List<Room> GetAll()
        {
            if (!File.Exists(filePath))
            {
                return new List<Room>();
            }

            string json = File.ReadAllText(filePath);

            List<Room>  rooms = JsonSerializer.Deserialize<List<Room>>(json);
            return rooms;
           
        }

        public void Save(List<Room> rooms)
        {
            string json = JsonSerializer.Serialize(rooms);
            File.WriteAllText(filePath, json);
        }

        public void Add(Room room)
        {
            List<Room> rooms = GetAll();

            room.Id = rooms.Count == 0 ? 1 : rooms.Max(r => r.Id) + 1;
            rooms.Add(room);
            Save(rooms);
        }


        public Room? GetById(int id)
        {
            List<Room> rooms = GetAll();

            return rooms.FirstOrDefault(r => r.Id == id);
        }

        public void Update(Room room)
        {
            List<Room> rooms = GetAll();

            Room? existingRoom = rooms.FirstOrDefault(r => r.Id == room.Id);

            if (existingRoom == null)
            {
                throw new InvalidOperationException("Кабинетът не е намерен.");
            }

            existingRoom.Number = room.Number;
            existingRoom.Floor = room.Floor;
            existingRoom.Capacity = room.Capacity;
            existingRoom.HasComputers = room.HasComputers;
            //existingRoom.HasInteractiveBoard = room.HasInteractiveBoard;
            //existingRoom.HasTV = room.HasTV;

            Save(rooms);
        }

        public void Delete(int id)
        {
            List<Room> rooms = GetAll();

            Room? room = rooms.FirstOrDefault(r => r.Id == id);

            if (room == null)
            {
                throw new InvalidOperationException("Кабинетът не е намерен.");
            }

            rooms.Remove(room);

            Save(rooms);
        }


    }
}
