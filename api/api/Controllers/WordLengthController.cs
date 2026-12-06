using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("wordlength")]
    public class WordLengthController : ControllerBase
    {
        // example:  /wordlength?wordlength=5
        [HttpGet]
        public IActionResult Get(string? wordlength)
        {
            WordResult result = new WordResult();
            int number = 0;

            // check it is a number first
            bool isnumber = int.TryParse(wordlength, out number);

            if (isnumber == false)
            {
                result.message = "Numbers between 3 and 10 only";
                return Ok(result);
            }

            if (number < 3 || number > 10) {
                result.message = "Numbers between 3 and 10 only";
                return Ok(result);
            }

            // number is ok so go and get a word
            WordPicker picker = new WordPicker();
            string Word = picker.getword(number);
            result.word = Word;

            return Ok(result);
        }
    }
}
