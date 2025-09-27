namespace dataStructClassLib;

public class Queue
{
    private int[] elements = new int[]{};

    public void Enqueue(int item)
    {
        int[] newArr = new int[elements.Length + 1];
        Array.Copy(elements, newArr, elements.Length);
        newArr[elements.Length] = item;
        elements = newArr;
    }

    public int Dequeue()
    {
        if (elements.Length == 0)
            throw new InvalidOperationException("Queue is empty");
        int item = elements[0];
        int[] newArr = new int[elements.Length - 1];
        Array.Copy(elements[1..], newArr, elements.Length - 1);
        elements = newArr;
        return item;
    }

    public int Peek()
    {
        if (elements.Length == 0)
            throw new InvalidOperationException("Queue is empty");
        return elements[0];
    }

    public void Traverse()
    {
        foreach (var item in elements)
            Console.WriteLine(item);
    }
}