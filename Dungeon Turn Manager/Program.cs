using Dungeon_Turn_Manager;
using System.Collections;
using System.Security.Cryptography;
public class Program
{
    public static void Main(string[] args)
    {
        Heroes hero1 = new Heroes("patroclo", "WARRIOR", 100);
        Heroes hero2 = new Heroes("Joham ", "Peruano", 80);
        Heroes hero3 = new Heroes("Luis", "Rappi", 120);
        
        Queue<Heroes> turnQueue = new Queue<Heroes>();
        Stack<Heroes> turnStack = new Stack<Heroes>();
        turnQueue.Enqueue(hero1);
        turnQueue.Enqueue(hero2);
        turnQueue.Enqueue(hero3);
        int turnCount = 7;
        Random rand = new Random();
        for (int i = 0; i < turnCount; i++)
        {
            
            Heroes currentHero = turnQueue.Dequeue();
            string  action =($"Turn {i + 1}: {currentHero.Names} who is {currentHero.Classofheroes}  ");
            int damage= rand.Next(10, 50);
           

            


            Console.WriteLine(action);
            turnStack.Push(currentHero);
            Console.WriteLine($"damage={damage + currentHero.Damage}");
            turnQueue.Enqueue(currentHero);
   
            string input = Console.ReadLine();
            Console.WriteLine($"damage={damage + currentHero.Damage}");

            if (input == "undo")
                if (turnStack.Count > 0)
            {
                string undoneAction= turnStack.Pop().Names;
                Console.WriteLine($"poping {undoneAction}");
                
            }
            else
            {
                Console.WriteLine("No actions to undo.");
                }

        }
        //turnStack.Push(hero1);
        //turnStack.Push(hero2);
        //turnStack.Push(hero3);
        Console.WriteLine("Final turn order:");
       
    }
}