# Word Length API

This gives you back a random word that is the length you ask for and is uesd for Python Wordle.

To run it, open the project in Visual Studio and press F5, or open a command prompt in the project folder and type dotnet run. It needs to be run from the project folder because that is where the word files are kept.

There is only one item to call and it is called wordlength. It has one input which is also called wordlength. You call it like this in the browser:

http://localhost:5129/wordlength?wordlength=5


The number has to be between 3 and 10. If it is, you get a word back like this:

{"word":"stone","message":""}

If the number is less than 3 or more than 10, or it is not a number at all, you get this back instead:

{"word":"","message":"Numbers between 3 and 10 only"}

If you give a word or a bigger value you will get an error code, so you need to look at the message to see if it worked.

The words are kept in text files in the project folder and can be added to. Each file has one word on each line.




