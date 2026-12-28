using System.Runtime.InteropServices;
using System.Text;
using org.jjohnston.aoc.days;

namespace org.jjohnston.aoc.year2026;

abstract class FancyMicrowaveButton
{
    public int PushButton(int display, bool debug = false)
    {
        int newDisplay = PushButtonImpl(display);
        if (debug) Console.Out.WriteLine($"{display} + {this.ToString()} = {newDisplay}");
        return newDisplay;
    }

    protected abstract int PushButtonImpl(int display);
}

class NumericButton : FancyMicrowaveButton
{
    public int Numeral;
    public NumericButton(int n)
    {
        this.Numeral = n;
    }

    protected override int PushButtonImpl(int display)
    {
        return (display * 10) + Numeral;
    }

    public override string ToString()
    {
        return $"[{Numeral}]";
    }
}

class DivideButton : FancyMicrowaveButton
{
    public int Divisor { get; set; } = 1;
    public DivideButton(int n)
    {
        this.Divisor = n;
    }
    protected override int PushButtonImpl(int display)
    {
        return (int)(display / this.Divisor);
    }

    public override string ToString()
    {
        return $"[/{Divisor}]";
    }
}

class MultiplyButton : FancyMicrowaveButton
{
    public int Multiplier { get; set; } = 1;
    public MultiplyButton(int n)
    {
        this.Multiplier = n;
    }
    protected override int PushButtonImpl(int display)
    {
        return (int)(display * this.Multiplier);
    }

    public override string ToString()
    {
        return $"[*{Multiplier}]";
    }
}

class BackspaceButton : FancyMicrowaveButton
{
    protected override int PushButtonImpl(int display)
    {
        return (int)(display / 10);
    }

    public override string ToString()
    {
        return "[bksp]";
    }
}

class ReplaceButton : FancyMicrowaveButton
{
    public int A;
    public char A_Char
    {
        get
        {
            return (char)(this.A + '0');
        }
    }

    public int B;
    public char B_Char
    {
        get
        {
            return (char)(this.B + '0');
        }
    }

    public ReplaceButton(int a, int b)
    {
        this.A = a;
        this.B = b;
    }

    protected override int PushButtonImpl(int display)
    {
        return int.Parse(display.ToString().Replace(A_Char, B_Char));
    }

    public override string ToString()
    {
        return $"[{A}->{B}]";
    }
}

class OctalButton : FancyMicrowaveButton
{
    protected override int PushButtonImpl(int display)
    {
        string octalString = Convert.ToString(display, 8);
        return int.Parse(octalString);
    }

    public override string ToString()
    {
        return "[oct]";
    }
}

class FancyMicrowave
{
    public int Display { get; set; } = 0;

    public void ResetDisplay()
    {
        this.Display = 0;
    }

    public List<FancyMicrowaveButton> Buttons = new List<FancyMicrowaveButton>();

    public int NumButtons { get { return this.Buttons.Count; } }

    public void AddButton(string buttonText)
    {
        if ("[oct]".Equals(buttonText))
        {
            // octal button
            OctalButton ob = new OctalButton();
            this.Buttons.Add(ob);
        }
        else if (buttonText.Contains("->"))
        {
            // replace button
            // [A->B]
            int a = buttonText[1] - '0';
            int b = buttonText[4] - '0';
            ReplaceButton rb = new ReplaceButton(a, b);
            this.Buttons.Add(rb);

        }
        else if ("[bksp]".Equals(buttonText))
        {
            // backspace button
            BackspaceButton bb = new BackspaceButton();
            this.Buttons.Add(bb);
        }
        else if (buttonText.StartsWith("[*"))
        {
            // multiply button
            // [*A]
            MultiplyButton mb = new MultiplyButton(buttonText[2] - '0');
            this.Buttons.Add(mb);
        }
        else if (buttonText.StartsWith("[/"))
        {
            // divide button
            // [/A]
            DivideButton db = new DivideButton(buttonText[2] - '0');
            this.Buttons.Add(db);
        }
        else
        {
            // numeric button
            // [A]
            NumericButton nb = new NumericButton(buttonText[1] - '0');
            this.Buttons.Add(nb);
        }
    }

    public void PushButton(int idx, bool debug = false)
    {
        this.Display = this.Buttons[idx].PushButton(this.Display, debug);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        foreach (FancyMicrowaveButton fmb in this.Buttons)
        {
            sb.Append(fmb.ToString()).Append(" ");
        }
        sb.Append("\n\tDisplay = ").Append(this.Display);
        return sb.ToString();
    }
}

class Day5 : AbstractDay
{
    public override string Star_1_Impl(string[] inputs, bool debug)
    {
        int answer = 0;

        string[] buttonTokens = inputs[0].Split(" ");

        FancyMicrowave fm = new FancyMicrowave();
        foreach (string bt in buttonTokens)
        {
            fm.AddButton(bt);
        }

        if (debug) Console.Out.WriteLine(fm.ToString());

        // find out all the numbers we can make with up to 3 button presses
        Dictionary<int, int> listOfDisplayNumbers = new Dictionary<int, int>();

        for (int b1 = 0; b1 < fm.NumButtons; b1++)
        {
            int dispBeforeButton1 = fm.Display;

            fm.PushButton(b1);

            int dispAfterButton = fm.Display;
            if (!listOfDisplayNumbers.ContainsKey(dispAfterButton))
            {
                listOfDisplayNumbers.Add(dispAfterButton, dispAfterButton);
            }

            for (int b2 = 0; b2 < fm.NumButtons; b2++)
            {
                int dispBeforeButton2 = fm.Display;

                fm.PushButton(b2);

                int dispAfterButton2 = fm.Display;
                if (!listOfDisplayNumbers.ContainsKey(dispAfterButton2))
                {
                    listOfDisplayNumbers.Add(dispAfterButton2, dispAfterButton2);
                }

                for (int b3 = 0; b3 < fm.NumButtons; b3++)
                {
                    int dispBeforeButton3 = fm.Display;

                    fm.PushButton(b3);

                    int dispAfterButton3 = fm.Display;
                    if (!listOfDisplayNumbers.ContainsKey(dispAfterButton3))
                    {
                        listOfDisplayNumbers.Add(dispAfterButton3, dispAfterButton3);
                    }

                    fm.Display = dispBeforeButton3;
                }

                fm.Display = dispBeforeButton2;
            }

            fm.Display = dispBeforeButton1;
        }

        foreach (int key in listOfDisplayNumbers.Keys)
        {
            answer += key;
            if (debug) Console.Out.WriteLine($"{key}");
        }

        return $"answer = {answer}";
    }

    public override string Star_2_Impl(string[] inputs, bool debug)
    {
        int answer = 0;

        string[] buttonTokens = inputs[0].Split(" ");

        FancyMicrowave fm = new FancyMicrowave();
        foreach (string bt in buttonTokens)
        {
            fm.AddButton(bt);
        }

        if (debug) Console.Out.WriteLine(fm.ToString());

        // find out all the numbers we can make with up to 3 button presses
        HashSet<int> listOfDisplayNumbers = new HashSet<int>();

        RecursivelyPushButtons(fm, listOfDisplayNumbers);

        foreach (int i in listOfDisplayNumbers)
        {
            answer += i;
        }

        return $"answer = {answer}";
    }

    public void RecursivelyPushButtons(FancyMicrowave fm, HashSet<int> setOfPossibleNumbers)
    {
        // push all the buttons at this "level" of the recursion tree.
        // if the result is too big a number, do not continue. That branch of the tree is pruned

        for (int b = 0; b < fm.NumButtons; b++)
        {
            int dispBefore = fm.Display;

            fm.PushButton(b);

            int dispAfter = fm.Display;
            if (dispAfter > 9999)
            {
                // abort
            }
            else
            {
                if (!setOfPossibleNumbers.Contains(dispAfter))
                {
                    setOfPossibleNumbers.Add(dispAfter);
                    // recursion!
                    RecursivelyPushButtons(fm, setOfPossibleNumbers);
                }
                // if it already contains this number, we have already been at this point, and don't need to continue. 
            }

            fm.Display = dispBefore;
        }
    }
}