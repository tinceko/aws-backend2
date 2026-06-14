using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarsController : ControllerBase
    {
        [HttpGet("Get")]
        public List<Car> Get()
        {
           Car c1 = new Car
            {
                Id = 1,
                Name = "Mustang GT",
                HorsePower = 450m,
                Price = 55999.99m,
                Brand = "Ford"
            };
            Car c2 = new Car
            {
                Id = 2,
                Name = "Civic Type R",
                HorsePower = 315m,
                Price = 43990.00m,
                Brand = "Honda"
            };
            Car c3 = new Car
            {
                Id = 3,
                Name = "Model S Plaid",
                HorsePower = 1020m,
                Price = 89990.50m,
                Brand = "Tesla"
            };
            Car c4 = new Car
            {
                Id = 4,
                Name = "M3 Competition",
                HorsePower = 503m,
                Price = 76995.00m,
                Brand = "BMW"
            };
            Car c5 = new Car
            {
                Id = 5,
                Name = "Huracán EVO",
                HorsePower = 631m,
                Price = 261274.75m,
                Brand = "Lamborghini"
            };

            return new List<Car>() { c1, c2, c3, c4, c5 };
        }
    }
}
