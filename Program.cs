/*======================================================================================================================================================*\
|               .%#@+                                                                       *#%.                     ..    ..                     -*--@: |
|              -##+@.                                      +##.                             @##                    -###*  *#@                   -+:   *+ |
|             -###*                                      .##%*             +##%##+   -##*   =#=                   %#++%  :##%               -%=::.   .=+=|
|            :##:                                       :#@%+          -%#*   %##.  -##%   -##.                 .##.=%  .###.             .@%+@ -+. .. -+|
|       . -=###-                                       :###*         +##.    @##.  *##@.   @#-                 :#% #=   @##.             *@#=####:  ..=* |
|      %#=--##:                        **          :*--###-         .*:     %##. .@###.   %#.                 *#+*#:   +#%            +#@=+=%%@#%:*- *+  |
|         -##*           -@####=    -####*      :###%@##%                  %##. +#%##*   @#.  .%#+   .@#+.   -#@##.  .##%           =@+##@=:=#.  -@+.@.  |
|        +##*         .%###=  ##*.%#=.-##*   . @#=  *###.  :#.            @##.:##-*##. .#%  =####=  @###@. ..###+  .@##@  :@@.        %#@*.*=%#+--=+:@   |
|       =##@%%%%%+:-. --##-   @#-..  *#%  .%#:@#: -#*:#@ +#=             *##@##*  .##%##-    -##:.##.:##.:#%:#=   %#+##-@#*          =% +%++.+@:%@ :.@-  |
|  -+%@###:      .+###*.##  +#@.     @#=##@- -#@*#=   :@@:               %###-      .-       -####-  +###*  .#@*##::###+          .:##=:=%=#@.:@..%+=#+. |
|.%@=@##+            -.  *@=-         :+-     .+:                         ..                   ..     ..      ..   @#+#%          .*###+*%#:.##%*-=@*%:  |
|                   /\                                                                                            %#% :#*      .--=###-  ..#:.#+-%#-%#:  |
|                    \\ _____________________________________________________________________                    +#@ -#%    +#%. :..  *@@.  +=:*##:+@=-  |
|      (O)[\\\\\\\\\\(O)#####################################################################>                  -##..#+    . :@=-     .  :=-.+=+%**%#@   |
|                    //                                                                                         @#:+#.      .  .      ..-*+:.. -.*@.-..  |
|                   \/                                                                                         *##@-                ..      ..::.###:    |
\*======================================================================================================================================================*/
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace MathFlash
{
    public static class Program
    {

        private static Random Ra = new Random();
        private static int NR { get; set; } = 0;
        private static int NW { get; set; } = 0;
        private static int[] Q { get; set; } = { 0, 0 };
        private static int[] R { get; set; } = { 2, 13 };
        private static Operators Op { get; set; } = Operators.Add;

        private static bool RandomOp { get; set; } = true;

        public static void Main(string[] args)
        {
            
            if (args.Length > 0)
            {
                SetOp(args[0]);
            }

            if (args.Length > 1 && int.TryParse(args[1], out int re))
            {
                Console.WriteLine($"Setting end range: {re}");
                SetRange(re);
            }

            Console.WriteLine($"Welcome to MathFlash for {Op}. \n Type 'q' to quit.");

            bool q = false;
            bool repeat = false;

            while (!q)
            {
                if (!repeat)
                {
                    NextQuestion();
                }
                
                DisplayQuestion();

                var a = Console.ReadLine();
                if (a == "q")
                {
                    q = true;
                    continue;
                }
                
                repeat = (!string.IsNullOrEmpty(a))? CheckAnswer(a) : true; 
                
            }

            Console.WriteLine("Bye!");

        }

        private static void SetRange(int end, int start = 2)
        {
            R[0] = start;
            R[1] = end;
        }

        private static void SetOp(string o)
        {
            RandomOp = false;

            switch (o)
            {
                case "add":
                    Op = Operators.Add;
                    break;
                case "sub":
                    Op = Operators.Sub;
                    break;
                case "mul":
                    Op = Operators.Mul;
                    break;
                case "div":
                    Op = Operators.Div;
                    break;
                case "r":
                default:
                    RandomOp = true;
                    break;
            }
        }

        private static void NextQuestion()
        {
            if (RandomOp)
            {
                var tnum = Ra.Next(0, 4);
                // Console.WriteLine($"Debug0: {tnum}");
                Op = (Operators)tnum;
                // Console.WriteLine($"Debug1: {Op}");
            }

            Q[0] = Ra.Next(R[0], R[1]);
            Q[1] = Ra.Next(2, 13);

            if (Op == Operators.Sub)
            {
                Q[0] += Q[1];
            }

            if (Op == Operators.Div)
            {
                // var a = Q[0];
                Q[0] = Q[1] * Q[0];
            }

            //DisplayQuestion();
        }

        internal static void DisplayQuestion()
        {
            Console.WriteLine($"{Q[0]} {OpChars[Op]} {Q[1]} = ");
        }
        
        /// <summary>
        /// Returns true if answer could not be parsed and an opportunity to answer again should be granted.
        /// </summary>
        /// <param name="input">User answer</param>
        /// <returns>true if question should be repeated.</returns>
        private static bool CheckAnswer(string input)
        {
            try
            {
                var tpr = int.TryParse(input, out int a);
                
                if (!tpr)
                {
                    return true;
                }
                
                bool ans;

                switch (Op)
                {
                    case Operators.Add:
                        ans = ((Q[0] + Q[1]) == a);
                        break;
                    case Operators.Mul:
                        ans = ((Q[0] * Q[1]) == a);
                        break;
                    case Operators.Sub:
                        ans = ((Q[0] - Q[1]) == a);
                        break;
                    case Operators.Div:
                        ans = ((Q[0] / Q[1]) == a);
                        break;
                    default:
                        ans = false;
                        break;
                }
                
                DisplayAnswerResult(ans, a);

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return true;

        }

        internal static void DisplayAnswerResult(bool ans, int a)
        {
            if (ans)
            {
                NR++;
                Console.WriteLine($"Correct! {Q[0]} {OpChars[Op]} {Q[1]} = {a}!");
            }
            else
            {
                NW++;
                Console.WriteLine($"Wrong! {Q[0]} {OpChars[Op]} {Q[1]} is not {a}!");
            }

            Console.WriteLine("Right: " + NR + " Wrong: " + NW);
        }

        internal static IReadOnlyDictionary<Operators, char> OpChars { get; } = new Dictionary<Operators, char>()
        {
            { Operators.Add, '+' },
            { Operators.Sub, '-' },
            { Operators.Mul, 'x' },
            { Operators.Div, '÷' },
        };

        internal enum Operators
        {
            Add,
            Sub,
            Mul,
            Div,
        }

    }
}
