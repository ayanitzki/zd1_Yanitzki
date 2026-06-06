using zd1_Yanitzki;

Console.WriteLine("Введите кол-во котов которое хотите добавить");
int catCount = Convert.ToInt32(Console.ReadLine());

for (int i = 0; i < catCount; i++)
{
    Console.WriteLine("Введите имя кота");
    string CatName = Console.ReadLine();
    Console.WriteLine("Введите вес кота");
    double CatWeight = Convert.ToDouble(Console.ReadLine());
    Cat cat = new Cat(CatName, CatWeight);

    cat.Meow();
}

