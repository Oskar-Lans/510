using System;

namespace A510
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 20, 50, 123, 50, 50, 20, 20, 70, 70, 70 };
            int upprepad = 0;
            int[] mestUpprepad = new int[tal.GetLength(0)];
            int mestUpprepadGånger = 0;
            int mängd = 0;
            bool upprepadBool = false;

            for (int i = 0; i < tal.GetLength(0); i++)
            {
                upprepad = 0;
                for (int j = 0; j < tal.GetLength(0); j++)
                {
                    if (tal[i] == tal[j])
                    {
                        upprepad++;
                    }
                }
                if (upprepad > mestUpprepadGånger)
                {
                    for (int j = 0; j < tal.GetLength(0); j++)
                    {
                        mestUpprepad[j] = tal[i];
                        mestUpprepadGånger = upprepad;
                    }
                    mängd = 1;
                }
                else if (upprepad == mestUpprepadGånger)
                {
                    for (int j = 0; j < mängd; j++)
                    {
                        if (tal[i] != mestUpprepad[j])
                        {
                            upprepadBool = false;
                        }
                        else if (tal[i] == mestUpprepad[j])
                        {
                            upprepadBool = true;
                            break;
                        }
                    }
                    if (!upprepadBool)
                    {
                        mestUpprepad[mängd] = tal[i];
                        mängd++;
                    }

                }
            }
            Console.Write("Följande tal är vanligast: ");
            for (int i = 0; i < mängd; i++)
            {
                if (i != mängd-1)
                    Console.Write(mestUpprepad[i] + " och ");
                else
                    Console.Write(mestUpprepad[i]);

            }

        }
    }
}