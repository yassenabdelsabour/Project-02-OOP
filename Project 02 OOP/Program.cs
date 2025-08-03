using System.Drawing;
using System.Net.NetworkInformation;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project_02_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Assignment 2 OOP");
            #region 01
            //1.Define a struct "Person" with properties "Name" and "Age".
            //Create an array of three "Person" objects and populate it with data.
            //Then, write a C# program to display the details of all the persons in the array.
            Person[] person = new Person[3];
            person[0] = new Person("Yassen", 32);
            person[1] = new Person("Ali", 25);
            person[2] = new Person("Sara", 28);
            foreach (var Person in person) // foreach loop to iterate through the array
            {
                Console.WriteLine($"Name: {Person.Name}, Age: {Person.Age}");
            }

            #endregion

            #region 02
            //2.Create a struct called "Point" to represent a 2D point with properties "X" and   "Y".
            //Write a C# program that takes two points as input from the user and calculates the distance between them.
            Point p1 = new Point(3, 4);
            Point p2 = new Point(7, 1);
            double distance = Point.CalculateDistance(p1, p2);
            Console.WriteLine($"calculates the distance between them : {distance} "  );

            #endregion

            #region 03
            //3.Create a struct called "Person" with properties "Name" and "Age".
            //Write a C# program that takes details of 3 persons as input from the user and
            //displays the name and age of the oldest person.
           // ParsonOldAge[] persons = new ParsonOldAge[3];
           // Console.WriteLine("Enter details for 3 persons:");
           //for (int i = 0; i < persons.Length; i++)
           // {
           //     Console.WriteLine($"Enter details for person {i + 1}:");
           //     Console.Write("Name: ");
           //     string name = Console.ReadLine();
           //     Console.Write("Age: ");
           //     int age = int.Parse(Console.ReadLine());
           //     persons[i] = new ParsonOldAge(name, age);
           // }
           // ParsonOldAge oldestPerson = ParsonOldAge.GetOldestPerson(persons);
           // Console.WriteLine($"The oldest person is: {oldestPerson.Name}, Age: {oldestPerson.Age}");


           #endregion

            #region 04
            //4. Create a struct named Rectangle that represents a rectangle with the following fields:
            //width(type: double)
            //height(type: double)
            Rectangle rectangle = new Rectangle(5.5, 10.6);
            Console.WriteLine($"Rectangle Area: {rectangle.CalculateArea()}"); // Calculate and display the area of the rectangle
            Console.WriteLine($"Rectangle Perimeter: {rectangle.CalculatePerimeter()}"); // Calculate and display the perimeter of the rectangle
            #endregion
            #region
            //Implement encapsulation by making the fields private and provide public propertiesaccess and modify these values.
            //Ensure the following conditions are met:
            //The width and height should not be negative. If a negative value is provided,
            //the setter should not update the field and should instead print an error message.
            //Implement a public read-only property Area that calculates and returns the area of the rectangle(Area = width * height).

            Console.WriteLine($"After trying to set negative values:");
            rectangle.Width = -5; //Width must be a positive value. and print default value (5.5)
            rectangle.Height =10; 
            Console.WriteLine($"width : {rectangle.Width}");
            Console.WriteLine($"height : {rectangle.Height}");
            Console.WriteLine($"Area : {rectangle.Area}");

            


            #endregion

        }
    }
}
