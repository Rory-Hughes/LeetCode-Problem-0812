/*
public class Solution
{
    public double LargestTriangleArea(int[][] points)
    {
        double maxArea = 0;

        foreach (var point1 in points)
        {
            int x1 = point1[0];
            int y1 = point1[1];

            foreach (var point2 in points)
            {
                int x2 = point2[0];
                int y2 = point2[1];

                foreach (var point3 in points)
                {
                    int x3 = point3[0];
                    int y3 = point3[1];

                    int vectorX1 = x2 - x1;  // x component of vector from p1 to p2
                    int vectorY1 = y2 - y1;  // y component of vector from p1 to p2
                    int vectorX2 = x3 - x1;  // x component of vector from p1 to p3
                    int vectorY2 = y3 - y1;  // y component of vector from p1 to p3

                    double currentArea = Math.Abs(vectorX1 * vectorY2 - vectorX2 * vectorY1) / 2.0;

                    maxArea = Math.Max(maxArea, currentArea);
                }
            }

        }
        return maxArea;
    }
}*/


public class Solution
{
    public double LargestTriangleArea(int[][] points)
    {
        double maxArea = 0;
        var arrayLen = points.Length;
        for (int i = 0; i < arrayLen - 2; i++)
        {
            for (int j = i + 1; j < arrayLen; j++)
            {
                for (int k = j + 1; k < arrayLen; k++)
                {
                    var currentArea = GetArea(points[i], points[j], points[k]);
                    if (currentArea > maxArea)
                    {
                        maxArea = currentArea;
                    }
                }
            }
        }

        return maxArea;

    }

    public double GetArea(int[] pointA, int[] pointB, int[] pointC)
    {
        return Math.Abs((double)(pointA[0] * (pointB[1] - pointC[1]) + pointB[0] * (pointC[1] - pointA[1]) + pointC[0] * (pointA[1] - pointB[1]))) / 2;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Solution solution = new Solution();
        int[][] points = new int[][]
        {
            new int[] {0, 0},
            new int[] {0, 1},
            new int[] {1, 0},
            new int[] {0, 2},
            new int[] {2, 0}
        };
        double result = solution.LargestTriangleArea(points);
        Console.WriteLine($"The largest triangle area is: {result}");
    }
}