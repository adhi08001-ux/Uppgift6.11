using System;

class Program
{
    static void Main()
    {
        RitaKvadrat(4, 'A');
        Console.WriteLine();
        RitaKvadrat(3, 'B', 2);
    }

    static void RitaKvadrat(int storlek, char tecken, int mellanrum = 0)
    {
        for (int rad = 0; rad < storlek; rad++)
        {
            for (int kolumn = 0; kolumn < storlek; kolumn++)
            {
                Console.Write(tecken);

                if (kolumn < storlek - 1)
                {
                    Console.Write(new string(' ', mellanrum));
                }
            }

            Console.WriteLine();

            if (rad < storlek - 1)
            {
                for (int i = 0; i < mellanrum; i++)
                {
                    Console.WriteLine();
                }
            }
        }
    }
}
