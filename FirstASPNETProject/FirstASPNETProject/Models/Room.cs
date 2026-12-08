namespace ASP_MVC.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Въведете име на кабинета.")]
        public string Number { get; set; } = "";

        [Range(0, 5, ErrorMessage = "Невалиден етаж.")]
        public double Floor { get; set; }

        [Range(13, 100, ErrorMessage = "Невалиден капацитет.")]
        public int Capacity { get; set; }

        public bool HasComputers { get; set; }

        public Room() { }

        [JsonConstructor]
        public Room(
            int id,
            string number,
            double floor,
            int capacity,
            bool hasComputers)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(id),
                    "Id трябва да е положително число.");
            }

            Id = id;
            Number = number;
            Floor = floor;
            Capacity = capacity;

            HasComputers = hasComputers;
        }

            //private int capacity;

            //[JsonInclude]
            //public int Id { get; private set; }
            //public string Number { get; set; }
            //public int Capacity
            //{
            //    get { return capacity; }
            //    set
            //    {
            //        if (value <= 13 || value >= 100)
            //            throw new ArgumentException("Капацитетът трябва да е между 13 и 100");

            //        capacity = value;
            //    }
            //}
            //public double Floor { get; set; }
            //public bool HasComputers { get; set; }

            //public Room() { }

            //public Room(int id, string number, int capacity, double floor, bool hasComputers)
            //{
            //    if (id <= 0)
            //        throw new ArgumentException("ID трябва да е положително цяло число");

            //    Id = id;
            //    Number = number;
            //    Capacity = capacity;
            //    Floor = floor;
            //    HasComputers = hasComputers;
            //}
        }
}
