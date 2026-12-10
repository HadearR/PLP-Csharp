using System;
using System.Collections.Generic;
using System.Globalization;

//Create an object (a simple Person or Date object is fine)
class Person
{
    //Give the object class attributes (aka instance variables)
    public string Name;
    public int Age;
    public Person()
    {
        Name = "Bob";
        Age = 25;
    }
    //Give the object methods
    public override string ToString()
    {
        return Name + " (" + Age + " years old)";
    }
}
//Create an object that inherits from the first object (e.g., Student or Appointment) with some attributes and functions of its own
class Student : Person
{
    public string major = "Biology";
    public void ChangeMajor(string newMajor)
    {
        major = newMajor;
    }

    public override string ToString()
    {
        return Name + " (" + Age + " years old), major: " + major;
    }    
}

//Test how to instantiate both types of objects, call their functions, and modify their variables.
class Program
{
    static void Main(string[] args)
    {
        Person p = new Person();
        Console.WriteLine(p.ToString());
        p.Name = "John";
        p.Age = 30;
        Console.WriteLine(p.ToString());


        Student s = new Student();
        Console.WriteLine(s.ToString());
        s.Name = "George";
        s.Age = 20;
        s.ChangeMajor("Computer Science");
        Console.WriteLine(s.ToString());
    }
}
