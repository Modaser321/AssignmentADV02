using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Math.EC.Rfc7748;
using System.Collections.Generic;

namespace AssignmentADV02
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //string[] input = Console.ReadLine().Split();
            //int n = int.Parse(input[0]);
            //int q = int.Parse(input[1]);


            //string[] arrInput = Console.ReadLine().Split();
            //int[] arr = new int[n];
            //for (int i = 0; i < n; i++)
            //    arr[i] = int.Parse(arrInput[i]);


            //for (int i = 0; i < q; i++)
            //{
            //    int x = int.Parse(Console.ReadLine());
            //    int count = 0;

            //    for (int j = 0; j < n; j++)
            //    {
            //        if (arr[j] > x)
            //            count++;
            //    }

            //    Console.WriteLine(count);
            //}
            #endregion

            #region Question 2
            //int N = int.Parse(Console.ReadLine());
            //string[] input = Console.ReadLine().Split();

            //int[] arr = new int[N];
            //for (int i = 0; i < N; i++)
            //    arr[i] = int.Parse(input[i]);

            //bool Palindrome = true;

            //for (int i = 0; i < N / 2; i++)
            //{
            //    if (arr[i] != arr[N - 1 - i])
            //    {
            //        Palindrome = false;                  
            //    }
            //}

            //if (Palindrome)
            //    Console.WriteLine("YES :)");
            //else
            //    Console.WriteLine("NO :(");
            #endregion

            #region Question 3
            //    Queue<int> queue = new Queue<int>();
            //    queue.Enqueue(1);

            //    queue.Enqueue(2);

            //    queue.Enqueue(3);

            //    queue.Enqueue(4);

            //    queue.Enqueue(5);

            //    Console.WriteLine("Original Queue: " + string.Join(", ", queue));

            //    ReverseQueue(queue);

            //    Console.WriteLine("Reversed Queue: " + string.Join(", ", queue));


            //}

            //static void ReverseQueue<T>(Queue<T> queue)
            //{
            //    Stack<T> stack = new Stack<T>();


            //    while (queue.Count > 0)
            //    {
            //        stack.Push(queue.Dequeue());
            //    }
            //    while (stack.Count > 0)
            //    {
            //        queue.Enqueue(stack.Pop());
            //    }
            //}
            #endregion

            #region Question 4

            //    string input = Console.ReadLine();

            //    if (IsBalanced(input))
            //    {
            //        Console.WriteLine("Balanced :)");
            //    }
            //    else
            //    {
            //        Console.WriteLine("NOT Balanced :(");
            //    }


            //}

            //static bool IsBalanced(string expression)
            //{
            //    Stack<char> stack = new Stack<char>();
            //    foreach (char C in expression)
            //    {
            //        if (C == '(' || C == '{' || C == '[')
            //        {
            //            stack.Push(C);
            //        }
            //        else if (C == ')' || C == '}' || C == ']')
            //        {
            //            if (stack.Count == 0)
            //                return false;

            //            char top = stack.Pop();

            //            if ((C == ')' && top != '(') ||
            //                (C == '}' && top != '{') ||
            //                (C == ']' && top != '['))
            //            {
            //                return false;
            //            }
            //        }
            //    }
            //    return stack.Count == 0;
            //}
            #endregion

            #region Question 5
            //    int[] arr = { 1, 2, 3, 4, 5, 1, 2, 3 };
            //    int[] Array = RemoveDuplicat(arr);
            //    Console.WriteLine("Array after removing duplicates: " + string.Join(", ", Array));

            //}
            //static int[] RemoveDuplicat(int[] arr)
            //{
            //    HashSet<int> set = new HashSet<int>(arr);
            //    int[] result = new int[set.Count];
            //    set.CopyTo(result);
            //    return result;
            //}
            #endregion

            #region Question 6
            //   ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };


            //    RemoveOddNum(list);

            //    Console.WriteLine("List after removing odd numbers: " + string.Join(", ", list.ToArray()));


            //}

            //static void RemoveOddNum(ArrayList list)
            //{
            //    for (int i = list.Count - 1; i >= 0; i--) 
            //    {
            //        int num = (int)list[i];
            //        if (num % 2 != 0)
            //        {
            //            list.RemoveAt(i);
            //        }
            //    }
            //}
            #endregion

            #region Question 7

            //Queue<Object> queue = new Queue<object>();

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //Console.WriteLine("Queue contents:");
            //foreach (var i in queue)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion

            #region Question 8
            //    Stack<int> stack = PushNumbers(10, 20, 30, 40, 50);

            //    Console.WriteLine("Enter target number :");

            //    int target = int.Parse(Console.ReadLine());

            //    showStack(stack, target);



            //}

            //static Stack<int> PushNumbers(params int[] numbers)
            //{
            //    Stack<int> stack = new Stack<int>();
            //    foreach (int num in numbers)
            //    {
            //        stack.Push(num);
            //    }
            //    return stack;
            //}

            //static void showStack(Stack<int> stack,int terget)
            //{
            //   int count = 0;
            //    bool found = false;

            //    foreach (int Number in stack)
            //    {
            //        count++;
            //        if (Number == terget)
            //        {
            //            found = true;
            //            break;
            //        }
            //    }
            //    if (found)
            //    {
            //        Console.WriteLine($"The number {terget} is found at position {count} from the top of the stack.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"The number {terget} is not found in the stack.");
            //    }
            //}
            #endregion

            #region Question 9


            //    int[] Array01 = { 1, 2, 3, 4, 4 };

            //    int[] Array02 = { 10, 4, 4 };

            //    List<int> intersection = ArrayIntersection(Array01, Array02);


            //    Console.WriteLine("Intersection of the two arrays: " + string.Join(", ", intersection));


            //}

            //static List<int> ArrayIntersection(int[] Array01, int[] Array02)
            //{
            //    List<int> result = new List<int>();
            //    Dictionary<int, int> frequency = new Dictionary<int, int>();


            //    foreach (int num in Array01)
            //    {
            //        if (frequency.ContainsKey(num))
            //            frequency[num]++;
            //        else
            //            frequency[num] = 1;
            //    }

            //    foreach (int num in Array02)
            //    {
            //        if (frequency.ContainsKey(num) && frequency[num] > 0)
            //        {
            //            result.Add(num);
            //            frequency[num]--;
            //        }
            //    }

            //    return result;
            //}
            #endregion

            #region Question 10

            #endregion

            #region Question 11
            //    Queue<int> q = new Queue<int>();
            //    q.Enqueue(1);

            //    q.Enqueue(2);

            //    q.Enqueue(3);

            //    q.Enqueue(4);

            //    q.Enqueue(5);

            //    ReverseFirstK(q, 3);

            //    Console.WriteLine("[" + string.Join(", ", q) + "]");

            //}
            //static void ReverseFirstK<T>(Queue<T> queue, int k)
            //{
            //    if (k <= 0 || k > queue.Count) return;

            //    Stack<T> stack = new Stack<T>();

            //    for (int i = 0; i < k; i++)
            //        stack.Push(queue.Dequeue());


            //    while (stack.Count > 0)
            //        queue.Enqueue(stack.Pop());


            //    int size = queue.Count;
            //    for (int i = 0; i < size - k; i++)
            //        queue.Enqueue(queue.Dequeue());
            //}
            #endregion
        }
    }
}