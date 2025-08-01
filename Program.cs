using System;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        //Q1
        int[] arr = { 11, 5, 3 };
        int[] queries = { 1, 5, 13 };
        foreach (int x in queries)
        {
            int count = 0;
            foreach (int num in arr)
            {
                if (num > x) count++;
            }
            Console.WriteLine(count);
        }
        Console.WriteLine();

        //Q2
        int[] arr2 = { 1, 3, 2, 3, 1 };
        bool isPalindrome = true;
        for (int i = 0; i < arr2.Length / 2; i++)
        {
            if (arr2[i] != arr2[arr2.Length - 1 - i])
            {
                isPalindrome = false;
                break;
            }
        }
        Console.WriteLine(isPalindrome ? "YES" : "NO");
        Console.WriteLine();

        //Q3
        Queue<int> q = new Queue<int>();
        q.Enqueue(1); q.Enqueue(2); q.Enqueue(3);
        Stack<int> s = new Stack<int>();
        while (q.Count > 0) s.Push(q.Dequeue());
        while (s.Count > 0) q.Enqueue(s.Pop());
        foreach (int item in q) Console.Write(item + " ");
        Console.WriteLine();

        //Q4
        string str = "[()]{}";
        Stack<char> stack = new Stack<char>();
        bool balanced = true;
        foreach (char ch in str)
        {
            if (ch == '(' || ch == '[' || ch == '{') stack.Push(ch);
            else if (ch == ')' || ch == ']' || ch == '}')
            {
                if (stack.Count == 0) { balanced = false; break; }
                char open = stack.Pop();
                if ((ch == ')' && open != '(') || (ch == ']' && open != '[') || (ch == '}' && open != '{'))
                {
                    balanced = false; break;
                }
            }
        }
        if (stack.Count != 0) balanced = false;
        Console.WriteLine(balanced ? "Balanced" : "Not Balanced");
        Console.WriteLine();

        //Q5
        int[] arr3 = { 1, 2, 2, 3, 4, 4, 5 };
        HashSet<int> set = new HashSet<int>(arr3);
        foreach (int item in set) Console.Write(item + " ");
        Console.WriteLine();

        //Q6
        List<int> list = new List<int> { 1, 2, 3, 4, 5, 6 };
        list.RemoveAll(n => n % 2 != 0);
        foreach (int n in list) Console.Write(n + " ");
        Console.WriteLine();

        //Q7
        Queue queue = new Queue();
        queue.Enqueue(1);
        queue.Enqueue("Apple");
        queue.Enqueue(5.28);
        foreach (var item in queue) Console.WriteLine(item);
        Console.WriteLine();

        //Q8
        Stack<int> stack2 = new Stack<int>();
        int[] values = { 10, 20, 30, 40, 50 };
        foreach (int v in values) stack2.Push(v);
        Console.Write("Enter target: ");
        int target = int.Parse(Console.ReadLine());
        int count2 = 0;
        bool found = false;
        Stack<int> temp = new Stack<int>(stack2);
        while (temp.Count > 0)
        {
            count2++;
            if (temp.Pop() == target) { found = true; break; }
        }
        Console.WriteLine(found ? "Target was found successfully and the count = " + count2 : "Target was not found");
        Console.WriteLine();

        //Q9
        int[] a1 = { 1, 2, 3, 4, 4 };
        int[] a2 = { 10, 4, 4 };
        Dictionary<int, int> freq = new Dictionary<int, int>();
        List<int> res = new List<int>();
        foreach (int num in a1)
        {
            if (freq.ContainsKey(num)) freq[num]++;
            else freq[num] = 1;
        }
        foreach (int num in a2)
        {
            if (freq.ContainsKey(num) && freq[num] > 0)
            {
                res.Add(num);
                freq[num]--;
            }
        }
        foreach (int n in res) Console.Write(n + " ");
        Console.WriteLine();

        //Q10
        List<int> nums = new List<int> { 1, 2, 3, 7, 5 };
        int sumTarget = 12;
        bool foundSublist = false;
        for (int i = 0; i < nums.Count; i++)
        {
            int sum = 0;
            List<int> sub = new List<int>();
            for (int j = i; j < nums.Count; j++)
            {
                sum += nums[j]; sub.Add(nums[j]);
                if (sum == sumTarget)
                {
                    Console.WriteLine(string.Join(",", sub));
                    foundSublist = true;
                    break;
                }
            }
            if (foundSublist) break;
        }
        if (!foundSublist)
            Console.WriteLine("No sub list found");
        Console.WriteLine();

        //Q11
        Queue<int> q2 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
        int k = 3;
        Stack<int> stk = new Stack<int>();
        for (int i = 0; i < k; i++) stk.Push(q2.Dequeue());
        Queue<int> newQ = new Queue<int>();
        while (stk.Count > 0) newQ.Enqueue(stk.Pop());
        while (q2.Count > 0) newQ.Enqueue(q2.Dequeue());
        foreach (var item in newQ) Console.Write(item + " ");
        Console.WriteLine();
    }
}
