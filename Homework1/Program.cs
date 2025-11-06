using System;

namespace Homework1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello world!");
            int point = 100;

            Console.WriteLine("You wake up this morning and need to go to school. What you gonna do?");
            Console.WriteLine("1. You gonna go to school.");
            Console.WriteLine("2. You gonna miss school.");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("Good idea. You get +25 points.");
                point += 25;
            }
            if (choice == 2)
            {
                Console.WriteLine("Bad idea. You lose 25 points.");
                point -= 25;
            }

            Console.WriteLine("You see a grandfather who is in a wheelchair and wants to cross to the other side of the crosswalk. What you gonna do?");
            Console.WriteLine("1. Help him cross.");
            Console.WriteLine("2. Ignore him.");
            int choice2 = int.Parse(Console.ReadLine());

            if (choice2 == 1)
            {
                Console.WriteLine("Good idea. You get +50 points.");
                point += 50;
            }
            if (choice2 == 2)
            {
                Console.WriteLine("Bad idea. You lose 50 points.");
                point -= 50;
            }
            Console.WriteLine("You have tomorrow a History test.");
            Console.WriteLine("1. You dont gonna study.");
            Console.WriteLine("2. You gonna study.");
            int choice3 = int.Parse(Console.ReadLine());

            if (choice3 == 1)
            {
                Console.WriteLine("Bad idea. You lose 25 points.");
                point -= 25;
            }
            if (choice3 == 2)
            {
                Console.WriteLine("Good idea. You get +25 points.");
                point += 25;
            }
            Console.WriteLine(" You have tomorrow a football match.");
            Console.WriteLine("1. You gonna go to play it.");
            Console.WriteLine("2. You gonna miss it.");
            int choice4 = int.Parse(Console.ReadLine());

            if (choice4 == 1)
            {
                Console.WriteLine("Good idea. You get +25 points.");
                point += 25;
            }
            if (choice4 == 2)
            {
                Console.WriteLine("Bad idea. You lose 25 points.");
                point -= 25;
            }

                Console.WriteLine($"Your final points: {point}");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
 
