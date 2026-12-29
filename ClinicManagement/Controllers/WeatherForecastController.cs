using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    /*
     1- Tell .NET ---> Controller is used for Web APIs
     2- automatically validates incoming dtos using validation attributes
     3- return 400 bad request [model is invalid]
     4- require attribute routing [Route] , [HttpGet] , ...
     5- allow clients to send files using maltipart/form-data 
     */
    [ApiController]

    /*
     1- Define the URL for all APIs inside this controller
     2- Base URL /api/WeatherForecast
     3- usually add api/ before controllerName
     
     */
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

#region Return Type Of API
/*
 * IActionResult
   --> represent an http response
   --> allow the action to return different result types
   --> return View() , OK() , NotFound()
   --> commenly used in MVC
   --> can also be used in Web API 
   
   
  * ActionResult<T>
    --> allows the endpoint to return an object of type T directly
    --> or an http response OK() ,BadRequest()
    -->Helps swagger to understand the expected response
    --> commenly used in Web APIs
    --> Task<ActionResult<ClinicDto>>
    -->
 
 
 */
#endregion
