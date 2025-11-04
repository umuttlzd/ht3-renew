namespace ConsoleApp7;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int[] Grades { get; set; } = new int[0];

    public Student()
    {
    }

    public Student(int id, string name, string surname)
    {
        this.Id = id;
        this.Name = name;
        this.Surname = surname;
    }

    public virtual double GetAverage()
    {
        if (Grades.Length == 0)
        {
            return 0;
        }
        double sum = 0;
        foreach (var average in Grades)
        {
            sum = sum + average;
        }
        Console.Write("Ortalama:");
        return sum / Grades.Length;
    }


}

