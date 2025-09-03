using Microsoft.AspNetCore.Mvc;

namespace per.api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static List<string> Summaries = new()
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }


        [HttpPost]
        public IActionResult Add(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Ќазвание не может быть пустым или состо€ть только из пробелов");
            }
            Summaries.Add(name);
            return Ok();
        }

        [HttpPut]
        public IActionResult Update(int index, string name)
        {
            if (index < 0 || index >= Summaries.Count)
            {
                return BadRequest("такой индекс неверный!!!!");
            }
            Summaries[index] = name;
            return Ok();
        }
        [HttpDelete]
        public IActionResult Delete(int index)
        {
            if (index < 0 || index >= Summaries.Count)
                return BadRequest("такой индекс неверный!!!!");
            Summaries.RemoveAt(index);
            return Ok();
        }

        [HttpGet("{index:int}")]
        public IActionResult GetByIndex(int index)
        {
            if (index < 0 || index >= Summaries.Count)
                return NotFound("Ёлемент с индексом  не найден");

            return Ok(Summaries[index]);
        }


        [HttpGet("find-by-name")]
        public IActionResult GetCountByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("»м€ не может быть пустым");

            return Ok();
        }

        [HttpGet]
        public IActionResult GetAll(int? Strategy)
        {
            
            if (Strategy == null)
                return Ok(Summaries);
            
            if (Strategy != 1 && Strategy != -1)
            
                return BadRequest("Ќекорректное значение параметра");

            var result = Summaries.ToList();

            if (Strategy == 1)
            {
                result.Sort();
            }

            else if (Strategy == -1)
            {
                result.Sort();
                result.Reverse();
            }

            return Ok(result);
        }


    }

  }



