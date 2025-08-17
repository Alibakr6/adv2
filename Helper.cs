using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#region adv2
namespace 
{
    internal class Helper
    {

        //1. Given an array  consists of  numbers with size N and number of queries, in each query you
        //will be given an integer X, and you should print how many numbers in array that is greater than  X.

        public static void ChecKQuery(int[] numbers, int numOfQueries)
        {
            for (int i = 0; i < numOfQueries; i++)
            {
                int x;
                do
                {
                    Console.WriteLine("Please enter the target X");
                }
                while (!int.TryParse(Console.ReadLine(), out x));

                int counter = 0;
                for (int j = 0; j < numbers.Length; j++)
                {
                    if (x < numbers[j])
                        counter++;
                }
                Console.WriteLine($"there is {counter} numbers that greater than x");
            }
        }


        //2. Given a number N and an array of N numbers. Determine if it's palindrome or not.

        public static bool IsPalindrome(int[] numbers, int n)
        {
            bool palindrome = true;

            for (int i = 0; i < numbers.Length / 2; i++)
            {
                if (numbers[i] != numbers[numbers.Length - i - 1])
                    palindrome = false;
                break;
            }
            return palindrome;
        }

        //3. Given a Queue, implement a function to reverse the elements of a queue using a stack.

        public static Queue RevQueue(Queue inputQ)
        {
            Stack temp = new Stack();

            int n = inputQ.Count;
            while (inputQ.Count > 0)
            {
                temp.Push(inputQ.Dequeue());
            }
            while (temp.Count > 0)
            {
                inputQ.Enqueue(temp.Pop());
            }

            return inputQ;
        }


        //4. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
        private static bool IsPair(char open, char close)
        {
            if (open == '(' && close == ')')
                return true;
            if (open == '[' && close == ']')
                return true;
            if (open == '{' && close == '}')
                return true;
            return false;
        }

        public static bool AreBalanced(string exp)
        {
            Stack<char> stack = new Stack<char>();
            int length = exp.Length;

            for (int i = 0; i < length; i++)
            {
                if (exp[i] == '(' || exp[i] == '[' || exp[i] == '{')
                    stack.Push(exp[i]);
                else if (exp[i] == ')' || exp[i] == ']' || exp[i] == '}')
                {
                    if (stack.Count == 0 || !IsPair(stack.Peek(), exp[i]))
                        return false;
                    else
                        stack.Pop();
                }

            }
            return stack.Count == 0 ? true : false;
        }
        //5. Given an array, implement a function to remove duplicate elements from an array.	

        public static int[] RemoveDuplicate(int[] arr)
        {
            HashSet<int> values = new HashSet<int>(arr);

            arr = values.ToArray();
            return arr;
        }

        //6. Given an array list , implement a function to remove all odd numbers from it.
        public static void RemoveoddNumber(ArrayList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if ((int?)list[i] % 2 != 0)
                    list.RemoveAt(i);


            }
        }

        //7. Implement a queue that can hold different data types. 
        //And insert the following data:
        // queue.Enqueue(1)
        // queue.Enqueue(“Apple”)
        //queue.Enqueue(5.28)

        public static void CreateQ()
        {
            Queue<object> queue = new Queue<object>();
            queue.Enqueue(1);

            queue.Enqueue("Apple");

            queue.Enqueue(5.28);

            foreach (var item in queue)
            {
                Console.Write(item + " ");
            }

        }

        //8. Create a function that pushes a series of integers onto a stack.
        //Then, search for a target integer in the stack. If the target is found,
        //print a message indicating that the target was found how many elements were checked before finding the target
        //(“Target was found successfully and the count = 5”). If the target is not found,
        //print a message indicating that the target was not found(“Target was not found”).

        public static void SearchTargetInStack(Stack<int> stack, int target)
        {
            bool flag = false;
            int counter = 0;
            foreach (var item in stack)
            {
                counter++;
                if (item == target)
                {
                    flag = true;
                    break;
                }
            }
            if (flag)
                Console.WriteLine($"Target was found and the counter {counter}");
            else
                Console.WriteLine("Targer was not found");
        }
        //9. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
        public static int[] Intersection(int[] num1, int[] num2)
        {
            Dictionary<int, int> countMap = new Dictionary<int, int>();

            foreach (var num in num1)
            {
                if (countMap.ContainsKey(num))
                    countMap[num]++;
                else
                    countMap[num] = 1;
            }
            List<int> Intersection = new List<int>();

            foreach (var num in num2)
            {
                if (countMap.ContainsKey(num) && countMap[num] > 0)
                {
                    Intersection.Add(num);
                    countMap[num]--;
                }
            }

            return Intersection.ToArray();
        }

        //10. Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.

        public static int[] FindTarget(ArrayList list, int target)
        {
            int n = list.Count;
            int[] arr = (int[])list.ToArray(typeof(int));

            for (int start = 0; start < n; start++)
            {
                int currentSum = 0;
                for (int end = start; end < n; end++)
                {
                    currentSum += arr[end];
                    if (currentSum == target)
                    {
                        int[] result = new int[end - start + 1];
                        Array.Copy(arr, start, result, 0, end - start + 1);
                        return result;
                    }


                }
            }
            return null!;
        }

        //11. Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order 
        public static void ReversekElements(Queue<int> queue, int k)
        {
            if (k <= 0 || k >= queue.Count)
            {
                throw new Exception("Invalid value for k ");
            }

            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < k; i++)
            {

                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
            for (int i = 0; i < queue.Count - k; i++)
            {

                queue.Enqueue(queue.Dequeue());
            }
        }
    }
}
#endregion
