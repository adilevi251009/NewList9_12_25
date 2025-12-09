using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp85
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node<int> lst = CreateList();
            PrintList(lst);
            Console.WriteLine("=============================================");
            int sum = GetSumList(lst);
            int count = GetCountList(lst);
            int avg = sum / count;
        }

        public static Node<int> CreateList()
        {
            Node<int> first = new Node<int>(8);
            Node<int> last = first;
            for (int i = 0; i < 3; i++)
            {
                last.SetNext(new Node<int>(i));
                last = last.GetNext();
            }
            return first;
        }

        public static void PrintList(Node<int> lst)
        {
            while (lst != null)
            {
                Console.WriteLine(lst);
                lst = lst.GetNext();
            }
        }

        public static Node<int> GetZogiList(Node<int> lst)
        {
            Node <int> First = null;
            Node<int> last=First;
            while (lst!=null)
            {
                if (lst.GetValue() % 2 == 0)
                {
                    if (First == null)
                    {
                        First = new Node<int>(lst.GetValue());
                        last = First;
                    }
                    else
                    {
                        last.SetNext(new Node<int>(lst.GetValue()));
                        last = last.GetNext();
                    }

                }
                return First;

            }
        }

        public static int GetSumList(Node<int> lst)
        {
            int sum = 0;
            while (lst != null)
            {
                sum = sum + lst.GetValue();
                lst = lst.GetNext();
            }
            return sum;
        }

        public static int GetCountList(Node<int> lst)
        {
            int count = 0;
            while (lst != null)
            {
                count++;
                lst = lst.GetNext();
            }
            return count;
        }

        public static int GetLastList(Node<int> lst, int num)
        {
            Node<int> last = null;
            while (lst != null)
            {
                if (lst.GetValue() == num)
                    last = lst;
                lst = lst.GetNext();
            }
            return last.GetValue();
        }

        public static int GetMaxList(Node<int> lst)
        {
            int max = 0;
            while (lst != null)
            {
                if(lst.GetValue()>max)
                    max=lst.GetValue();
                lst = lst.GetNext();
            }
            return max;
        }
    }
}
