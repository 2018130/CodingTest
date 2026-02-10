using System;

/// <summary>
/// Summary description for Class1
/// </summary>
public class Task
{
    public static void Main(string[] args)
    {
        List<string> remainTime = new List<string>();

        int n = int.Parse(Console.ReadLine());
        int result = 0;
        for (int i = 0; i < n; i++)
        {
            string str = Console.ReadLine();

            if (str != "0")
            {
                string[] task = str.Split(' ');

                remainTime.Add(task[1] + " " + task[2]);
            }

            if (remainTime.Count > 0)
            {
                string[] curTask = remainTime[remainTime.Count - 1].Split(' ');
                remainTime.RemoveAt(remainTime.Count - 1);
                int grade = int.Parse(curTask[0]);
                int time = int.Parse(curTask[1]);
                time--;
                //Console.WriteLine($"time : {i} grade : {grade} remain : {time}");
                if (time <= 0)
                {
                    result += grade;
                }
                else
                {
                    remainTime.Add(grade.ToString() + " " + time.ToString());
                }
            }
        }

        Console.WriteLine(result);
    }
}
