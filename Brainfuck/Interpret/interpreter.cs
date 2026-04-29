namespace Brainfuck.Interpret
{
    static class Interpreter
    {
        public static void Run(string input, int delay = 0)
        {
            byte[] tape = new byte[256];
            Dictionary<int, int> brackets = new Dictionary<int, int>();
            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == '[')
                {
                    stack.Push(i);
                }
                else if (c == ']')
                {
                    int start = stack.Pop();
                    brackets[start] = i;
                    brackets[i] = start;
                }
            }

            int idx = 0;
            int ptr = 0;
            
            while (idx < input.Length)
            {
                char c = input[idx];

                if (c == '+')
                {
                    tape[ptr]++;
                }
                else if (c == '-')
                {
                    tape[ptr]--;
                }
                else if (c == '>')
                {
                    ptr++;
                    if (ptr >= tape.Length)
                    {
                        ptr = 0;
                    }
                }
                else if (c == '<')
                {
                    ptr--;
                    if (ptr < 0)
                    {
                        ptr = 255;
                    }
                }
                else if (c == '.')
                {
                    Console.Write((char)tape[ptr]);
                }
                else if (c == ',')
                {
                    byte b = (byte) Console.ReadKey().KeyChar;
                    tape[ptr] = b;
                }
                else if (c == '[' && tape[ptr] == 0)
                {
                    idx = brackets[idx];
                }
                else if (c == ']' && tape[ptr] != 0)
                {
                    idx = brackets[idx];
                }
                
                idx++;
                
                Thread.Sleep(delay);
            }
        }
    }
}