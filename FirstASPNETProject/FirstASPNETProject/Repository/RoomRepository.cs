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



    }
}
