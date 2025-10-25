// Name: Amisha Pande
// Student ID: 0772083
using System;

// Represents a stack of procedures using a linked list implementation.
public class ProcedureStack
{
    private ProcedureNode top;
    //Pushes a new procedure to the top of the stack.
    public void Push(int id, string desc, int level)
    {
        ProcedureNode newNode = new ProcedureNode(id, desc, level);
        newNode.Next = top;
        top = newNode;
    }

    //Pops and returns the top procedure from the stack. Returns null if stack is empty.
    public ProcedureNode Pop()
    {
        if (IsEmpty()) return null;
        ProcedureNode popped = top;
        top = top.Next;
        return popped;
    }

    // Returns the top procedure without removing it.  Returns null if stack is empty.
    public ProcedureNode Peek() => top;

    // Checks if the stack is empty.
    public bool IsEmpty() => top == null;

    // Counts and returns the number of procedures in the stack.
    public int GetLength()
    {
        int count = 0;
        ProcedureNode current = top;
        while (current != null)
        {
            count++;
            current = current.Next;
        }
        return count;
    }

    // Prints all procedures in the stack from top to bottom.
    public void PrintStack()
    {
        ProcedureNode current = top;
        Console.WriteLine("Procedure Stack:");
        while (current != null)
        {
            Console.WriteLine($"ID: {current.ID}, Desc: {current.Description}, Critical: {current.CriticalLevel}");
            current = current.Next;
        }
    }
}