using CsvBulkInsertApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CsvBulkInsertApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly Utils _utils;
        private readonly string csvPath = "D:/2026_IT/Learning/data.csv";
        public PersonController(Utils utils) => _utils = utils;

        [HttpGet]
        public IActionResult AddBlukData() {
            try
            {
                _utils.ReadCsvAndBulkInsert(csvPath);
                return Ok();
            }
            catch(Exception e)
            {
                return BadRequest(e);
            }       
        }
       
    }
}
