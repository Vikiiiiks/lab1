using System;
using Turtles;

class Program
{
    static void Main()
    {
        Rat splinter = new Rat("Сплинтер");
        Turtle leonardo = new Turtle("Леонардо", "лидер");
        Turtle raphael = new Turtle("Рафаэль", "бунтарь");
        Turtle donatello = new Turtle("Донателло", "интеллектуал");
        Turtle michelangelo = new Turtle("Микеланджело", "шутник");

        splinter.ShowInfo();
        leonardo.ShowInfo();

        Console.WriteLine("Пример 1: Сплинтер учит Донателло владеть катаной");
        splinter.Teach(donatello, "катана");

        Console.WriteLine("\nПример 2: Рафаэль сердится, Леонардо успокаивает его");
        raphael.ChangeMood("злость");
        leonardo.ApplyTeamInteraction(raphael, "спокойствие");

        Console.WriteLine("\nПример 3. Донателло усиливает Микеланджело");
        donatello.ApplyTeamInteraction(michelangelo, "усилить");

        Console.WriteLine("\nПример 4: Микеланджело шутит, Рафаэль злится еще больше");
        michelangelo.ApplyTeamInteraction(raphael, "шутка");

        Console.WriteLine("\nПример 5: Рафаэль начинает драку");
        raphael.ApplyTeamInteraction(leonardo, "бой");

        Console.WriteLine("\nПример 6: Сплинтер устал — совет не возымел действия");
        splinter.ChangeMood("усталость");
        splinter.GiveAdvice(raphael);

        Console.WriteLine("\nКонец");
        raphael.ShowInfo();
        michelangelo.ShowInfo();
    }
}
