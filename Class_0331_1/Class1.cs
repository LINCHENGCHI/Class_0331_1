using System;
using static System.Net.Mime.MediaTypeNames;

public class Student
{
    private int ID;
    private string Name;
    private Test Score;

    // 修正點 1: 改為 public，外部才能用 Student.Count 存取
    public static int Count = 0;

    public Student(int id, string n, int m, int f)
    {
        ID = id;
        Name = n;
        Score = new Test(m, f);
        // 每建立一個實例，Count 就加 1
        Count++;
    }

    public string GetStudent()
    {
        string str = "學號 " + ID;
        str += "\n學生姓名 " + Name;
        str += "\n學生期中考 " + Score.GetMid();
        str += "\n學生期末考 " + Score.GetFinal();
        str += "\n平均分數 " + Score.GetAvg();
        return str;
    }
}
