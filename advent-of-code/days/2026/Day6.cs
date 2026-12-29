using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Linq.Expressions;
using System.Security.Cryptography;
using org.jjohnston.aoc.days;

namespace org.jjohnston.aoc.year2026;

public class GridNode
{
    public int ID { get; private set; }

    public Dictionary<int, GridNode> Connections { get; private set; } = new Dictionary<int, GridNode>();

    public GridNode(int id)
    {
        this.ID = id;
    }

    public int NumConnections
    {
        get
        {
            return this.Connections.Keys.Count;
        }
    }

    public void EnsureConnected(GridNode other)
    {
        if (!this.Connections.ContainsKey(other.ID))
        {
            this.Connections.Add(other.ID, other);
        }
    }

    public bool IsCorner()
    {
        return this.NumConnections == 2;
    }

    public bool IsBorder()
    {
        return this.NumConnections == 3;
    }

    public bool IsInterior()
    {
        return this.NumConnections == 4;
    }

    public override bool Equals(object? obj)
    {
        GridNode? other = obj as GridNode;
        if (other != null)
        {
            return other.ID == this.ID;
        }

        return false;
    }

    public override string ToString()
    {
        return this.ID.ToString();
    }

    public bool HasConnection(GridNode other)
    {
        foreach (GridNode con in this.Connections.Values)
        {
            if (con.Equals(other))
            {
                return true;
            }
        }

        return false;
    }

    public List<GridNode> ConnectionsInCommon(GridNode other)
    {
        List<GridNode> cons = new List<GridNode>();
        foreach (GridNode connectedToThis in this.Connections.Values)
        {
            if (connectedToThis.HasConnection(other))
            {
                cons.Add(connectedToThis);
            }
        }

        return cons;
    }
}

public class Grid
{
    public Dictionary<int, GridNode> Nodes { get; } = new Dictionary<int, GridNode>();
    public Dictionary<int, GridNode> Corners { get; private set; } = new Dictionary<int, GridNode>();
    public GridNode? OriginCorner { get; private set; }

    public void EnsureConnection(int n1, int n2)
    {
        GridNode? node1 = null;
        GridNode? node2 = null;

        if (!Nodes.ContainsKey(n1))
        {
            node1 = new GridNode(n1);
            this.Nodes.Add(n1, node1);
        }
        else
        {
            node1 = this.Nodes[n1];
        }

        if (!Nodes.ContainsKey(n2))
        {
            node2 = new GridNode(n2);
            this.Nodes.Add(n2, node2);
        }
        else
        {
            node2 = this.Nodes[n2];
        }

        node1.EnsureConnected(node2);
        node2.EnsureConnected(node1);
    }

    public void MarkCorners()
    {
        this.Corners.Clear();
        this.OriginCorner = null;

        foreach (GridNode gn in this.Nodes.Values)
        {
            if (gn.NumConnections == 2)
            {
                this.Corners.Add(gn.ID, gn);
                if (this.OriginCorner == null
                    || gn.ID < this.OriginCorner.ID)
                {
                    this.OriginCorner = gn;
                }
            }
        }
    }

    public enum WalkMode
    {
        Lesser, Greater
    }

    public List<GridNode> WalkEdgeFromOrigin(WalkMode mode, bool debug = false)
    {
        List<GridNode> steps = new List<GridNode>();
        if (this.OriginCorner != null)
        {
            GridNode curNode = this.OriginCorner;
            if (debug) Console.Out.WriteLine($"Start at {curNode}");
            steps.Add(curNode);

            bool bFinished = false;

            while (!bFinished)
            {
                GridNode? nextBorder = null;

                // there will only ever be 1 border piece, connected to this one, that we have not already traversed.
                // If we get to another corner, we are done.
                foreach (GridNode connectedNode in curNode.Connections.Values)
                {
                    // if this node is already on our path, ignore it.
                    if (steps.Contains(connectedNode))
                    {
                        // ignore
                        if (debug) Console.Out.WriteLine($"Ignore {connectedNode}");
                    }
                    // else if it is a corner, we're done
                    else if (connectedNode.IsCorner())
                    {
                        steps.Add(connectedNode);
                        bFinished = true;
                        break;
                    }
                    // else if it's a border, step along it
                    else if (connectedNode.IsBorder())
                    {
                        if (nextBorder == null)
                        {
                            nextBorder = connectedNode;
                        }
                        else
                        {
                            if (mode == WalkMode.Lesser)
                            {
                                if (connectedNode.ID < nextBorder.ID)
                                {
                                    nextBorder = connectedNode;
                                }
                            }
                            else if (mode == WalkMode.Greater)
                            {
                                if (connectedNode.ID > nextBorder.ID)
                                {
                                    nextBorder = connectedNode;
                                }
                            }
                        }
                    }
                    else
                    {
                        // interior or something else weird.
                    }
                }

                if (nextBorder != null)
                {
                    curNode = nextBorder;
                    steps.Add(nextBorder);
                }
            }
        }

        return steps;
    }

    public GridNode[][] ConstructGrid(bool debug = false)
    {
        List<GridNode> minorPath = this.WalkEdgeFromOrigin(Grid.WalkMode.Lesser);
        int gridWidth = minorPath.Count;
        if (debug)
        {
            foreach (GridNode p in minorPath)
            {
                Console.Out.Write($"{p.ID} -> ");
            }
            Console.Out.WriteLine($"  :: width = {gridWidth}");
        }


        List<GridNode> majorPath = this.WalkEdgeFromOrigin(Grid.WalkMode.Greater);
        int gridHeight = majorPath.Count;
        if (debug)
        {
            foreach (GridNode p in majorPath)
            {
                Console.Out.Write($"{p.ID} -> ");
            }
            Console.Out.WriteLine($"  :: height = {gridHeight}");
        }

        GridNode[][] gridMatrix = new GridNode[majorPath.Count][];
        for (int r = 0; r < gridMatrix.Length; r++)
        {
            gridMatrix[r] = new GridNode[minorPath.Count];
        }

        for (int c = 0; c < gridMatrix[0].Length; c++)
        {
            gridMatrix[0][c] = majorPath[c];
        }
        for (int r = 1; r < gridMatrix.Length; r++)
        {
            gridMatrix[r][0] = minorPath[r];
        }

        // go down the first column
        for (int d = 1; d < (gridMatrix.Length * 2); d++)
        {
            // march across diagonal, up and to the right
            int curC = 1;
            int curR = d;
            if (d >= gridMatrix.Length)
            {
                curR = gridMatrix.Length - 1;
                int diff = d - curR;
                curC += diff;
            }

            if (curR > gridMatrix.Length || curC > gridMatrix[0].Length) break;

            if (debug) Console.Out.WriteLine($"step {d} starts at {curR}, {curC}");

            while (curR > 0 && curC < gridMatrix[0].Length)
            {
                // node to left, node to above. I am the node they both connect to in common.
                GridNode left = gridMatrix[curR][curC - 1];
                GridNode above = gridMatrix[curR - 1][curC];
                List<GridNode> connNodes = left.ConnectionsInCommon(above);
                if (connNodes.Count == 1)
                {
                    gridMatrix[curR][curC] = connNodes[0];
                }
                else if (connNodes.Count == 2)
                {
                    // There's 2. This one, and if it exists, 1 up and 1 left;
                    // if the first element is ==  up and left, it's the second element. 
                    if (gridMatrix[curR - 1][curC - 1].Equals(connNodes[0]))
                    {
                        gridMatrix[curR][curC] = connNodes[1];
                    }
                    // else it's the first element
                    else
                    {
                        gridMatrix[curR][curC] = connNodes[0];
                    }
                }
                else
                {
                    throw new NullReferenceException($"no common link between {left} and {above}, maybe also > 2, there are {connNodes.Count}");
                }

                curC++;
                curR--;
            }
        }

        return gridMatrix;
    }
}

public class Day6 : AbstractDay
{
    public override string Star_1_Impl(string[] inputs, bool debug)
    {
        int idInMiddle = 0;

        Grid theGrid = new Grid();

        foreach (string s in inputs)
        {
            string[] tokensOnDash = s.Split("-");
            int mainID = int.Parse(tokensOnDash[0]);

            string[] connectedIDs = tokensOnDash[1].Split(",");
            foreach (string otherID in connectedIDs)
            {
                int oID = int.Parse(otherID);
                theGrid.EnsureConnection(mainID, oID);
            }
        }

        theGrid.MarkCorners();

        if (debug)
        {
            Console.Out.WriteLine("Corners are: ");
            foreach (GridNode corner in theGrid.Corners.Values)
            {
                Console.Out.WriteLine($"\t{corner.ID}");
            }
            Console.Out.WriteLine($"\tOrigin == {theGrid.OriginCorner.ID}");
        }

        GridNode[][] gridMatrix = theGrid.ConstructGrid(debug);
        if (debug) PrintGrid(gridMatrix);
        idInMiddle = gridMatrix[gridMatrix.Length / 2][gridMatrix[0].Length / 2].ID;

        PrintCoordsOfPointsWeCareAbout(gridMatrix);

        /**
        |
        |    2 (29,59)
        |
        |                       3 (56, 35)
        |               1 (47, 30) == at (4,13)
        |
        |
        ---------------------------------------
        **/

        return $"id in the middle is {idInMiddle}";
    }

    public void PrintCoordsOfPointsWeCareAbout(GridNode[][] gridMatrix)
    {
        for (int r = 0; r < gridMatrix.Length; r++)
        {
            for (int c = 0; c < gridMatrix.Length; c++)
            {
                GridNode gn = gridMatrix[r][c];
                if (gn.ID == 1 || gn.ID == 2 || gn.ID == 3 || gn.ID == 2026)
                {
                    Console.Out.WriteLine($"{gn.ID} is at ({r},{c})");
                }
            }
        }
    }

    public void PrintGrid(GridNode[][] gridMatrix)
    {
        for (int r = 0; r < gridMatrix.Length; r++)
        {
            for (int c = 0; c < gridMatrix[0].Length; c++)
            {
                Console.Out.Write($"{(c > 0 ? " - " : "")}{gridMatrix[r][c]}");
            }
            Console.Out.WriteLine();
        }
    }

    public override string Star_2_Impl(string[] inputs, bool debug)
    {
        throw new NotImplementedException();
    }
}