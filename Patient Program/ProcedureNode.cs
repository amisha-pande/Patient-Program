// Name: Amisha Pande
// Student ID: 0772083
using System;
// Represents a single procedure node in the ProcedureStack (linked list).
// Stores procedure details and a reference to the next node.
public class ProcedureNode
{
    public int ID;
    public string Description;
    public int CriticalLevel;
    public ProcedureNode Next;

    public ProcedureNode(int id, string desc, int level)
    {
        ID = id;
        Description = desc;
        CriticalLevel = level;
        Next = null;
    }
}