using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stady
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fighter[] faighters = new Fighter[]
            {
                new Fighter("Карлсон", 100, 25, 5),
                new Fighter("Супермен", 50, 25, 10),
                new Fighter("Бэтмен", 70, 50, 25),
                new Fighter("Емеля", 25, 75, 0),

            };

            for (int i = 0; i < faighters.Length; i++)
            {
                Console.Write((i + 1) + " ");
                faighters[i].ShowStats();
            }

            int fighterNumber;

            Console.WriteLine("\n** " + new string('-', 25)+ " **");

            Console.Write("Выберите первого бойца ");
            fighterNumber = Convert.ToInt32(Console.ReadLine()) - 1;
            Fighter firstFighter = faighters[fighterNumber];

            Console.Write("Выберите второго бойца ");
            fighterNumber = Convert.ToInt32(Console.ReadLine()) - 1;
            Fighter secondFighter = faighters[fighterNumber];
            
            Console.WriteLine("** " + new string('-', 25) + " **\n");

            while (firstFighter.Helhth>0 && secondFighter.Helhth>0)
            {

                firstFighter.TakeDamage(secondFighter._damage);
                secondFighter.TakeDamage(firstFighter._damage);

                firstFighter.ShowCurrentHelth();
                secondFighter.ShowCurrentHelth();
            }

        }
    }

    class Fighter
    {
        private string _name;
        private int _helth;
        private int _armor;
        public int _damage { get; private set; }

        public int Helhth
        {
            get { return _helth; }
        }

        public Fighter(string name, int helth, int damage, int armor)
        {
            _name = name;
            _helth = helth;
            _damage = damage;
            _armor = armor;
        }

        public int TakeDamage(int damage)
        {
            _helth -= damage - _armor;
            return _helth;
        }
        public void ShowStats()
        {
            Console.WriteLine($"боец {_name}, наносимый урон: {_damage}, здоровье: {_helth}, борня: {_armor}");
        }

        public void ShowCurrentHelth()
        {
            Console.WriteLine($"Здоровье персонажа {_name} равно: {_helth}");
        }
    }

}
