using System.Collections;

namespace ADV02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //int[] nums = { 11, 5, 3 };
            //int numOfQuery = 3;
            //Helper.ChecKQuery(nums, numOfQuery);
            #endregion

            #region Q2
            //int[] nums = { 1, 2, 3, 2, 3 };
            //int n = nums.Length;
            //bool result = Helper.IsPalindrome(nums, n);
            //Console.WriteLine($"Is the Array is palindrome ? ==> {result}");
            #endregion

            #region Q3
            //Queue queue = new Queue();
            //for (int i = 1; i <= 10; i++)
            //{
            //    queue.Enqueue(i);
            //}
            //queue = Helper.RevQueue(queue);
            //Console.WriteLine("Queue After reverse");
            //foreach (var item in queue)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion

            #region Q4
            //string exp = "[()[{}";
            //bool result = Helper.AreBalanced(exp);
            //Console.WriteLine($"Is the string is Balanced ? ==> {result}");
            //5.Given an array, implement a function to remove duplicate elements from an array.
            //int[] nums = { 1, 2, 3, 2, 4 };
            //nums = Helper.RemoveDuplicate(nums);
            //foreach (var item in nums)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion

            #region Q5
            //int[] nums = { 1, 2, 3, 4, 1, 2 };
            //nums = Helper.RemoveDuplicate(nums);
            //foreach (int i in nums)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q6
            //ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //Helper.RemoveoddNumber(list);
            //foreach (var item in list)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion

            #region Q7
            //Helper.CreateQ();
            //Stack<int> stack = new Stack<int>();
            //for (int i = 1; i <= 10; i++)
            //{
            //    stack.Push(i);
            //}
            //int target;
            //do
            //{
            //    Console.WriteLine("Please enter your target");
            //}
            //while (!int.TryParse(Console.ReadLine(), out target));
            //Helper.SearchTargetInStack(stack, target);
            #endregion

            #region Q8
            //Stack<int> stack = new Stack<int>();
            //for (int i = 0; i <= 10; i++)
            //{
            //    stack.Push(i);
            //}
            //int target;
            //do
            //{
            //    Console.WriteLine("please Enter your target");
            //}
            //while (!int.TryParse(Console.ReadLine(), out target));
            //Helper.SearchTargetInStack(stack, target);
            #endregion

            #region Q9
            //int[] num1 = { 1, 2, 3, 4, 4 };
            //int[] num2 = { 10, 4, 4 };
            //int[] res = Helper.Intersection(num1, num2);
            //foreach (var item in res)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion

            #region Q10
            //ArrayList list = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;
            //int[] res = Helper.FindTarget(list, target);

            //foreach (var item in res)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion

            #region Q11
            //Queue<int> queue = new Queue<int>();
            //for (int i = 1; i <= 5; i++)
            //    queue.Enqueue(i);
            //int k = 3;
            //Helper.ReversekElements(queue, k);
            //Console.WriteLine($"Queue after reverse first {k} elements");
            //foreach (int i in queue)
            //    Console.Write(i + " ");
            #endregion

        }
    }
}
