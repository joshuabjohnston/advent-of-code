using System;
using System.Collections.Generic;

using System.ComponentModel;
using org.jjohnston.aoc.days;

namespace org.jjohnston.aoc.year2026;

public class IDCount
{
    public string ID { get; set; }
    public int Count { get; set; }

    public IDCount(string s)
    {
        this.ID = s;
        this.Count = 1;
    }

    public void Increment()
    {
        this.Count = this.Count + 1;
    }

    public override int GetHashCode()
    {
        return this.ID.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is IDCount)
        {
            IDCount other = (IDCount)obj;
            return (this.ID.Equals(other.ID)) && (this.Count == other.Count);
        }

        return false;
    }

    public override string ToString()
    {
        return "[ " + this.ID + " (" + this.Count + ")]";
    }
}

public class Day1 : AbstractDay
{
    public Day1() : base()
    {
    }

    public override string Star_1_Impl(string[] inputs, bool debug)
    {
        Dictionary<string, IDCount> idCounts = new Dictionary<string, IDCount>();

        foreach (string s in inputs)
        {
            if (idCounts.ContainsKey(s))
            {
                IDCount count = idCounts[s];
                count.Increment();
            }
            else
            {
                idCounts[s] = new IDCount(s);
            }
        }

        PriorityQueue<IDCount, int> maxHeap = new PriorityQueue<IDCount, int>(
            Comparer<int>.Create((a, b) => b.CompareTo(a))
        );
        foreach (string k in idCounts.Keys)
        {
            IDCount idc = idCounts[k];
            maxHeap.Enqueue(idc, idc.Count);
        }

        // three largest
        IDCount one = maxHeap.Dequeue();
        IDCount two = maxHeap.Dequeue();
        IDCount three = maxHeap.Dequeue();

        if (debug)
        {
            System.Console.WriteLine("one -- " + one.ToString());
            System.Console.WriteLine("two -- " + two.ToString());
            System.Console.WriteLine("three -- " + three.ToString());
        }

        int id1 = int.Parse(one.ID);
        int id2 = int.Parse(two.ID);
        int id3 = int.Parse(three.ID);

        return (id1 * id2 * id3).ToString();
    }

    public override string Star_2_Impl(string[] inputs, bool debug)
    {
        Dictionary<string, IDCount> idCounts = new Dictionary<string, IDCount>();

        foreach (string s in inputs)
        {
            if (idCounts.ContainsKey(s))
            {
                IDCount count = idCounts[s];
                count.Increment();
            }
            else
            {
                idCounts[s] = new IDCount(s);
            }
        }

        PriorityQueue<IDCount, int> minHeap = new PriorityQueue<IDCount, int>();
        foreach (string k in idCounts.Keys)
        {
            IDCount idc = idCounts[k];
            minHeap.Enqueue(idc, idc.Count);
        }

        // three largest
        IDCount one = minHeap.Dequeue();
        IDCount two = minHeap.Dequeue();
        IDCount three = minHeap.Dequeue();

        if (debug)
        {
            System.Console.WriteLine("one -- " + one.ToString());
            System.Console.WriteLine("two -- " + two.ToString());
            System.Console.WriteLine("three -- " + three.ToString());
        }

        int id1 = int.Parse(one.ID);
        int id2 = int.Parse(two.ID);
        int id3 = int.Parse(three.ID);

        return (id1 * id2 * id3).ToString();
    }
}