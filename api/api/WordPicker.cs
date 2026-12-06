namespace api
{
    // this class reads one of the word files and gives back a random word
    public class WordPicker
    {
        public string getword(int length)
        {
            string[] words = new string[0];

            // pick the file that matches the lenght
            switch (length)
            {
                case 3:
                    words = File.ReadAllLines("3letter.txt");
                    break;
                case 4:
                    words = File.ReadAllLines("4letter.txt");
                    break;
                case 5:
                    words = File.ReadAllLines("5letter.txt");
                     break;
                case 6:
                    words = File.ReadAllLines("6letter.txt");
                    break;
                case 7:
                    words = File.ReadAllLines("7letter.txt");
                    break;
                case 8:
                    words = File.ReadAllLines("8letter.txt");
                    break;
                case 9: 
                    words = File.ReadAllLines("9letter.txt");
                    break;
                case 10:
                    words = File.ReadAllLines("10letter.txt");
                    break;
            }

            // get a random number and use it to get rhe word
            Random rnd = new Random();
            int num = rnd.Next(0,words.Length);
            string TheWord = words[num];

            return TheWord;
        }
    }
}
