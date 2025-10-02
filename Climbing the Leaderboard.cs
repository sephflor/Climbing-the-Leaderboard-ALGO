using System;
using System.Linq;

class Solution
{
    static void Main(string[] args)
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int[] ranked = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

        int m = Convert.ToInt32(Console.ReadLine());
        int[] player = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

        int[] result = Result.climbingLeaderboard(ranked, player);

        foreach (int r in result)
        {
            Console.WriteLine(r);
        }
    }
}

class Result
{
    public static int[] climbingLeaderboard(int[] ranked, int[] player)
    {
        int[] scores = ranked.Distinct().OrderByDescending(x => x).ToArray();
        int n = scores.Length;
        int[] result = new int[player.Length];
        int i = n - 1;

        for (int j = 0; j < player.Length; j++)
        {
            while (i >= 0 && player[j] >= scores[i])
                i--;
            result[j] = i + 2;
        }

        return result;
    }
}
