using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp85
{
    internal class Node<T>
    {
        private T value;
        private Node<T> next;

        public Node(T value)
        {
            this.value = value;
            this.next = null;
        }

        //הפעולה בונה ומחזירה חוליה שהערך שלה הוא value והשדה next מקבל ערך ריק null המציין שאין לה חוליה עוקבת
        public Node(T value, Node<T> next)
        {
            this.value = value;
            this.next = next;
        }

        //הפעולה מחזירה את הערך של החוליה הנוכחית
        public T GetValue()
        {
            return this.value;
        }

        //הפעולה מחזירה את החוליה העוקבת של החוליה הנוכחית
        public Node<T> GetNext()
        {
            return this.next;
        }

        //הפעולה מחזירה true אם יש לחוליה הנוכחית יש חוליה עוקבת או false אחרת 
        public bool HasNext()
        {
            return this.next != null;
        }

        //הפעולה קובעת את ערך החוליה הנוכחית להיות value
        public void SetValue(T value)
        {
            this.value = value;
        }

        //הפעולה קובעת את החוליה העוקבת של החוליה הנוכחית להיות next
        public void SetNext(Node<T> next)
        {
            this.next = next;
        }

        //הפעולה מחזירה מחרוזת המתארת את החוליה הנוכחית (והחוליות הבאות אחריה)
        public override string ToString()
        {
            return value.ToString();
        }
    }
}
