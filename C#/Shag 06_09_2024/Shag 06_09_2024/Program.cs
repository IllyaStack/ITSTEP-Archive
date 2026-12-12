using System;
using System.Collections;
using System.Collections.Generic;

public class Point : IComparable<Point>
{
    private double x;
    private double y;

    public Point(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    public double X
    {
        get { return x; }
        set { x = value; }
    }

    public double Y
    {
        get { return y; }
        set { y = value; }
    }

    public double LengthOrigin()
    {
        return Math.Sqrt(x * x + y * y);
    }

    public void Print()
    {
        Console.WriteLine($"Point ({x}, {y}), Distance from origin: {LengthOrigin():F2}");
    }

    public int CompareTo(Point other)
    {
        if (other == null) return 1;

        return this.LengthOrigin().CompareTo(other.LengthOrigin());
    }
}
public class ArrayPoints : IEnumerable<Point>
{
    private List<Point> points;

    public ArrayPoints(List<Point> points)
    {
        this.points = points;
    }

    public void SortByLengthOrigin()
    {
        points.Sort();
        points.Reverse(); 
    }

    public void Print()
    {
        foreach (var point in points)
            point.Print();
    }

    public IEnumerator<Point> GetEnumerator()
    {
        return points.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class Program
{
    public static void Main()
    {
        List<Point> pointList = new List<Point>()
        {
            new Point(1, 2),
            new Point(3, 4),
            new Point(0, 0),
            new Point(5, 6),
            new Point(2, 1)
        };

        ArrayPoints arrayPoints = new ArrayPoints(pointList);

        Console.WriteLine("Unsorted points:");
        arrayPoints.Print();

        arrayPoints.SortByLengthOrigin();

        Console.WriteLine("\nSorted points by distance from origin (descending):");
        arrayPoints.Print();
    }
}
