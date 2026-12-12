using System;
using System.Collections.Generic;

public class QueueRing<T>
{
    private List<T> Q;
    private int maxCount;
    public QueueRing(int maxCount)
    {
        this.maxCount = maxCount;
        Q = new List<T>(maxCount);
    }

    public void Clear()
    {
        Q.Clear();
    }

    public bool IsEmpty()
    {
        return Q.Count == 0;
    }

    public void Move()
    {
        if (Q.Count > 0)
        {
            T firstElement = Q[0];
            Q.RemoveAt(0);
            Q.Add(firstElement);
        }
        else
            Console.WriteLine("Queue is empty, cannot move element.");
    }

    public void Add(T item)
    {
        if (Q.Count < maxCount)
            Q.Add(item);
        else
            Console.WriteLine("Queue is full, cannot add new element.");
    }
    public T Pop()
    {
        if (Q.Count > 0)
        {
            T firstElement = Q[0];
            Q.RemoveAt(0);
            return firstElement;
        }
        else
            throw new InvalidOperationException("Queue is empty, cannot pop element.");
    }

    // Method to print the queue
    public void Print(string msg)
    {
        Console.WriteLine(msg);
        Console.WriteLine("Queue contents:");
        foreach (T item in Q)
            Console.WriteLine(item);
    }
}

public class Program
{
    public static void Main()
    {
        QueueRing<int> queue = new QueueRing<int>(5);

        queue.Add(1);
        queue.Add(2);
        queue.Add(3);

        queue.Print("Initial Queue:");

        queue.Move();
        queue.Print("After Move:");

        int popped = queue.Pop();
        Console.WriteLine($"Popped element: {popped}");

        queue.Print("Final Queue:");

        queue.Clear();
        queue.Print("Queue after Clear:");
    }
}
