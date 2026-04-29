using Brainfuck.Interpret;

namespace Brainfuck
{
    static class Program
    {
        static void ShowUsage()
        {
            Console.WriteLine("List of operators:\n" +
                              " Plus(+): increment cell\n" +
                              " Minus(-): decrement cell\n" +
                              " Less than(<): move pointer left\n" +
                              " More than(>): move pointer right\n" +
                              " Period(.): Output value in Ascii\n" +
                              " Comma(,): Takes input\n" +
                              " Open square bracket('['): start loop\n" +
                              " Close square bracket(']'): end loop if cell is 0\n" +
                              "  otherwise loop back to its corresponding '['\n" +
                              "Usage: Brainfuck.exe <program> [-s <int>]");
        }
        
        static void Main(string[] args)
        {
            int delay = 0;

            if (args.Length != 1 && args.Length != 3)
            {
                ShowUsage();
                return;
            }

            if (args.Length == 3)
            {
                if (args[1] != "-s" || !int.TryParse(args[2], out delay))
                {
                    ShowUsage();
                    return;
                }
            }
            
            Console.Clear();
            
            bool isFile = File.Exists(args[0]);
            
            string input = isFile ? File.ReadAllText(args[0]) : args[0];

            Interpreter.Run(input, delay);
        }
    }
}