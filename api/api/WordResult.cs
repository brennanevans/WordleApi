namespace api
{
    // this is what gets sent back from the api
    // word is the random word and message is for when the numbwr is wrong
    public class WordResult
    {
        public string word { get; set; } = "";
        public string message { get; set; } = "";
    }
}
