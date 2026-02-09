using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Project
{/*
    public static void Main(string[] args)
    {
        string str = Console.ReadLine();
        Queue<string> strQueue = new Queue<string>();
        strQueue.Enqueue(str + "_0_0"); //4번 사용 횟수, 현재 교환 수

        while(strQueue.Count > 0)
        {
            string[] curStr = strQueue.Dequeue().Split('_');
            int errorIdx = CompareTo(curStr[0]);

            // 종료 조건
            if (curStr[0].Length == errorIdx)
            {
                Console.WriteLine(curStr[2]);
                break;
            }

            string insertedStr = Insert(curStr[0], curStr[0].Length - 1 - errorIdx, curStr[0][errorIdx]);
            string removedStr = Remove(curStr[0], errorIdx);
            string changedStr = Change(curStr[0], curStr[0].Length - 1 - errorIdx, )
        }
    }

    private static string Insert(string origin, int idx, char c)
    {
        List<char> charList = origin.ToList();
        charList.Insert(idx, c);

        string str = "";
        foreach(char ch in charList)
        {
            str += ch;
        }

        return str;
    }

    private static string Remove(string origin, int idx)
    {
        List<char> charList = origin.ToList();
        charList.RemoveAt(idx);

        string str = "";
        foreach (char ch in charList)
        {
            str += ch;
        }

        return str;
    }
    private static string Change(string origin, int idx, char c)
    {
        List<char> charList = origin.ToList();
        string str = "";

        for (int i = 0; i < charList.Count; i++)
        {
            if (idx == i)
            {
                str += c;
            }
            else
            {
                str += charList[i];
            }
        }

        return str;
    }
    private static string ChangeTo(string origin, int aIdx, int bIdx)
    {
        List<char> charList = origin.ToList();
        string str = "";

        for (int i = 0; i < charList.Count; i++)
        {
            if(i == aIdx)
            {
                str += charList[bIdx];
            }
            else if(i == bIdx)
            {
                str += charList[aIdx];
            }
            else
            {
                str += charList[i];
            }
        }

        return str;
    }

    private static int CompareTo(string origin)
    {
        for(int i = 0; i < origin.Length / 2; i++)
        {
            if(origin[i] != origin[origin.Length - i - 1])
            {
                return i;
            }
        }

        return origin.Length;
    }*/

    static int[] zeroCount = new int[41];
    static int[] oneCount = new int[41];
    static int[] dp = new int[41];

    public static int Fibonacci(int n)
    {
        if(dp[n] != 0)
        {
            return dp[n];
        }

        if(n == 0)
        {
            return dp[0];
        }
        else if(n == 1)
        {
            return dp[1];
        }

        dp[n] = Fibonacci(n - 1) + Fibonacci(n - 2);

        zeroCount[n] = zeroCount[n - 1] + zeroCount[n - 2];
        oneCount[n] = oneCount[n - 1] + oneCount[n - 2];

        return dp[n];
    }

    public static void Main(string[] args)
    {
        zeroCount[0] = 1;
        oneCount[1] = 1;
        dp[0] = 0;
        dp[1] = 1;

        string input = Console.ReadLine();
        int n = int.Parse(input);

        for(int i = 0; i < n; i++)
        {
            int num = int.Parse(Console.ReadLine());
            Fibonacci(num);
            Console.WriteLine($"{zeroCount[num]} {oneCount[num]}");
        }
    }
}

