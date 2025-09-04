using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threadsmulti
{
    class myclass
    {
        internal void Method1()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(Thread.CurrentThread.Name + " " + i);
                if (i == 5)
                {
                    Console.WriteLine(Thread.CurrentThread.Name + "is going to abort");
                    Thread.CurrentThread.Abort();
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            ThreadStart tstart = new ThreadStart(obj.Method1);
            Thread thr1=new Thread(tstart);
            thr1.Name = "Ganesh";
            thr1.Start();
            Thread thr2 = new Thread(tstart);
            thr2.Name = "Ramesh";
            thr2.Start();

               
           
        }
    }
}
