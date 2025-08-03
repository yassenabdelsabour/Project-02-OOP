using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_02_OOP
{
    internal class Rectangle
    {

        #region 04  indexer
        public double width;
        public double height;
        public Rectangle( double width, double height)
        {

            this.width = width;
            this.height = height;
        }
        public double CalculateArea()
        {
            return width * height;
        }
        public double CalculatePerimeter()
        {
            return 2 * (width + height);
        }

        #endregion

        #region
        public double _width;
        public double _height;
        public double _area;
        public double Width
        {
            get { return width; }
            set
            {
                if (value >= 0)
                
                    width = value;
                
                else
                
                    Console.WriteLine("Width must be a positive value.");
                

            }
        }
        public double Height
        {
            get { return height; }
            set
            {
                if (value >= 0)
                
                    height = value;
                
                else
                
                    Console.WriteLine("Height must be a positive value.");
                
            }

        }
        public double Area
        {
            get { return width * height; }

        }



        #endregion

        
    }




}
