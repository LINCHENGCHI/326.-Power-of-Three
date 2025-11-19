using System;

namespace _326._Power_of_Three
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
public class Solution {
    public bool IsPowerOfThree(int n) {
        if (n <= 0)
        {
            return false;
        }
        do
        {
            if (n % 3 != 0)
            {
                break;
            }
            n /= 3;
        }
        while (n % 3 == 0);

        return n == 1;
    }
}

            */

            /*
            public class Solution {
    public bool IsPowerOfThree(int n) {
        if(n <= 0)
        {
            return false;
        }

        while( n % 3 == 0)
        {
            n = n / 3;
        }
        
        if( n == 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
            */
        }
    }
}
