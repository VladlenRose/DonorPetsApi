namespace DonorPetsApi.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string AnimalType { get; set; } = null!;
        public string Breed { get; set; } = null!;
        public string Nickname { get; set; } = null!;
        public int Age { get; set; }
        public float Weight { get; set; }
        public string BloodType { get; set; } = null!;
        public string Comment { get; set; } = null!;
    }
}
