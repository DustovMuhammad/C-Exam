//Exam:
//Task7:
// int SumOfDigits(int a)
// {
//     int sum = 0;
//     for(int i = a; i > 0; i /= 10)
//     {
//         int n = i % 10;
//         sum += n;
//     }
//     return sum;
// }
// int b = int.Parse(Console.ReadLine());
// System.Console.WriteLine($"The sum of the digits of the number {b} is {SumOfDigits(b)}");


//Task8:
// void Swap(ref int a, ref int b)
// {
//     int n = a;
//     a = b;
//     b = n;
//     System.Console.WriteLine("x = " + a);
//     System.Console.WriteLine("y = " + b);
// }
// int x = 5;
// int y = 10;
// Swap(ref x, ref y);


//Task9:
// void IncrementArrayElements(ref int[] arr, ref int a)
// {
//     for(int i = 0; i < arr.Length; i++)
//     {
//         arr[i] += a;
//     }
// }
// int[] arr = {1, 2, 3, 4, 5};
// int a = 5;
// IncrementArrayElements(ref arr, ref a);
// foreach (var item in arr)
// {
//     System.Console.Write(item + ", ");
// }


//Task10:
// void EvenOdd(int a, int b)
// {
//     for(int i = a; i <= b; i++)
//     {
//         if(i % 2 == 0)
//         {
//             System.Console.Write(i + " ");
//         }
//     }
//     System.Console.WriteLine();
//     for(int i = a; i <= b; i++)
//     {
//         if(i % 2 != 0)
//         {
//             System.Console.Write(i + " ");
//         }
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// EvenOdd(a, b);