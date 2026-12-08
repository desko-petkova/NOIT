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

        public void Add(Room r)
        {
            List<Room> rooms = GetAll();

            if (rooms.Count == 0) r.Id = 1;
            else r.Id = rooms.Max(x => x.Id) + 1;

            rooms.Add(r);
            Save(rooms);
        }


    }
}
