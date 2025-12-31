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

// =====================
// Doubly Linked List
// =====================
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

// =====================
// BST Tree (by Id)
// =====================
class BST
{
    class Node
    {
        public Student S;
        public Node L;
        public Node R;
        public Node(Student s) { S = s; }
    }

    Node root;

    public bool Insert(Student s)
    {
        bool inserted = false;
        root = InsertRec(root, s, ref inserted);
        return inserted;
    }

    Node InsertRec(Node node, Student s, ref bool inserted)
    {
        if (node == null)
        {
            inserted = true;
            return new Node(s);
        }

        if (s.Id < node.S.Id) node.L = InsertRec(node.L, s, ref inserted);
        else if (s.Id > node.S.Id) node.R = InsertRec(node.R, s, ref inserted);
        else inserted = false;

        return node;
    }

    public List<Student> InOrderList()
    {
        List<Student> res = new List<Student>();
        InOrderCollect(root, res);
        return res;
    }

    void InOrderCollect(Node node, List<Student> res)
    {
        if (node == null) return;
        InOrderCollect(node.L, res);
        res.Add(node.S);
        InOrderCollect(node.R, res);
    }

    public void PrintInOrder()
    {
        if (root == null)
        {
            AnsiConsole.MarkupLine("[red]There are no students.[/]");
            return;
        }
        Program.ShowStudentsTable(InOrderList(), "Students InOrder (BST)");
    }

    public void PrintAbove85()
    {
        if (root == null)
        {
            AnsiConsole.MarkupLine("[red]There are no students.[/]");
            return;
        }

        List<Student> res = new List<Student>();
        Above85Collect(root, res);

        if (res.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No students with score > 85.[/]");
            return;
        }

        Program.ShowStudentsTable(res, "Students with score > 85");
    }

    void Above85Collect(Node node, List<Student> res)
    {
        if (node == null) return;
        Above85Collect(node.L, res);
        if (node.S.Avg > 85) res.Add(node.S);
        Above85Collect(node.R, res);
    }

    public bool DeleteById(int id)
    {
        bool deleted = false;
        root = DeleteRec(root, id, ref deleted);
        return deleted;
    }

    Node DeleteRec(Node node, int id, ref bool deleted)
    {
        if (node == null) return null;

        if (id < node.S.Id) node.L = DeleteRec(node.L, id, ref deleted);
        else if (id > node.S.Id) node.R = DeleteRec(node.R, id, ref deleted);
        else
        {
            deleted = true;

            if (node.L == null) return node.R;
            if (node.R == null) return node.L;

            Node min = FindMin(node.R);
            node.S = min.S;
            node.R = DeleteRec(node.R, min.S.Id, ref deleted);
        }

        return node;
    }

    Node FindMin(Node node)
    {
        while (node.L != null) node = node.L;
        return node;
    }

    // Recursive search by average
    public List<Student> SearchByAvg(double target)
    {
        List<Student> res = new List<Student>();
        SearchAvgRec(root, target, res);
        return res;
    }

    void SearchAvgRec(Node node, double target, List<Student> res)
    {
        if (node == null) return;

        SearchAvgRec(node.L, target, res);

        if (Math.Abs(node.S.Avg - target) < 0.000001)
            res.Add(node.S);

        SearchAvgRec(node.R, target, res);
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
                    .AddChoices("Double list", "BST Tree", "Exit")
            );

            if (mode == "Exit") break;
            if (mode == "Double list") ListMode();
            else if (mode == "BST Tree") TreeMode();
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

    static void TreeMode()
    {
        BST tree = new BST();

        AnsiConsole.MarkupLine("\n[cyan]Enter 5 students (BST: student number must be unique):[/]");
        int count = 0;
        while (count < 5)
        {
            Student s = ReadStudent();
            if (tree.Insert(s)) count++;
            else AnsiConsole.MarkupLine("[red]Duplicate number! Re-enter with a different number.[/]");
        }

        while (true)
        {
            string ch = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]--- BST Tree ---[/]")
                    .AddChoices(
                        "Show InOrder",
                        "Add student",
                        "Show students with score > 85",
                        "Delete student by number",
                        "Recursive search by average",
                        "Back"
                    )
            );

            if (ch == "Back") break;

            if (ch == "Show InOrder") tree.PrintInOrder();
            else if (ch == "Add student")
            {
                Student s = ReadStudent();
                if (!tree.Insert(s)) AnsiConsole.MarkupLine("[red]Duplicate number! Not added.[/]");
            }
            else if (ch == "Show students with score > 85") tree.PrintAbove85();
            else if (ch == "Delete student by number")
            {
                Console.Write("Enter the student's number to delete: ");
                int id = ReadInt();
                if (tree.DeleteById(id)) AnsiConsole.MarkupLine("[green]Deleted.[/]");
                else AnsiConsole.MarkupLine("[red]The student could not be found.[/]");
            }
            else if (ch == "Recursive search by average")
            {
                Console.Write("Enter the result: ");
                double t = ReadDouble();
                PrintSearch(tree.SearchByAvg(t));
            }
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
