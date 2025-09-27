namespace dataStructClassLib;

public class Stack
{
    private int[] elements = new int[] { };

    public void Push(int item)
    {
        int[] newArr = new int[elements.Length + 1];
        Array.Copy(elements, newArr, elements.Length);
        newArr[elements.Length] = item;
        elements = newArr;
    }

    public int Pop()
    {
        if (elements.Length == 0)
            throw new InvalidOperationException("Stack is empty");
        int item = elements[elements.Length - 1];
        int[] newArr = new int[elements.Length - 1];
        Array.Copy(elements, newArr, elements.Length - 1);
        elements = newArr;
        return item;
    }

    public int Peek()
    {
        if (elements.Length == 0)
            throw new InvalidOperationException("Stack is empty");
        return elements[elements.Length - 1];
    }

    public void Traverse()
    {
        for (int i = elements.Length - 1; i >= 0; i--)
            Console.WriteLine(elements[i]);
    }
}
