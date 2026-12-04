using System;
using System.Globalization;
using System.Text;

// Узел односвязного списка.
class Node
{
    public double Value;
    public Node? Next;
    public Node(double value) { Value = value; }
}

class NumberList
{
    public Node? Head { get; private set; }
    private Node? tail;
    public int Count { get; private set; }

    // Добавление в конец за O(1).
    public void AddLast(double value)
    {
        Node node = new Node(value);
        if (tail == null) Head = node;
        else tail.Next = node;
        tail = node;
        Count++;
    }

    public void Print(string label)
    {
        Console.Write(label);
        if (Head == null) Console.Write("(пусто)");
        for (Node? p = Head; p != null; p = p.Next)
        {
            Console.Write(p.Value.ToString("G", CultureInfo.InvariantCulture));
            if (p.Next != null) Console.Write(" ");
        }
        Console.WriteLine();
    }
}

class Program
{
    // Два прохода сохраняют исходный порядок внутри каждой группы.
    static NumberList Rearrange(NumberList source)
    {
        NumberList result = new NumberList();
        for (Node? p = source.Head; p != null; p = p.Next)
            if (p.Value < 0) result.AddLast(p.Value);
        for (Node? p = source.Head; p != null; p = p.Next)
            if (p.Value > 0) result.AddLast(p.Value);
        return result;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Алгоритмы и структуры данных. Задание 1, практическая часть, задание 2, вариант 17");
        Console.WriteLine("Выполнил: Кортунов Д.А., группа ИСз-256у");
        while (true)
        {
            Console.WriteLine("\n1 — создать список; 0 — выход");
            Console.Write("Выбор: ");
            string? choice = Console.ReadLine();
            if (choice == null || choice.Trim() == "0") break;
            if (choice.Trim() != "1") { Console.WriteLine("Неверный пункт меню."); continue; }
            Console.WriteLine("Введите числа через пробел (дробная часть через точку или запятую):");
            string? line = Console.ReadLine();
            if (line == null) break;
            NumberList source = new NumberList();
            bool valid = true;
            foreach (string token in line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!double.TryParse(token.Replace(',', '.'), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
                {
                    Console.WriteLine("Некорректное число: " + token);
                    valid = false;
                    break;
                }
                source.AddLast(value);
            }
            if (!valid) continue;
            NumberList result = Rearrange(source);
            source.Print("Исходный список: ");
            result.Print("Новый список: ");
            Console.WriteLine($"Исходных элементов: {source.Count}; новых: {result.Count}; исключено нулей: {source.Count - result.Count}");
        }
    }
}
