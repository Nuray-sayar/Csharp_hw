using System;
class Course
{
    private int credits;
    public string Code { get; init; }

    public string Name { get; set; }

    public int Credits
    {
        get { return credits; }
        set
        {
            if (value >= 1 && value <= 10)
            {
                credits = value;
            }
            else
            {
                Console.WriteLine("Error: Credit must be between 1 and 10!");
                credits = 1;
            }
        }
    }
    public Course(string code, string name, int credits)
    {
        Code = code;     
        Name = name;
        Credits = credits;
    }

    // Info metodu: "CENG211 Object Oriented Programming (4 cr)" seklinde dondurur
    public string Info()
    {
        return Code + " " + Name + " (" + Credits + " cr)";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // 5 derslik dizi olusturuyoruz
        Course[] courses = new Course[5];

        courses[0] = new Course("CENG211", "Object Oriented Programming", 4);
        courses[1] = new Course("MATH101", "Calculus I", 5);
        courses[2] = new Course("CENG301", "Software Engineering", 3);
        courses[3] = new Course("CENG213", "Data Structures", 4);
        courses[4] = new Course("PHYS101", "Physics I", 4);

        // 1) Tum dersleri foreach ile yazdir
        Console.WriteLine("--- Courses ---");
        foreach (Course c in courses)
        {
            Console.WriteLine(c.Info());
        }

        int totalCredits = 0;
        foreach (Course c in courses)
        {
            totalCredits = totalCredits + c.Credits;
        }
        Console.WriteLine();
        Console.WriteLine("Total Credits: " + totalCredits);

        // 3) Ders isimlerini alfabetik sirala (string[] + Array.Sort)
        string[] names = new string[courses.Length];
        for (int i = 0; i < courses.Length; i++)
        {
            names[i] = courses[i].Name;
        }

        Array.Sort(names); // diziyi A-Z siraya dizer

        Console.WriteLine();
        Console.WriteLine("--- Alphabetically Sorted Course Names ---");
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
    }
}