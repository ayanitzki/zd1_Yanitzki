using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd1_Yanitzki
{
    class Cat
    {
        private string name;
        private double weight;

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                bool OnlyLetters = true;

                foreach (var ch in value)
                {
                    if (!char.IsLetter(ch))
                    {
                        OnlyLetters = false;
                    }
                }

                if (OnlyLetters)
                {
                    name = value;
                }
                else
                {
                    Console.WriteLine($"{value} - неправильное имя");
                }
            }
        }
        public double Weight
        {
            get
            {
                return weight;
            }
            set
            {
                bool AllowInit = true;
                string message = "";

                if (value == 0)
                {
                    message = "Вес кота не может быть 0";
                    AllowInit = false;
                }
                if (value < 0)
                {
                    message = "Вес кота не может быть меньше 0";
                    AllowInit = false;
                }

                if (AllowInit)
                {
                    weight = value;
                }
                else
                {
                    Console.WriteLine($"Ошибка: {message}");
                }
            }
        }

        public Cat(string CatName, double CatWeight)
        {
            Name = CatName;
            Weight = CatWeight;
        }

        public void Meow()
        {
            Console.WriteLine($"{name}: МЯЯЯЯЯЯЯЯЯЯЯЯЯЯУ!!!!!!!!!!");
        }

        public void SetCatName(string CatName)
        {
            bool OnlyLetters = true;

            foreach (var ch in CatName)
            {
                if (!char.IsLetter(ch))
                {
                    OnlyLetters = false;
                }
            }

            if (OnlyLetters)
            {
                name = CatName;
            }
            else
            {
                Console.WriteLine($"{CatName} - неправильное имя");
            }
        }
    }
}
