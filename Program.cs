using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAD_14
{
    internal class Program
    {
        static void Main()
        {
            MyArrayDeque<int> dq = new MyArrayDeque<int>();
            dq.addFirst(2);
            dq.addLast(5);
            dq.addFirst(1);   // теперь 1, 2, 5
            Console.WriteLine("Первый: " + dq.getFirst());
            Console.WriteLine("Последний: " + dq.getLast());
            Console.WriteLine("pollFirst: " + dq.pollFirst()); // 1
            Console.WriteLine("pollLast: " + dq.pollLast());   // 5
            dq.addLast(10);
            dq.addLast(20);
            Console.WriteLine("Размер: " + dq.sizeOf());
            Console.WriteLine("Содержимое:");
            foreach (var x in dq.toArray())
                Console.Write(x + " ");
        } 
        public class MyArrayDeque<T>
        {
            private T[] elements;
            private int head;
            private int tail;
            private int size;
            public MyArrayDeque() :this(16)  { }
            public MyArrayDeque(int capacity)
            {
                if (capacity < 1) capacity = 1;
                elements = new T[capacity];
                head = 0;
                tail = 0;
                size = 0;
            }
            public MyArrayDeque(T[] a) : this(a.Length)
            {
                foreach (var x in a) addLast(x);
            }
            private void EnsureCapacity()
            {
                if (size < elements.Length) return;
                int cap = elements.Length * 2;
                T[] newArr = new T[cap];
                for (int i = 0; i < size; i++)
                    newArr[i] = elements[(head + i) % elements.Length];
                elements = newArr;
                head = 0;
                tail = size;
            }
            private int Mod(int x) => (x + elements.Length) % elements.Length;
            public int sizeOf() => size;
            public void add(T e) => addLast(e);
            public void addLast(T obj)
            {
                EnsureCapacity();
                elements[tail] = obj;
                tail = Mod(tail + 1);
                size++;
            }
            public void addFirst(T obj)
            {
                EnsureCapacity();
                head = Mod(head - 1);
                elements[head] = obj;
                size++;
            }
            public void addAll(T[] a)
            {
                foreach (var x in a) addLast(x);
            }
            public void clear()
            {
                head = 0;
                tail = 0;
                size = 0;
            }
            public bool contains(object o)
            {
                for (int i = 0; i < size; i++)
                {
                    if (Equals(elements[(head + i) % elements.Length], o))
                        return true;
                }
                return false;
            }
            public bool containsAll(T[] a)
            {
                foreach (var x in a)
                    if (!contains(x)) return false;
                return true;
            }
            public bool isEmpty() => size == 0;
            public bool remove(object o)
            {
                for (int i = 0; i < size; i++)
                {
                    int idx = (head + i) % elements.Length;

                    if (Equals(elements[idx], o))
                    {
                        RemoveAt(i);
                        return true;
                    }
                }
                return false;
            }
            private void RemoveAt(int i)
            {
                for (int j = i; j < size - 1; j++)
                {
                    int from = (head + j + 1) % elements.Length;
                    int to = (head + j) % elements.Length;
                    elements[to] = elements[from];
                }
                tail = Mod(tail - 1);
                size--;
            }
            public void removeAll(T[] a)
            {
                foreach (var x in a) remove(x);
            }
            public void retainAll(T[] a)
            {
               List<T> set = new List<T>(a);

                for (int i = 0; i < size;)
                {
                    int idx = (head + i) % elements.Length;
                    if (!set.Contains(elements[idx]))
                        RemoveAt(i);
                    else
                        i++;
                }
            }
            public object[] toArray()
            {
                object[] arr = new object[size];
                for (int i = 0; i < size; i++)
                    arr[i] = elements[(head + i) % elements.Length];
                return arr;
            }
            public T[] toArray(T[] a)
            {
                if (a == null || a.Length < size)
                    a = new T[size]; 
                for (int i = 0; i < size; i++)
                    a[i] = elements[(head + i) % elements.Length];
                return a;
            }
            public T element()
            {
                if (isEmpty()) throw new Exception("Deque empty");
                return elements[head];
            }
            public bool offer(T obj)
            {
                addLast(obj);
                return true;
            }
            public T peek() => isEmpty() ? default : elements[head];
            public T poll()
            {
                if (isEmpty()) return default;
                T val = elements[head];
                head = Mod(head + 1);
                size--;
                return val;
            }
            public T getFirst() => element();
            public T getLast()
            {
                if (isEmpty()) throw new Exception("Deque empty");
                return elements[Mod(tail - 1)];
            }
            public bool offerFirst(T obj) { addFirst(obj); return true; }
            public bool offerLast(T obj) { addLast(obj); return true; }
            public T pop() => pollFirst();
            public void push(T obj) => addFirst(obj);
            public T peekFirst() => peek();
            public T peekLast() =>isEmpty() ? default : elements[Mod(tail - 1)];
            public T pollFirst() => poll();
            public T pollLast()
            {
                if (isEmpty()) return default;
                tail = Mod(tail - 1);
                size--;
                return elements[tail];
            }
            public T removeLast() => pollLast();
            public T removeFirst() => pollFirst();
            public bool removeLastOccurrence(object obj)
            {
                for (int i = size - 1; i >= 0; i--)
                {
                    int idx = (head + i) % elements.Length;
                    if (Equals(elements[idx], obj))
                    {
                        RemoveAt(i);
                        return true;
                    }
                }
                return false;
            }
            public bool removeFirstOccurrence(object obj)
            {
                return remove(obj);
            }
        }
    }
}
