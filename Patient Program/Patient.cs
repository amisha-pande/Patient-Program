//You are tasked with building a hospital emergency room simulation system using two fundamental data structures in C#:
//Stack (for emergency procedures)
//Queue (for patients waiting for treatment)
//The goal is to simulate real-time triage decision-making where patients are matched with procedures based on criticality.

using System;
// Represents a patient waiting in the queue for treatment.
// Stores patient details such as ID, name, age, and symptoms.
public class Patient
{
    public int ID;
    public string Name;
    public int Age;
    public string Symptoms;

    public Patient(int id, string name, int age, string symptoms)
    {
        ID = id;
        Name = name;
        Age = age;
        Symptoms = symptoms;
    }
} 