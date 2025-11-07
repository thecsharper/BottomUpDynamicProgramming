var tests = new[]
       {
            ([
                [1, 5, 3],
                [2, 9, 4]
            ], 5),  // 1 (color0) + 4 (color2)

            ([
                [1, 3],
                [2, 4],
                [3, 1]
            ], 5),  // 1+4+1

            (new[] {
                new[] {10}
            }, 10)
        };

foreach (var (costs, expected) in tests)
{
    var ans = HousePainter.MinCost(costs);
    Console.WriteLine($"{ans}  {(ans == expected ? "OK" : "FAIL")} (expected {expected})");
}

public class HousePainter
{
    public static int MinCost(int[][] costs)
    {
        var n = costs.Length;
        if (n == 0) return 0;
        var k = costs[0].Length;

        var dp = new int[k];
        for (var j = 0; j < k; j++)
            dp[j] = costs[0][j];

        for (var i = 1; i < n; i++)
        {
            int min1 = -1, min2 = -1;
            for (var j = 0; j < k; j++)
            {
                if (min1 == -1 || dp[j] < dp[min1])
                {
                    min2 = min1;
                    min1 = j;
                }
                else if (min2 == -1 || dp[j] < dp[min2])
                    min2 = j;
            }

            for (var j = 0; j < k; j++)
            {
                var minPrev = (j == min1) ? dp[min2] : dp[min1];
                dp[j] = costs[i][j] + minPrev;
            }
        }

        var result = int.MaxValue;
        for (var j = 0; j < k; j++)
            result = Math.Min(result, dp[j]);

        return result;
    }
}