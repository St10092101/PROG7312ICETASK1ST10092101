using System;

namespace StudentManagement
{
    // 1. Student Class 
    public class Student
    {
        public int StudentNumber { get; } 
        public string Name { get; }
        public string Surname { get; }
        public double AveragePercentage { get; set; } 

        public Student(int studentNumber, string name, string surname, double averagePercentage)
        {
            StudentNumber = studentNumber;
            Name = name;
            Surname = surname;
            AveragePercentage = averagePercentage;
        }

        // Helper method to get Academic Class
        public string GetResultClassification()
        {
            if (AveragePercentage >= 75) return "First Class (Cum Laude)";
            if (AveragePercentage >= 70) return "Second Class (Division I)";
            if (AveragePercentage >= 60) return "Second Class (Division II)";
            if (AveragePercentage >= 50) return "Third Class (Pass)";
            return "Fail";
        }

        public override string ToString()
        {
            return $"Student No: {StudentNumber} | Name: {Name,-12} | Surname: {Surname,-12} | Avg: {AveragePercentage:F1}% | Result: {GetResultClassification()}";
        }
    }

    // Custom Singly Linked List Implementation
    public class CustomStudentList
    {
        private class Node
        {
            public Student Data { get; set; }
            public Node Next { get; set; }

            public Node(Student data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node head;
        public int Count { get; private set; }

        public CustomStudentList()
        {
            head = null;
            Count = 0;
        }

        // ADD: Append to the end
        public void Add(Student student)
        {
            Node newNode = new Node(student);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            Count++;
        }

        // INSERT: Insert at specific index
        public void Insert(int index, Student student)
        {
            if (index < 0 || index > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Invalid index");
            }

            Node newNode = new Node(student);

            if (index == 0)
            {
                newNode.Next = head;
                head = newNode;
            }
            else
            {
                Node current = head;
                for (int i = 0; i < index - 1; i++)
                {
                    current = current.Next;
                }
                newNode.Next = current.Next;
                current.Next = newNode;
            }
            Count++;
        }

        // SEARCH: Find a student by Student Number
        public Student SearchByStudentNumber(int studentNumber)
        {
            Node current = head;
            while (current != null)
            {
                if (current.Data.StudentNumber == studentNumber)
                {
                    return current.Data;
                }
                current = current.Next;
            }
            return null;
        }

        // REMOVE: Remove a student by Student Number
        public bool RemoveByStudentNumber(int studentNumber)
        {
            if (head == null) return false;

            if (head.Data.StudentNumber == studentNumber)
            {
                head = head.Next;
                Count--;
                return true;
            }

            Node current = head;
            while (current.Next != null)
            {
                if (current.Next.Data.StudentNumber == studentNumber)
                {
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        // SORT: Selection Sort using Average Percentage (Descending)
        public void SortByPercentageDescending()
        {
            if (head == null || head.Next == null) return;

            for (Node i = head; i != null; i = i.Next)
            {
                Node maxNode = i;

                for (Node j = i.Next; j != null; j = j.Next)
                {
                    // Comparing percentages instead of GPAs
                    if (j.Data.AveragePercentage > maxNode.Data.AveragePercentage)
                    {
                        maxNode = j;
                    }
                }

                if (maxNode != i)
                {
                    Student temp = i.Data;
                    i.Data = maxNode.Data;
                    maxNode.Data = temp;
                }
            }
        }

        // Display list contents
        public void Display()
        {
            if (head == null)
            {
                Console.WriteLine("The list is empty.");
                return;
            }
            Node current = head;
            while (current != null)
            {
                Console.WriteLine(current.Data);
                current = current.Next;
            }
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            CustomStudentList collegeList = new CustomStudentList();

            Console.WriteLine("--- 1. Populating Student List ---");
            collegeList.Add(new Student(2210045, "Thabo", "Mokoena", 68.5));
            collegeList.Add(new Student(2210089, "Chantel", "Du Plessis", 82.0));
            collegeList.Add(new Student(2210112, "Sipho", "Nkosi", 54.3));

            // Inserting a student into index 1
            collegeList.Insert(1, new Student(2210072, "Amogelang", "Baloyi", 76.8));
            collegeList.Display();

            Console.WriteLine("\n--- 2. Searching for Student Number: 2210089 ---");
            Student found = collegeList.SearchByStudentNumber(2210089);
            Console.WriteLine(found != null ? "Found: " + found : "Student not found.");

            Console.WriteLine("\n--- 3. Running Selection Sort (Highest Mark First) ---");
            collegeList.SortByPercentageDescending();
            collegeList.Display();
        }
    }
}