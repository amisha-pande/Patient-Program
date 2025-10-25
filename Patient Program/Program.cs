// Name: Amisha Pande
// Student ID: 0772083
using System;

public class Program
{
    // Main program to run the ER simulation and all test cases.
    public static void Main()
    {
        ProcedureStack procedures = new ProcedureStack();
        PatientQueue patients = new PatientQueue();
        int treatedCount = 0;
        int waitCount = 0;

        // Prepare procedure stack with mixed critical levels (reversed for stack order)
        int[] criticalLevels = { 8, 5, 10, 6, 9, 3, 7, 2, 4, 1 };
        for (int i = 9; i >= 0; i--)
        {
            procedures.Push(1000 + i + 1, $"Procedure {i + 1}", criticalLevels[i]);
        }

        // Enqueue 10 patients with details
        patients.Enqueue(new Patient(2001, "John", 28, "Chest pain"));
        patients.Enqueue(new Patient(2002, "Sarah", 34, "High fever"));
        patients.Enqueue(new Patient(2003, "Ahmed", 22, "Shortness of breath"));
        patients.Enqueue(new Patient(2004, "Emily", 40, "Severe headache"));
        patients.Enqueue(new Patient(2005, "David", 31, "Abdominal pain"));
        patients.Enqueue(new Patient(2006, "Priya", 25, "Dizziness"));
        patients.Enqueue(new Patient(2007, "Carlos", 37, "Chest pain"));
        patients.Enqueue(new Patient(2008, "Mei", 30, "Nausea & vomiting"));
        patients.Enqueue(new Patient(2009, "Fatima", 29, "Muscle cramps"));
        patients.Enqueue(new Patient(2010, "Jake", 26, "Blurred vision"));

        patients.PrintQueue();
        procedures.PrintStack();

        // Process each patient
        while (!patients.IsEmpty())
        {
            Patient currentPatient = patients.Dequeue();

            // Keep removing low-critical procedures until we find a critical one
            while (!procedures.IsEmpty() && procedures.Peek().CriticalLevel < 7)
            {
                procedures.Pop();
            }

            if (!procedures.IsEmpty())
            {
                ProcedureNode assignedProcedure = procedures.Pop();
                Console.WriteLine($"\nPatient {currentPatient.Name} (ID {currentPatient.ID}, Age {currentPatient.Age}) Symptoms: {currentPatient.Symptoms} — treated with {assignedProcedure.Description} (Critical Level {assignedProcedure.CriticalLevel})");
                treatedCount++;
            }
            else
            {
                Console.WriteLine($"\nPatient {currentPatient.Name} (ID {currentPatient.ID}, Age {currentPatient.Age}) Symptoms: {currentPatient.Symptoms} — asked to wait. No critical procedure available.");
                waitCount++;
            }
        }

        Console.WriteLine($"\nSummary: {treatedCount} patients treated, {waitCount} patients asked to wait."); 

        Console.WriteLine();
        Console.WriteLine("Test Cases:");

        // Testing ProcedureStack 
        ProcedureStack testStack = new ProcedureStack();

        Console.WriteLine("Initial stack empty? " + testStack.IsEmpty()); // Expect: true

        testStack.Push(1, "Test Procedure 1", 9);
        testStack.Push(2, "Test Procedure 2", 6);
        testStack.Push(3, "Test Procedure 3", 8);

        Console.WriteLine("Stack length after 3 pushes: " + testStack.GetLength()); // Expect: 3

        Console.WriteLine("Top of stack (peek): " + testStack.Peek().Description); // Expect: Test Procedure 3

        ProcedureNode popped = testStack.Pop();
        Console.WriteLine("Popped: " + popped.Description); // Expect: Test Procedure 3

        Console.WriteLine("New top after pop: " + testStack.Peek().Description); // Expect: Test Procedure 2

        Console.WriteLine("Stack length after pop: " + testStack.GetLength()); // Expect: 2

        Console.WriteLine("Is stack empty? " + testStack.IsEmpty()); // Expect: false
        testStack.Pop();
        testStack.Pop();

        Console.WriteLine("Is stack empty after popping all? " + testStack.IsEmpty()); // Expect: true

        Console.WriteLine();

        // Testing PatientQueue Methods
        PatientQueue testQueue = new PatientQueue(2); // Small initial size to test resize

        Console.WriteLine("Initial queue empty? " + testQueue.IsEmpty()); // Expect: True

        testQueue.Enqueue(new Patient(1, "Alice", 30, "Cough"));
        testQueue.Enqueue(new Patient(2, "Bob", 25, "Fever"));

        Console.WriteLine("Queue length after 2 enqueues: " + testQueue.GetLength()); // Expect: 2

        Console.WriteLine("Front of queue (peek): " + testQueue.Peek().Name); // Expect: Alice

        // Trigger resize by adding more than initial capacity
        testQueue.Enqueue(new Patient(3, "Charlie", 28, "Headache"));

        Console.WriteLine("Queue length after 3 enqueues (with resize): " + testQueue.GetLength()); // Expect: 3

        Patient dequeued = testQueue.Dequeue();
        Console.WriteLine("Dequeued: " + dequeued.Name); // Expect: Alice

        Console.WriteLine("New front after dequeue: " + testQueue.Peek().Name); // Expect: Bob

        Console.WriteLine("Queue length after dequeue: " + testQueue.GetLength()); // Expect: 2

        Console.WriteLine("Is queue empty? " + testQueue.IsEmpty()); // Expect: False

        testQueue.Dequeue();
        testQueue.Dequeue();

        Console.WriteLine("Is queue empty after dequeuing all? " + testQueue.IsEmpty()); // Expect: True

        Console.WriteLine();

        // Testing No Critical Procedures
        ProcedureStack noCriticalStack = new ProcedureStack();
        PatientQueue smallPatientQueue = new PatientQueue();

        int[] lowCriticalLevels = {2, 3, 4, 5, 1}; // all <7

        // Push low critical procedures
        for (int i = lowCriticalLevels.Length -1; i >=0; i--)
        {
            noCriticalStack.Push(3000 + i +1, $"LowProc{i +1}", lowCriticalLevels[i]);
        }

        // Add a few patients
        smallPatientQueue.Enqueue(new Patient(2001, "John", 28, "Chest pain"));
        smallPatientQueue.Enqueue(new Patient(2002, "Sarah", 34, "High fever"));
        smallPatientQueue.Enqueue(new Patient(2003, "Ahmed", 22, "Shortness of breath"));

        // Run the simulation
        while (!smallPatientQueue.IsEmpty())
        {
            Patient currentPatient = smallPatientQueue.Dequeue();

            // Skip low-critical procedures (but they’re all low)
            while (!noCriticalStack.IsEmpty() && noCriticalStack.Peek().CriticalLevel <7)
            {
                noCriticalStack.Pop();
            }

            if (!noCriticalStack.IsEmpty())
            {
                ProcedureNode assignedProcedure = noCriticalStack.Pop();
                Console.WriteLine($"Patient {currentPatient.Name} (ID {currentPatient.ID}, Age {currentPatient.Age}) Symptoms: {currentPatient.Symptoms} — treated with {assignedProcedure.Description} (Critical Level {assignedProcedure.CriticalLevel})");
            }
            else
            {
                Console.WriteLine($"Patient {currentPatient.Name} (ID {currentPatient.ID}, Age {currentPatient.Age}) Symptoms: {currentPatient.Symptoms} — asked to wait. No critical procedure available.");
            }
        }

        Console.WriteLine();
        
        // Testing for patients being treated with procedures
        ProcedureStack assignProcStack = new ProcedureStack();
        PatientQueue assignPatientQueue = new PatientQueue();

        // Add 3 critical procedures
        assignProcStack.Push(6001, "Procedure1", 9);
        assignProcStack.Push(6002, "Procedure2", 8);
        assignProcStack.Push(6003, "Procedure3", 10);

        // Add 3 patients
        assignPatientQueue.Enqueue(new Patient(2001, "John", 28, "Chest pain"));
        assignPatientQueue.Enqueue(new Patient(2002, "Sarah", 34, "High fever"));
        assignPatientQueue.Enqueue(new Patient(2003, "Ahmed", 22, "Shortness of breath"));

        // Run simulation: all should be treated
        while (!assignPatientQueue.IsEmpty())
        {
            Patient currentPatient = assignPatientQueue.Dequeue();

            // Skip non-critical (none here, but included for safety)
            while (!assignProcStack.IsEmpty() && assignProcStack.Peek().CriticalLevel < 7)
            {
                assignProcStack.Pop();
            }

            if (!assignProcStack.IsEmpty())
            {
                ProcedureNode assignedProcedure = assignProcStack.Pop();
                Console.WriteLine($"Patient {currentPatient.Name} (ID {currentPatient.ID}, Age {currentPatient.Age}) Symptoms: {currentPatient.Symptoms} — treated with {assignedProcedure.Description} (Critical Level {assignedProcedure.CriticalLevel})");
            }
            else
            {
                Console.WriteLine($"Patient {currentPatient.Name} (ID {currentPatient.ID}, Age {currentPatient.Age}) Symptoms: {currentPatient.Symptoms} — asked to wait. No critical procedure available.");
            }
        }

        Console.WriteLine();

        // Testing dequeue from empty queue
        PatientQueue emptyQueueTest = new PatientQueue();

        var dequeuedPatient = emptyQueueTest.Dequeue();

        if (dequeuedPatient == null)
        {
            Console.WriteLine("Dequeue returned null as expected (queue was empty).");
        }
        else
        {
            Console.WriteLine("Unexpected result: dequeued a patient when queue was empty!");
        }

        Console.WriteLine();

        // Testing pop from empty stack 
        ProcedureStack emptyStackTest = new ProcedureStack();

        var poppedProcedure = emptyStackTest.Pop();

        if (poppedProcedure == null)
        {
            Console.WriteLine("Pop returned null as expected (stack was empty).");
        }
        else
        {
            Console.WriteLine("Unexpected result: popped a procedure when stack was empty!");
        }

        Console.WriteLine();
    }
}
