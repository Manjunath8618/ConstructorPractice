using System;

namespace ConstructorPractice
{
    class Demo
    {
        public static int count = 0;
        public Demo()
        {
            Console.WriteLine("Constuctor invoked");
            count++;
        }

        static void Main(string[] args)
        {
            Demo d = new Demo();
            Demo d1 = new Demo();
            Console.WriteLine(count);
        }
    }
}
