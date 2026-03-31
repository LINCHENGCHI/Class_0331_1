using System;

namespace Class_0331_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Create the student instance
            Student joe = new Student(1234, "Joe", 92, 88);

            // 2. Display the student's detailed information
            Console.WriteLine("--- 學生詳細資料 ---");
            Console.WriteLine(joe.GetStudent());

            Console.WriteLine("------------------");

            // 3. Access the static 'Count' variable from the Student class
            // Since it's static, we call it using the Class name, not the instance 'joe'
            Console.WriteLine($"目前總學生人數: {Student.Count}");

            // Keep the console window open
            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadKey();
        }
    }
}