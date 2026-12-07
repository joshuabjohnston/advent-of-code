
using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;
using System.Transactions;
using jjohnston_extensions;
using org.jjohnston.aoc.days;

namespace org.jjohnston.aoc.year2026;

class Day3 : AbstractDay
{
    public override string Star_1_Impl(string[] inputs, bool debug)
    {
        int answer = 0;

        char[][] forestMap = inputs.ToCharMatrix();

        int mapH = inputs.Length;
        int mapW = inputs[0].Length;

        for (int r = 0; r < inputs.Length - 1; r++)
        {
            for (int c = 0; c < inputs[0].Length - 1; c++)
            {
                // is there a square here of any size?
                int maxSquareSize = Math.Min(mapH, mapW); // not all squares can fit in the room we have left

                for (int ss = 1; ss <= maxSquareSize; ss++)
                {
                    if (CountSquareHereOfSize(forestMap, r, c, ss) > 0)
                    {
                        answer++;
                    }
                }
            }
        }

        return "num squares = " + answer;
    }

    public int CountSquareHereOfSize(char[][] map, int r, int c, int sz, bool withRotation = false, bool debug = false)
    {
        int numSquares = 0;

        if (map[r][c] == '.') return 0;

        int mapR = map.Length;
        int mapC = map[0].Length;

        bool gridAligned = false;

        if (r + sz < mapR && c + sz < mapC)
        {
            gridAligned = map[r][c] == '#'
                && map[r][c + sz] == '#'
                && map[r + sz][c] == '#'
                && map[r + sz][c + sz] == '#';
        }

        if (gridAligned)
        {
            ++numSquares;
        }

        if (withRotation)
        {
            if (sz > 1)
            {
                for (int rotInR = 1; rotInR < sz; rotInR++)
                {
                    int rotInC = sz - rotInR;

                    int r2 = r + rotInR;
                    int c2 = c + rotInC;

                    int r3 = r2 + rotInC;
                    int c3 = c2 - rotInR;

                    int r4 = r3 - rotInR;
                    int c4 = c3 - rotInC;

                    if (r2 < mapR && r2 >= 0 && r3 < mapR && r3 >= 0 && r4 < mapR && r4 >= 0
                        && c2 < mapC && c2 >= 0 && c3 < mapC && c3 >= 0 && c4 < mapC && c4 >= 0)
                    {
                        bool rotated = map[r][c] == '#'
                                && map[r2][c2] == '#'
                                && map[r3][c3] == '#'
                                && map[r4][c4] == '#';
                        if (rotated)
                        {
                            ++numSquares;
                        }
                    }
                }
            }
        }

        return numSquares;
    }

    public override string Star_2_Impl(string[] inputs, bool debug)
    {
        int answer = 0;

        char[][] forestMap = inputs.ToCharMatrix();

        int mapH = inputs.Length;
        int mapW = inputs[0].Length;

        for (int r = 0; r < inputs.Length - 1; r++)
        {
            for (int c = 0; c < inputs[0].Length - 1; c++)
            {
                if (forestMap[r][c] == '.')
                {
                    continue;
                }

                // is there a square here of any size?
                int maxSquareSize = 2 * Math.Min(mapH, mapW); // not all squares can fit in the room we have left

                for (int ss = 1; ss <= maxSquareSize; ss++)
                {
                    int sqHere = CountSquareHereOfSize(forestMap, r, c, ss, true);
                    answer += sqHere;
                }
            }
        }

        return "num squares = " + answer;
    }
}