

using System.Net.Security;
using System.Reflection.Metadata;
using org.jjohnston.aoc.days;

namespace org.jjohnston.aoc.year2026;


public enum Waypoints
{
    R = 1, O, Y, G, B, V
}

public class Robot
{

    public static readonly int NumWaypoints = 6;

    public Waypoints CurPos { get; set; } = Waypoints.R;

    public int DistTravelled { get; set; } = 0;

    public Robot()
    {
    }

    public void MoveTo(char wp)
    {
        Waypoints nextWp = Waypoints.R;
        switch (wp)
        {
            case 'r': nextWp = Waypoints.R; break;
            case 'o': nextWp = Waypoints.O; break;
            case 'y': nextWp = Waypoints.Y; break;
            case 'g': nextWp = Waypoints.G; break;
            case 'b': nextWp = Waypoints.B; break;
            case 'v': nextWp = Waypoints.V; break;
        }

        if (nextWp > CurPos)
        {
            this.DistTravelled += (nextWp - CurPos);
        }
        else if (nextWp == CurPos)
        {
            this.DistTravelled += NumWaypoints;
        }
        else // next < curPos, so it wrapped to the next group of waypoints
        {
            this.DistTravelled += (NumWaypoints - (int)this.CurPos);
            this.DistTravelled += (int)nextWp;
        }

        this.CurPos = nextWp;
    }

    public void SeriesOfMoves(string moves)
    {
        foreach (char c in moves)
        {
            this.MoveTo(c);
        }
    }

}

public class Day2 : AbstractDay
{
    public override string Star_1_Impl(string[] inputs, bool debug)
    {
        Robot r = new Robot();
        r.SeriesOfMoves(inputs[0]);
        return "dist traveled = " + r.DistTravelled;
    }

    public override string Star_2_Impl(string[] inputs, bool debug)
    {
        int numR = 0;
        int numO = 0;
        int numY = 0;
        int numG = 0;
        int numB = 0;
        int numV = 0;

        foreach (char c in inputs[0])
        {
            switch (c)
            {
                case 'r': ++numR; break;
                case 'o': ++numO; break;
                case 'y': ++numY; break;
                case 'g': ++numG; break;
                case 'b': ++numB; break;
                case 'v': ++numV; break;
            }
        }

        int totalDist = 0;

        // start on a red
        Waypoints curPos = Waypoints.R;
        do
        {
            // depending on where we are, do the next farthest step
            if (curPos == Waypoints.R)
            {
                if (debug) Console.Out.WriteLine(numR + " more r's");
                // R is the next farthest. Are there any? If so do them all at 6 steps away.
                totalDist += 6 * numR;
                numR = 0;

                // now, find the next highest letter, if > 0, that is the farthest away.
                // V is farthest, then B, then G, then Y, then O
                if (numV > 0)
                {
                    totalDist += 5;
                    numV--;
                    curPos = Waypoints.V;
                }
                else if (numB > 0)
                {
                    totalDist += 4;
                    numB--;
                    curPos = Waypoints.B;
                }
                else if (numG > 0)
                {
                    totalDist += 3;
                    numG--;
                    curPos = Waypoints.G;
                }
                else if (numY > 0)
                {
                    totalDist += 2;
                    numY--;
                    curPos = Waypoints.Y;
                }
                else if (numO > 0)
                {
                    totalDist += 1;
                    numO--;
                    curPos = Waypoints.O;
                }

                // WE STARTED AT R, WE JUST DID R, THERE WILL NEVER BE ANY MORE R's
            }
            else if (curPos == Waypoints.V)
            {
                if (debug) Console.Out.WriteLine(numV + " more v's");
                totalDist += 6 * numV;
                numV = 0;

                if (numB > 0)
                {
                    totalDist += 5;
                    numB--;
                    curPos = Waypoints.B;
                }
                else if (numG > 0)
                {
                    totalDist += 4;
                    numG--;
                    curPos = Waypoints.G;
                }
                else if (numY > 0)
                {
                    totalDist += 3;
                    numY--;
                    curPos = Waypoints.Y;
                }
                else if (numO > 0)
                {
                    totalDist += 2;
                    numO--;
                    curPos = Waypoints.O;
                }
            }
            else if (curPos == Waypoints.B)
            {
                if (debug) Console.Out.WriteLine(numB + " more b's");
                totalDist += 6 * numB;
                numB = 0;

                if (numG > 0)
                {
                    totalDist += 5;
                    numG--;
                    curPos = Waypoints.G;
                }
                else if (numY > 0)
                {
                    totalDist += 4;
                    numY--;
                    curPos = Waypoints.Y;
                }
                else if (numO > 0)
                {
                    totalDist += 3;
                    numO--;
                    curPos = Waypoints.O;
                }
            }
            else if (curPos == Waypoints.G)
            {
                totalDist += 6 * numG;
                numG = 0;

                if (numY > 0)
                {
                    totalDist += 5;
                    numY--;
                    curPos = Waypoints.Y;
                }
                else if (numO > 0)
                {
                    totalDist += 4;
                    numO--;
                    curPos = Waypoints.O;
                }
            }
            else if (curPos == Waypoints.Y)
            {
                totalDist += 6 * numY;
                numY = 0;

                if (numO > 0)
                {
                    totalDist += 5;
                    numO--;
                    curPos = Waypoints.O;
                }
            }
            else if (curPos == Waypoints.O)
            {
                totalDist += 6 * numO;
                numO = 0;
            }
        } while (numR + numO + numY + numG + numB + numV > 0);

        return totalDist.ToString();
    }
}