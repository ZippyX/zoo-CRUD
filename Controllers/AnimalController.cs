using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ZooCRUD.Controllers

{
    [ApiController]
    [Route("API")]
    public class AnimalController : ControllerBase
    {
        private static Dictionary<int, Animal> _allAnimals = new Dictionary<int, Animal>()
        {

            { 1,new Animal{ Name = "Лев", Energy = 50, Description = "Лев не лох"} },
            { 2,new Animal{ Name = "Собака", Energy = 50,Description = "Я ебался лишь однажды"}
            }
        };

        [HttpGet("animals")]
        public List<Animal> GetAllAnimals()
        {
            List<Animal> animals = new List<Animal>();
            foreach(var id in _allAnimals)
            {
                animals.Add(id.Value);
            }
            return animals;
        }
        [HttpGet("animalsId")]
        public IActionResult GetAnimal(int id)
        {
            if (_allAnimals.TryGetValue(id, out Animal? animal))
            {
                return Ok(_allAnimals[id]);
            }
            else
            {
                return NotFound();
            }
           
        }

        [HttpPost("create")]
        public IActionResult CreateAnimal(Animal animal)
        {
            if (ModelState.IsValid)
            {
                _allAnimals.Add(_allAnimals.Count + 1, animal);
                _allAnimals[_allAnimals.Count + 1].Energy = 100;
                return Ok();
            }
            else
                return BadRequest();

        }
        [HttpPut("feed")]
        public IActionResult FeedAnimal(int id, int FoodCount)
        {
            if (1<=FoodCount && FoodCount <= 100)
            {
                return BadRequest();
            }
            if (_allAnimals.TryGetValue(id, out Animal? value))
            {

                value.Energy += FoodCount;
                if (value.Energy > 100) value.Energy = 100;
                return Ok();

            }
            else
            {
                return NotFound();
            }

        }
        [HttpDelete("delete")]
        public IActionResult DeleteAnimal(int id)
        {
            return _allAnimals.Remove(id) ? NoContent() : NotFound();
        }

    }

        
}

/*
 * Put метод обновляет существующий ресурс.
 * Он заменяет все текущие представление объекта данными запрооса
 * А также создать новый ресурс
 */