using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int health = 100;
            Console.WriteLine("⚔️ Welcome, brave adventurer! ⚔️");
            Console.WriteLine($"Your starting health: {health}");
            Console.WriteLine("Your quest begins at the edge of a dark forest...");
            Console.WriteLine();

            // Question 1
            Console.WriteLine("You see two paths ahead:");
            Console.WriteLine("1. Take the narrow trail through the forest");
            Console.WriteLine("2. Cross the old stone bridge");
            Console.WriteLine("3. Camp for the night and rest");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("You venture into the shadows. A wild wolf attacks!");
                Console.WriteLine("You fight it off but get scratched.");
                health -= 20;
            }
            else if (choice == 2)
            {
                Console.WriteLine("The bridge creaks beneath your feet, but you make it across safely.");
                Console.WriteLine("You find some herbs along the way and feel stronger.");
                health += 15;
            }
            else if (choice == 3)
            {
                Console.WriteLine("You rest by a campfire. You feel refreshed, but lose some time on your quest.");
                health += 10;
            }

            Console.WriteLine($"Your current health: {health}");
            Console.WriteLine();

            // Question 2
            Console.WriteLine("The next morning, you arrive at a fork in the road:");
            Console.WriteLine("1. Go left toward the mountains");
            Console.WriteLine("2. Go right toward the village");
            Console.WriteLine("3. Head straight into the dark cave");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("Cold winds bite at you, but you find a healing spring hidden among the rocks.");
                health += 25;
            }
            else if (choice == 2)
            {
                Console.WriteLine("You visit the village and buy supplies, but a thief steals some of your gold.");
                health -= 5;
            }
            else if (choice == 3)
            {
                Console.WriteLine("Inside the cave, you find treasure—but also disturb a sleeping bear!");
                Console.WriteLine("You barely escape alive.");
                health -= 30;
            }

            Console.WriteLine($"Your health: {health}");
            Console.WriteLine();

            // Question 3
            Console.WriteLine("As you continue, a mysterious traveler offers you three gifts:");
            Console.WriteLine("1. A sword glowing with blue fire");
            Console.WriteLine("2. A healing potion");
            Console.WriteLine("3. A map of hidden dungeons");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("The sword hums with power. You feel unstoppable!");
                health += 20;
            }
            else if (choice == 2)
            {
                Console.WriteLine("You drink the potion and your wounds heal.");
                health += 30;
            }
            else if (choice == 3)
            {
                Console.WriteLine("You study the map and find a shortcut through the valley.");
                health += 10;
            }

            Console.WriteLine($"Your health: {health}");
            Console.WriteLine();

            // Question 4 (Final Battle)
            Console.WriteLine("At last, you reach the Dragon’s Lair!");
            Console.WriteLine("The mighty beast roars as flames fill the air!");
            Console.WriteLine("1. Attack with your weapon!");
            Console.WriteLine("2. Try to sneak around the dragon");
            Console.WriteLine("3. Offer it some of your gold and flee");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("You charge forward and strike the dragon’s weak spot!");
                Console.WriteLine("After a fierce battle, you slay the beast!");
                health += 50;
            }
            else if (choice == 2)
            {
                Console.WriteLine("You move silently... but the dragon senses you and burns your arm!");
                health -= 40;
            }
            else if (choice == 3)
            {
                Console.WriteLine("The dragon accepts your offering and lets you go.");
                Console.WriteLine("You live to fight another day.");
                health += 5;
            }

            Console.WriteLine();
            Console.WriteLine("🏆 Your adventure ends here! 🏆");
            Console.WriteLine($"Final health: {health}");

            if (health > 100)
                Console.WriteLine("You are a true hero of legend!");
            else if (health > 50)
                Console.WriteLine("You survived your quest with honor!");
            else
                Console.WriteLine("You barely escaped... but tales will still be told of your bravery!");
        }
    }
}
