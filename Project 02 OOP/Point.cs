using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_02_OOP
{
    internal struct Point
    {
        #region
        public int X { get; set; }
        public int Y { get; set; }
        // Constructor to initialize the Point
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
        // Method to display the point
      public static Double CalculateDistance(Point p1, Point p2)
        {
            // Calculate the distance using the distance formula
            return Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
        }
        #endregion
    }
}
