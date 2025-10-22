using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SloppyJoe
{
    internal class MenuItem
    {
        public Random Ramdomizer = new Random();
        public string[] Proteins = { "Roast beef", "Salami", "Turkey", "Ham", "Pastrami", "Tofu" };
        public string[] Condiments = { "yellow mustard", "brown mustard", "honey mustard", "mayo", "relish", "french dressing" };
        public string[] Breads = { "rye", "white", "wheat", "pumpernickel", "a roll" };
        public string Description = "";
        public string Price;
    
    public void Generate()
        {
            string randomProtein = Proteins[Ramdomizer.Next(Proteins.Length)];
            string randomCondiment = Condiments[Ramdomizer.Next(Condiments.Length)];
            string randomBread = Breads[Ramdomizer.Next(Breads.Length)];
            Description = randomProtein + "with" + randomCondiment + "on" + randomBread;

            decimal bucks = Ramdomizer.Next(2, 5);
            decimal cents = Ramdomizer.Next(1, 98);
            decimal price = bucks + (cents * .01M);
            Price = price.ToString("c");
        }
    }
}