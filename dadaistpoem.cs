using System;
using System.Linq;

class SpoonfulOfAntiLogic
{
    static void Main()
    {
        // NOTHING IS EVERYTHING IS NOTHING
        var umbrella = new[] { "bicycle", "typewriter", "robot" };
        var clockMelts = 47.ToString().Reverse();
        
        Console.WriteLine("MANIFESTO № " + new Random().Next(1, 1));
        Console.WriteLine("================================");
        
        // The students wear syntax like sun glasses
        foreach (var absurdity in umbrella)
        {
            if (absurdity.Contains("y"))
            {
                Console.WriteLine($"YES! {absurdity.ToUpper()} REFUSES TO COMPILE!");
            }
            else
            {
                Console.WriteLine("No. (but yes)");
            }
        }
        
        // A robot dreams of being a verb
        int TheSoundOfOneHandTyping = 0;
        while (TheSoundOfOneHandTyping < 3)
        {
            Console.Write("ANTI-");
            TheSoundOfOneHandTyping++;
        }
        Console.WriteLine("MEANING!!!");
        
        // Destroy all semicolons in your mind
        string revolution = "Down with logic";
        string counterRevolution = revolution.Replace("logic", "CABBAGE");
        Console.WriteLine(counterRevolution + " " + clockMelts.ToArray()[0]);
        
        // The poem eats itself
        var recursiveNonsense = "Klara creates a poems with scissors for Sally"
            .Split(' ')
            .OrderBy(x => Guid.NewGuid())
            .Take(5);
            
        Console.WriteLine("\n" + string.Join(" ", recursiveNonsense));
        
        // FINAL STATEMENT: There is no statement
        Console.WriteLine("\nThe compiler is a narrow-minded construct.");
        Console.WriteLine($"2 + 2 = {(2 + 2).ToString().Replace("4", "FISH")}");
    }
}
