using ConsoleApp7;

Management sm = new Management();

while (true)
{
    Console.WriteLine(" ");
    Console.WriteLine("Telebe elave etmek ucun (1-duymesine basin!)");
    Console.WriteLine("Butun telebeleri gostermek ucun (2-duymesine basin!)");
    Console.WriteLine("Secilmis telebeye bal elave etmek ucun (3-duymesine basin!)");
    Console.WriteLine("Secilmis telebenin ortalama bali ucun (4-duymesine basin!)");
    Console.WriteLine("Proqramdan cixis etmek ucun (0-duymesine basin)");
    Console.Write("Seciminiz: ");
    
    string secim = Console.ReadLine();

    switch (secim)
    {
        case "1":
            sm.AddStudent();
            break;
        case "2":
            sm.ShowAllStudents();
            break;
        case "3":
            sm.AddGrades();
            break;
        case "4":
            sm.GetAverage();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Yanlıs secim!\n");
            break;
    }
}

