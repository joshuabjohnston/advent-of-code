using System.Text;
using org.jjohnston.aoc.days;

namespace org.jjohnston.aoc.year2026;

class PositionalCandidate
{
    private char? Possibility { get; set; } = '?';

    public void Restrict(char c)
    {
        // wildcards don't change the candidate. It can be anything.
        if (c == '?')
        {
            return;
        }
        // So it's not a wild. Are we wild?
        if (this.Possibility.HasValue && this.Possibility.Value == '?')
        {
            this.Possibility = c;
            return;
        }
        // it's not wild. we're not wild. do we match?
        if (this.Possibility.HasValue && this.Possibility.Value == c)
        {
            // matches, we're good
            return;
        }
        else
        {
            // doesn't match. Invalid.
            this.Possibility = null;
        }
    }

    public bool AnyPossible()
    {
        return this.Possibility.HasValue;
    }

    public override string ToString()
    {
        // either a singular flag or all of them.
        if (this.Possibility.HasValue)
        {
            return this.Possibility.Value.ToString();
        }

        return "-";
    }
}

class BarcodeCandidate
{
    private List<PositionalCandidate> BarcodeOfPossibilities { get; set; }

    public BarcodeCandidate(int len)
    {
        this.BarcodeOfPossibilities = new List<PositionalCandidate>(len);
        for (int i = 0; i < len; i++)
        {
            BarcodeOfPossibilities.Add(new PositionalCandidate());
        }
    }

    public void RestrictBasedOnRealBarcode(string bc, int startPos)
    {
        // how far along the barcode should we go? instructions might 'hang off' the end
        int distFromEnd = bc.Length - startPos;
        int travelDist = Math.Min(distFromEnd, this.BarcodeOfPossibilities.Count);
        for (int posOffset = 0; posOffset < travelDist; posOffset++)
        {
            int curPos = startPos + posOffset;

            char thisC = bc[curPos];
            this.BarcodeOfPossibilities[posOffset].Restrict(thisC);
        }
    }

    public bool IsPossible()
    {
        bool bPossible = true;

        foreach (PositionalCandidate pc in this.BarcodeOfPossibilities)
        {
            bPossible &= pc.AnyPossible();
        }

        return bPossible;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        foreach (PositionalCandidate pc in this.BarcodeOfPossibilities)
        {
            sb.Append(pc.ToString());
        }
        return sb.ToString();
    }
}

class Day4 : AbstractDay
{
    public override string Star_1_Impl(string[] inputs, bool debug)
    {
        int answer = 0;


        // put together potential lengths of matches. See if this match violates anything on the string. if it does eliminate it.
        // as soon as we find a match with no violations, that's the minimum length
        foreach (string s in inputs)
        {
            int numInstructions = 0;

            if (debug) Console.Out.WriteLine($"current barcode == {s}");
            for (int len = 1; len <= s.Length; len++)
            {
                BarcodeCandidate bc = new BarcodeCandidate(len);
                // if (debug) Console.Out.WriteLine($"\tchecking len {len}");
                // slide down the input string. We must do three things at once:
                // 1. Check the instructions in the barcode and see if they are valid for this substring
                // 2. If there are any instructions where we used to have a wildcard, limit that instruction
                // 3. Slide the barcode down len to check the next window
                for (int curpos = 0; curpos < s.Length; curpos += len)
                {
                    bc.RestrictBasedOnRealBarcode(s, curpos);
                    // if (debug) Console.Out.WriteLine($"\t\t\tAfter restrict at {curpos} = {bc.ToString()}");
                    if (!bc.IsPossible())
                    {
                        break;
                    }
                }
                bool bLenPossible = bc.IsPossible();
                if (bLenPossible)
                {
                    if (debug) Console.Out.WriteLine($"\t\t{s} is possible in {len} with {bc.ToString()}");
                    numInstructions = len;
                    break;
                }
                else
                {
                    if (debug) Console.Out.WriteLine($"\t\t{s} is not possible in {len} with {bc.ToString()}");
                }
            }

            // if (debug) Console.Out.WriteLine($"{s} in {numInstructions}");
            answer += numInstructions;
        }

        return "answer = " + answer.ToString();
    }

    public override string Star_2_Impl(string[] inputs, bool debug)
    {
        // first build one big string.
        StringBuilder oneGiantBarcodeBuilder = new StringBuilder();
        foreach (string i in inputs)
        {
            oneGiantBarcodeBuilder.Append(i);
        }
        String oneGiantBarcode = oneGiantBarcodeBuilder.ToString();

        int numInstructions = 0;

        if (debug) Console.Out.WriteLine($"current barcode == {oneGiantBarcode}");
        for (int len = 1; len <= oneGiantBarcode.Length; len++)
        {
            BarcodeCandidate bc = new BarcodeCandidate(len);
            // if (debug) Console.Out.WriteLine($"\tchecking len {len}");
            // slide down the input string. We must do three things at once:
            // 1. Check the instructions in the barcode and see if they are valid for this substring
            // 2. If there are any instructions where we used to have a wildcard, limit that instruction
            // 3. Slide the barcode down len to check the next window
            for (int curpos = 0; curpos < oneGiantBarcode.Length; curpos += len)
            {
                bc.RestrictBasedOnRealBarcode(oneGiantBarcode, curpos);
                // if (debug) Console.Out.WriteLine($"\t\t\tAfter restrict at {curpos} = {bc.ToString()}");
                if (!bc.IsPossible())
                {
                    break;
                }
            }
            bool bLenPossible = bc.IsPossible();
            if (bLenPossible)
            {
                if (debug) Console.Out.WriteLine($"\t\tpossible in {len} with {bc.ToString()}");
                numInstructions = len;
                break;
            }
            else
            {
                if (debug) Console.Out.WriteLine($"\t\tnot possible in {len} with {bc.ToString()}");
            }
        }

        // if (debug) Console.Out.WriteLine($"{s} in {numInstructions}");
        return $"answer = {numInstructions}";

    }
}