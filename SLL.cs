using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Assignment_3_skeleton;


namespace Assignment_3_skeleton
{
    public class SLL : LinkedListADT

    {
        private Node head;
        private int size;

        public void Append(object data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }

            size++;
        }


        public void Clear()
        {
            head = null;
            size = 0;
        }

        public bool Contains(object data)
        {
            return IndexOf(data) != -1;
        }


        public void Delete(int index)
        {
            if (index < 0 || index >= size)
                throw new IndexOutOfRangeException();

            if (index == 0)
            {
                head = head.Next;
            }
            else
            {
                Node current = head;
                for (int i = 0; i < index - 1; i++)
                {
                    current = current.Next;
                }

                current.Next = current.Next.Next;
            }

            size--;
        }


        public int IndexOf(object data)
        {
            Node current = head;
            int index = 0;

            while (current != null)
            {
                if (current.Data.Equals(data))
                    return index;

                current = current.Next;
                index++;
            }

            return -1;
        }


        public void Insert(object data, int index)
        {
            if (index < 0 || index > size)
                throw new IndexOutOfRangeException();

            Node newNode = new Node(data);

            if (index == 0)
            {
                newNode.Next = head;
                head = newNode;
            }
            else
            {
                Node current = head;
                for (int i = 0; i < index - 1; i++)
                {
                    current = current.Next;
                }

                newNode.Next = current.Next;
                current.Next = newNode;
            }

            size++;
        }


        public bool IsEmpty()
        {
            return head == null;
        }


        public void Prepend(object data)
        {
            Node newNode = new Node(data);
            newNode.Next = head;
            head = newNode;
            size++;
        }


        public void Replace(object data, int index)
        {
            if (index < 0 || index >= size)
                throw new IndexOutOfRangeException();

            Node current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }

            current.Data = data;
        }


        public object Retrieve(int index)
        {
            if (index < 0 || index >= size)
                throw new IndexOutOfRangeException();

            Node current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }

            return current.Data;
        }


        public int Size()
        {
            return size;
        }

    }
}
