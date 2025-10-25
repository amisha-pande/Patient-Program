// Name: Amisha Pande
// Student ID: 0772083
using System;
// Represents a circular array-based patient queue for managing waiting patients.
// Supports both bounded and unbounded (auto-resizing) modes.
public class PatientQueue
{
    private Patient[] queue;
    private int front, rear, size, capacity;
    private int maxLength;

    // Constructor: Initializes the patient queue.
    public PatientQueue(int initialSize = 10, int maxLength = -1)
    {
        queue = new Patient[initialSize];
        front = 0;
        rear = -1;
        size = 0;
        capacity = initialSize;
        this.maxLength = maxLength;
    }

    // Adds a patient to the end of the queue.
    public void Enqueue(Patient patient)
    {
        if (size == capacity)
        {
            if (maxLength == -1) Resize();
            else throw new InvalidOperationException("Queue is full.");
        }
        rear = (rear + 1) % capacity;
        queue[rear] = patient;
        size++;
    }

    // Removes and returns the front patient from the queue. Returns null if the queue is empty.
    public Patient Dequeue()
    {
        if (IsEmpty()) return null;
        Patient patient = queue[front];
        front = (front + 1) % capacity;
        size--;
        return patient;
    }

    // Returns the front patient without removing. Returns null if the queue is empty.
    public Patient Peek() => IsEmpty() ? null : queue[front];

    // Checks if the queue is empty.
    public bool IsEmpty() => size == 0;

    // Returns the current number of patients in the queue.
    public int GetLength() => size;

    // Prints all patients in the queue in order.
    public void PrintQueue()
    {
        Console.WriteLine("\nPatient List:");
        for (int i = 0; i < size; i++)
        {
            int index = (front + i) % capacity;
            Patient p = queue[index];
            Console.WriteLine($"ID: {p.ID}, Name: {p.Name}, Age: {p.Age}, Symptoms: {p.Symptoms}");
        }
    }

    // Doubles the capacity of the queue array. Is called only if maxLength is -1 (unbounded mode).
    private void Resize()
    {
        int newCapacity = capacity * 2;
        Patient[] newQueue = new Patient[newCapacity];
        for (int i = 0; i < size; i++)
            newQueue[i] = queue[(front + i) % capacity];

        queue = newQueue;
        capacity = newCapacity;
        front = 0;
        rear = size - 1;
    }
}