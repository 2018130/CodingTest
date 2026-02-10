using System;

public class Class1
{

    static int[] zeroCount = new int[41];
    static int[] oneCount = new int[41];
    static int[] dp = new int[41];

    public static int Fibonacci(int n)
    {
        if (dp[n] != 0)
        {
            return dp[n];
        }

        if (n == 0)
        {
            return dp[0];
        }
        else if (n == 1)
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

        for (int i = 0; i < n; i++)
        {
            int num = int.Parse(Console.ReadLine());
            Fibonacci(num);
            Console.WriteLine($"{zeroCount[num]} {oneCount[num]}");
        }
    }
}
