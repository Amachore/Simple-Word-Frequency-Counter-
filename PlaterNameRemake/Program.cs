using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PlaterNameRemake
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== PLAYER PROFILE CREATOR =====");
            Console.WriteLine("Enter your player name:");
            string playerName = Console.ReadLine();

            Console.WriteLine("Who is your hero?");
            string hero = Console.ReadLine();
            Console.WriteLine("What is the hero's level?");
            int level = 0;
            level = Convert.ToInt32(Console.ReadLine());

            string status = " "; 
            switch (level)
            {
                case 1:
                    Console.WriteLine("Level 1 - Novice");
                    break
             
                case 2:
                    Console.WriteLine("Level 2 - Intermediate");
                    status = "Good Player!";
                    break;
                case 3:
                    Console.WriteLine("Level 3 - Advanced");
                    status = "Great Player!";
                    break;
                default:
                    Console.WriteLine("YOU ARE BEYOND THIS WORLD");
                    status = "Legendary Player!";
                    break;
            }
            Console.WriteLine();
            Results(playerName, hero, level, status);
            Console.ReadLine();
        }
        public static void UpperBanner(string title, int width)

        {
            int sides = (width - title.Length) / 2;
            string design = new string('=', sides) + title + new string('=', sides);
            Console.WriteLine(design);
        }
        
        public static void LowerBanner(int width)
        {
            string design = new string('=', width);
            Console.WriteLine(design);
        }
        public static void Results(string playerName, string hero, int level, string status)
        {
            UpperBanner("PLAYER PROFILE", 30);
            Console.WriteLine("Player Name: " + playerName);
            Console.WriteLine("Hero: " + hero);
            Console.WriteLine("Level: " + level);
            Console.WriteLine("Status: " + status);
            LowerBanner(30);
        }
    }
}



/*

   public static void UpperBanner(string message, int width)
   {
       int padding = (width - message.Length) / 2;
       string line = new string('=', padding) + " " + message + " " + new string('=', padding);
       if (line.Length < width) line += "=";
       Console.WriteLine(line);



            string heroName = Console.ReadLine();
            Console.WriteLine(heroName);
            Player player1 = new Player("KDA_King", 68, heroName);
            player1.DisplayProfile();
            Console.ReadLine();
        }
        public class Player
        {
            public string Username { get; set; }
            public int Level { get; set; }
            public string FavoriteHero { get; set; }

            public Player(string username, int level, string favoriteHero)
            {
                Username = username;
                Level = level;
                FavoriteHero = favoriteHero;
            }
            private string GetStatus()
            {
                if (Level >= 50)
                    return "Legendary!";
                else if (Level >= 20)
                    return "Expert";
                else
                    return "Amateur";
            }
            public void DisplayProfile()
            {
                Console.WriteLine("========== PLAYER PROFILE ==========");
                Console.WriteLine($"Username: {Username}");
                Console.WriteLine($"Level: {Level}");
                Console.WriteLine($"Favorite Hero: {FavoriteHero}");
                Console.WriteLine($"Status: {GetStatus()}");
                Console.WriteLine("====================================");
            }
        }
    }
}

   }
   */