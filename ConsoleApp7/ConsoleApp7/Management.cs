namespace ConsoleApp7;

public class Management : Student
{
    public Student[] students = new Student[0];
    public void AddStudent()
    {
    ILK:
        Console.Write("ID: ");
        int id = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < students.Length; i++)
        {
            if (students[i].Id == id)
            {
                Console.WriteLine("Bu ID-e sahib basqa telebe var!");
                goto ILK;
            }

        }
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Surname: ");
        string surname = Console.ReadLine();

        Student student1 = new Student(id, name, surname);
        Array.Resize(ref students, students.Length + 1);
        students[students.Length - 1] = student1;
    }

    public void ShowAllStudents()
    {
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine(" ");
            Console.WriteLine($"ID: {students[i].Id}");
            Console.WriteLine($"Ad,Soyad:{students[i].Name},{students[i].Surname}");
            Console.WriteLine(" ");
        }
    }

    public void AddGrades()
    {
        Console.WriteLine("Telebenin ID-sini daxil edin: ");
        int id = Convert.ToInt32(Console.ReadLine());
        if (students.Length == 0)
        {
            Console.WriteLine("Telebe daxil etmemisiniz,telebe daxil etmeyiniz mutleqdir!");
        }
        for (int i = 0; i < students.Length; i++)
        {
            if (students[i].Id == id)
            {
                Console.WriteLine("Nece qiymet daxil etmek isteyirsiniz?");
                int say = Convert.ToInt32(Console.ReadLine());

                int[] studentsGrades = new int[say];

                for (int j = 0; j <= say; j++)
                {
                    Console.WriteLine($"{j + 1}-ci qiymet:");
                    students[i].Grades = new int[say] ;
                    students[i].Grades[j] = Convert.ToInt32(Console.ReadLine());
                    
                }
                Console.WriteLine(students[i].GetAverage());
            }
        }

        //Console.WriteLine("Qiymeti daxil edin: ?");
        //int grade = Convert.ToInt32(Console.ReadLine());
        //bool isFound = false;

        //foreach (var student in students)
        //{
        //    if(student.Id == id)
        //    {
        //        int[] studentGrades  = student.Grades;
        //        Array.Resize(ref studentGrades, studentGrades.Length + 1);
        //        studentGrades[studentGrades.Length - 1] = grade;
        //        student.Grades = studentGrades;
        //        isFound = true;
        //        Console.WriteLine($"{student.GetAverage()}");
        //    }

        //}

        //if (!isFound)
        //{
        //    Console.WriteLine("Bu id-e mexsus obyekt tapilmadi.");
        //}

    }

    public override double GetAverage()
    {
        return base.GetAverage();
    }
}
