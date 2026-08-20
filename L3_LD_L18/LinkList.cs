using System;
using System.Collections;
using System.Collections.Generic;

namespace L3_LD_L18
{
    public class LinkList<T> : IEnumerable<T> where T : IComparable<T>, IEquatable<T>
    {
        /// <summary>
        /// Internal node class representing one element in the list
        /// </summary>
        private class Node
        {
            public T Data;
            public Node Next;

            /// <summary>
            /// Creates a new node
            /// </summary>
            /// <param name="data">Value to store</param>
            /// <param name="next">Reference to next node</param>
            public Node(T data, Node next)
            {
                Data = data;
                Next = next;
            }
        }

        private Node head;

        /// <summary>
        /// Initializes an empty linked list
        /// </summary>
        public LinkList()
        {
            head = null;
        }

        /// <summary>
        /// Adds a new element to the end of the list
        /// </summary>
        /// <param name="data">Value to add</param>
        public void Append(T data)
        {
            if (head == null)
            {
                head = new Node(data, null);
                return;
            }

            Node current = head;
            while (current.Next != null)
                current = current.Next;

            current.Next = new Node(data, null);
        }

        /// <summary>
        /// Checks if the list contains a specific value
        /// </summary>
        /// <param name="data">Value to search</param>
        /// <returns>True if found, otherwise false</returns>
        public bool Contains(T data)
        {
            foreach (T item in this)
            {
                if (item.Equals(data))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Sorts the list using selection sort algorithm
        /// </summary>
        public void Sort()
        {
            for (Node d1 = head; d1 != null; d1 = d1.Next)
            {
                Node min = d1;

                for (Node d2 = d1.Next; d2 != null; d2 = d2.Next)
                {
                    if (d2.Data.CompareTo(min.Data) < 0)
                        min = d2;
                }

                T temp = d1.Data;
                d1.Data = min.Data;
                min.Data = temp;
            }
        }

        /// <summary>
        /// Returns an enumerator to iterate through the list
        /// </summary>
        /// <returns>Enumerator of elements</returns>
        public IEnumerator<T> GetEnumerator()
        {
            Node current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        /// <summary>
        /// Enumerator implementation
        /// </summary>
        /// <returns>Enumerator</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}