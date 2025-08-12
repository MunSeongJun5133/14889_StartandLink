using System;

namespace _14889_StartandLink
{
    internal class Program
    {
        static Int32 n;
        static Int32[,] points;
        static Boolean[] team;
        static Int32 minv = Int32.MaxValue;
        static void Main(string[] args)
        {
            n = Int32.Parse(Console.ReadLine());

            points = new Int32[n, n];
            team = new Boolean[n];
            
            for(Int32 i = 0; i < n; i++)
            {
                String[] input = Console.ReadLine().Split();
                for(Int32 j = 0; j < input.Length; j++)
                    points[i, j] = Int32.Parse(input[j]);
            }

            Solve(0, 0);

            Console.WriteLine(minv);
        }

        static void Solve(Int32 depth, Int32 start)
        {
            if(depth == n / 2)
            {
                Int32 sp = 0;
                Int32 lp = 0;

                for(Int32 i = 0; i < n; i++)
                {
                    for(Int32 j = 0; j < n; j++)
                    {
                        if (team[i] && team[j])
                            sp += points[i, j];
                        else if (!team[i] && !team[j])
                            lp += points[i, j];
                    }
                }

                Int32 sub = Math.Abs(sp - lp);
                minv = Math.Min(minv, sub);
            }

            else
            {
                for(Int32 i = start; i < n; i++)
                {
                    team[i] = true;
                    Solve(depth + 1, i + 1);
                    team[i] = false;
                }
            }
        }
    }
}
