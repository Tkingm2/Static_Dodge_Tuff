using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Dodge_Tuff
{
    static class Calculate
    {

        public static float result = 0.0f; 

        static Calculate()  // initializes the results of values 
        {
            result = 0.0f; // sets results
        }

        //Integers

        public static int Add(int x, int y)//adds two Ints together 
        {
            return x + y; //returns total value
        }

        public static int Sub(int x, int y)//subtract two Ints together 
        {
            return x - y;//returns total value
        }

        public static int Mult(int x, int y)//multiplys two Ints together 
        {
            return x * y;//returns total value
        }

        public static int Div(int x, int y)//divides two Ints together 
        {
            return x / y;//returns total value
        }

        //Floater

        public static float Add(float x, float y)//adds two Floats together 
        {
            return x + y;//returns total value
        }

        public static float Sub(float x, float y)//subtract two Floats together 
        {
            return x - y;//returns total value
        }

        public static float Mult(float x, float y)//multiplys two Ints together
        {
            return x * y;//returns total value
        }

        public static float Div(float x, float y)//divides two Ints together
        {
            return x / y;//returns total value
        }

    }
}
