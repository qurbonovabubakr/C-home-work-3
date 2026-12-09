// 1) 
// int n=Convert.ToInt32(Console.ReadLine());

// Console.WriteLine($"Even: {Even(n)}");
// Console.WriteLine($"Odd: {Odd(n)}");
// Console.WriteLine($"Digit: {Digit(n)}");
// Console.WriteLine($"Sum: {Sum(n)}");

// int Even(int n)
// {
//     int cnt =0;
//     while(n > 0)
//     {
//         int a=n%10;
//         if (a % 2 == 0)
//         {
//             cnt++;
//         }
//         n=n/10;
//     }
//     return cnt;
// }

// int Odd(int n)
// {
//     int cnt =0;
//     while(n > 0)
//     {
//         int a =n%10;
//         if(a %2 != 0)
//         {
//             cnt++;
//         }
//         n=n/10;
//     }
//     return cnt;
// }

// int Digit(int n)
// {
//     int cnt=0;
//     while(n > 0)
//     {
//         cnt++;
//         n=n/10;
//     }
//     return cnt;
// }

// int Sum(int n)
// {
//     int sum=0;
//     while(n > 0)
//     {
//         int a=n%10;
//         sum = sum + a;
//         n=n/10;
//     }
//     return sum;
// }

// 2)
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine($"Add:{Add(a, b)}");
// Console.WriteLine($"Subtract:{Subtract(a, b)}");
// Console.WriteLine($"Multiply:{Multiply(a, b)}");
// Console.WriteLine($"Division:{Division(a, b)}");

// int Add(int a, int b)
// {
//     return a + b;
// }

// int Subtract(int a, int b)
// {
//     return a - b;
// }

// int Multiply(int a, int b)
// {
//     return a * b;
// }

// int Division(int a, int b)
// {
//     return a / b;
// }

// 3)
// int n = Convert.ToInt32(Console.ReadLine());

// int min = MinDigit(n);
// int max = MaxDigit(n);

// Console.WriteLine($"{min} + {max} = {min + max}");

// int MinDigit(int n)
// {
//     int min = 9;
//     while (n > 0)
//     {
//         int a = n % 10;
//         if (a < min)
//         {
//             min = a;
//         }
//         n = n / 10;
//     }
//     return min;
// }

// int MaxDigit(int n)
// {
//     int max = 0;
//     while (n > 0)
//     {
//         int a = n % 10;
//         if (a > max)
//         {
//             max = a;
//         }
//         n = n / 10;
//     }
//     return max;
// }

// 4)
// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(Pow(x, y));

// int Pow(int x, int y)
// {
//     int p = 1;
//     for (int i = 0; i < y; i++)
//     {
//         p = p * x;
//     }
//     return p;
// }

// 5)
// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());

// Swap(ref x, ref y);

// Console.WriteLine($"x = {x}");
// Console.WriteLine($"y = {y}");

// void Swap(ref int a, ref int b)
// {
//     int temp = a;
//     a = b;
//     b = temp;
// }

// 6)
// int x = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(Divisors(x));

// int Divisors(int x)
// {
//     for (int i = 1; i < x; i++)
//     {
//         if (x % i == 0)
//         {
//             Console.Write(i + " ");
//         }
//     }
//     return x;
// }

// 7)
// int[] arr = { 1, 2, 3 };
// int n = 5;

// IncrementArrayElements(arr, ref n);

// foreach (int x in arr)
// {
//     Console.Write(x + " ");
// }

// void IncrementArrayElements(int[] arr, ref int n)
// {
//     for (int i = 0; i < arr.Length; i++)
//     {
//         arr[i] += n;
//     }
// }

// 8)
// string s = Console.ReadLine();
// int a = Convert.ToInt32(s[0].ToString());
// int b = Convert.ToInt32(s[2].ToString());
// int c = Convert.ToInt32(s[4].ToString());
// int d = Convert.ToInt32(s[6].ToString());

// Console.WriteLine(MinNumber(a, b, c, d));

// int MinNumber(int a, int b, int c, int d)
// {
//     int min = a;

//     if (b < min)
//     {
//         min = b;
//     }
//     if (c < min)
//     {
//         min = c;
//     }
//     if (d < min)
//     {
//         min = d;
//     }

//     return min;
// }

// 9)
// string s = Console.ReadLine();
// int a = Convert.ToInt32(s[0].ToString());
// int b = Convert.ToInt32(s[2].ToString());

// Console.WriteLine(Min(a, b));

// int Min(int val1, int val2)
// {
//     if (val1 < val2)
//     {
//         return val1;
//     }
//     else
//     {
//         return val2;
//     }
// }

// 10)
// string s = Console.ReadLine();
// int a = Convert.ToInt32(s[0].ToString());
// int b = Convert.ToInt32(s[2].ToString());

// Console.WriteLine(Max(a, b));

// int Max(int val1, int val2)
// {
//     if (val1 > val2)
//     {
//         return val1;
//     }
//     else
//     {
//         return val2;
//     }
// }