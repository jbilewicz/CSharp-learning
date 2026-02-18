using System;
using System.Threading.Tasks;

var rnd = new Random();

int RandomNumber() => rnd.Next(1, 101); 

int score = 0; 

async Task PlayAsync()
{
    Console.Clear();
    Console.WriteLine("Let's have some fun!");
    bool play = true;
    int secret = RandomNumber();

    while (play)
    {
        Console.Write("Guess: ");
        var line = Console.ReadLine();
        if (!int.TryParse(line, out int guess))
        {

            await Task.Delay(2000);
            Console.WriteLine("Please enter a valid number.");
            Console.Clear();
            continue;
        }

        if (guess == secret)
        {
            Console.WriteLine("Congratulations, you won!");
            score += 1; 
            await Task.Delay(2000);
            return; 
        }

        if(guess<secret){
            Console.WriteLine("More!");
        }else if(secret<guess){
            Console.WriteLine("Less!");
        }
        Console.WriteLine("Do you want to continue guessing?\n1. Yes\n2. No");
        var choice = Console.ReadLine()?.Trim();
        if (choice == "1"){
            play = true;
            Console.Clear();
        }
        else
            play = false;
    }
}

void Menu()
{
    Console.WriteLine("1. Start game");
    Console.WriteLine("2. View score");
    Console.WriteLine("3. Exit");
}

bool isRunning = true;

while (isRunning)
{
    Menu();
    Console.Write("option: ");
    var input = Console.ReadLine()?.Trim();
    switch (input)
    {
        case "1":
            await PlayAsync();
            break;
        case "2":
            Console.WriteLine($"Your current score is: {score}");
            break;
        case "3":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Unknown option, try again.");
            break;
    }
}
