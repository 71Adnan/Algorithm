using System;
using System.Collections.Generic;
using Spectre.Console;


enum Grade
{
    Fail = 1,
    Good,
    VeryGood,
    Excellent
}

class Student
{
    public int Id;
    public string Name;
    public string Gov;
    public double Exam1;
    public double Exam2;
    public double Avg;
    public Grade Grade;

    public void Calc()
    {
        Avg = (Exam1 + Exam2) / 2.0;

        if (Avg < 50) Grade = Grade.Fail;
        else if (Avg < 65) Grade = Grade.Good;
        else if (Avg < 80) Grade = Grade.VeryGood;
        else Grade = Grade.Excellent;
    }

    public string GradeArabic()
    {
        if (Grade == Grade.Fail) return "Fail";
        if (Grade == Grade.Good) return "Good";
        if (Grade == Grade.VeryGood) return "Very Good";
        return "Excellent";
    }
}

// Doubly Linked List
class DList
{
    class Node
    {
        public Student S;
        public Node Prev;
        public Node Next;
        public Node(Student s) { S = s; }
    }

    Node head;
    Node tail;

    //Add Student to First List
    public void AddFirst(Student s)
    {
        Node n = new Node(s);
        if (head == null)
        {
            head = tail = n;
        }
        else
        {
            n.Next = head;
            head.Prev = n;
            head = n;
        }
    }

    //Add student to End List
    public void AddLast(Student s)
    {
        Node n = new Node(s);
        if (tail == null)
        {
            head = tail = n;
        }
        else
        {
            n.Prev = tail;
            tail.Next = n;
            tail = n;
        }
    }

    public List<Student> ToList()
    {
        List<Student> list = new List<Student>();
        Node cur = head;
        while (cur != null)
        {
            list.Add(cur.S);
            cur = cur.Next;
        }
        return list;
    }

    public void PrintAll()
    {
        if (head == null)
        {
            AnsiConsole.MarkupLine("[red]There are no students![/]");
            return;
        }

        Program.ShowStudentsTable(ToList(), "All Students (Double List)");
    }

    
    public void SortByName()
    {
        if (head == null) return;

        bool swapped;
        do
        {
            swapped = false;
            Node cur = head;
            while (cur != null && cur.Next != null)
            {
                if (string.Compare(cur.S.Name, cur.Next.S.Name, StringComparison.Ordinal) > 0)
                {
                    Student tmp = cur.S;
                    cur.S = cur.Next.S;
                    cur.Next.S = tmp;
                    swapped = true;
                }
                cur = cur.Next;
            }
        } while (swapped);

        AnsiConsole.MarkupLine("[green]Sorted by name.[/]");
    }



    public void SortByAvg()
    {
        if (head == null) return;

        bool swapped;
        do
        {
            swapped = false;
            Node cur = head;
            while (cur != null && cur.Next != null)
            {
                if (cur.S.Avg > cur.Next.S.Avg)
                {
                    Student tmp = cur.S;
                    cur.S = cur.Next.S;
                    cur.Next.S = tmp;
                    swapped = true;
                }
                cur = cur.Next;
            }
        } while (swapped);

        AnsiConsole.MarkupLine("[green]Sorted by result.[/]");
    }

    // Recursive search by average
    public List<Student> SearchByAvg(double target)
    {
        List<Student> res = new List<Student>();
        SearchRec(head, target, res);
        return res;
    }

    void SearchRec(Node node, double target, List<Student> res)
    {
        if (node == null) return;

        if (Math.Abs(node.S.Avg - target) < 0.000001)
            res.Add(node.S);

        SearchRec(node.Next, target, res);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            string mode = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[cyan]=== Select program mode ===[/]")
                    .AddChoices("Double list", "Exit")
            );

            if (mode == "Exit") break;
            else if (mode == "Double list") ListMode();      
        }
    }

    static void ListMode()
    {
        DList list = new DList();

        AnsiConsole.MarkupLine("\n[cyan]Enter 5 students:[/]");
        for (int i = 0; i < 5; i++)
            list.AddLast(ReadStudent());

        while (true)
        {
            string ch = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]--- Double List ---[/]")
                    .AddChoices(
                        "Show students",
                        "Sort by name",
                        "Sort by score",
                        "Recursive search by average",
                        "Add student at the beginning",
                        "Add student at the end",
                        "Back"
                    )
            );

            if (ch == "Back") break;

            if (ch == "Show students") list.PrintAll();
            else if (ch == "Sort by name") list.SortByName();
            else if (ch == "Sort by score") list.SortByAvg();
            else if (ch == "Recursive search by average")
            {
                Console.Write("Enter the result: ");
                double t = ReadDouble();
                PrintSearch(list.SearchByAvg(t));
            }
            else if (ch == "Add student at the beginning") list.AddFirst(ReadStudent());
            else if (ch == "Add student at the end") list.AddLast(ReadStudent());
        }
    }

  
    // ======= Spectre Table for Students =======
    public static void ShowStudentsTable(List<Student> students, string title)
    {
        var table = new Table();
        table.Title($"[bold]{title}[/]");
        table.AddColumn("ID");
        table.AddColumn("Name");
        table.AddColumn("Gov");
        table.AddColumn("Exam1");
        table.AddColumn("Exam2");
        table.AddColumn("Avg");
        table.AddColumn("Grade");

        foreach (var s in students)
        {
            table.AddRow(
                s.Id.ToString(),
                s.Name ?? "",
                s.Gov ?? "",
                s.Exam1.ToString(),
                s.Exam2.ToString(),
                s.Avg.ToString("0.00"),
                s.GradeArabic()
            );
        }

        AnsiConsole.Write(table);
    }

    static void PrintSearch(List<Student> found)
    {
        if (found.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No results found.[/]");
            return;
        }

        ShowStudentsTable(found, "Search results");
    }

    static Student ReadStudent()
    {
        Student s = new Student();

        Console.Write("Student number: ");
        s.Id = ReadInt();

        Console.Write("Full name: ");
        s.Name = ReadText();

        Console.Write("Governorate: ");
        s.Gov = ReadText();

        Console.Write("First test mark: ");
        s.Exam1 = ReadDouble();

        Console.Write("Second test mark: ");
        s.Exam2 = ReadDouble();

        s.Calc();
        AnsiConsole.MarkupLine($"[green]Outcome = {s.Avg:0.00} | Appreciation = {s.GradeArabic()}[/]");

        return s;
    }

    static int ReadInt()
    {
        while (true)
        {
            string x = Console.ReadLine();
            if (int.TryParse(x, out int v)) return v;
            Console.Write("Enter a valid number: ");
        }
    }

    static double ReadDouble()
    {
        while (true)
        {
            string x = Console.ReadLine() ?? "";
            x = x.Replace(',', '.');

            if (double.TryParse(x, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double v))
                return v;

            Console.Write("Enter a valid number: ");
        }
    }

    static string ReadText()
    {
        while (true)
        {
            string s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.Write("Don't leave it empty: ");
        }
    }
}
