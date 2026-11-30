bool Even (int number) => number % 2 == 0;
bool Decimal (int number) => number % 10 == 0;
bool Positive (int number) => number > 0;
bool Negative (int number) => number < 0;

void PredArray(int length, NumberPredicate predicate)
{
    int[] Array = new int[length];
    int i = 0;
    while (i < length)
    {
        int n = new Random().Next(-100, 100);
        if (predicate(n))
        {
            Array[i] = n;
            Console.Write(Array[i] + " ");
            i++;
        }
    }
    Console.WriteLine();
}

void PrintArray(string Message, int length, NumberPredicate logic)
{
   Console.Write(Message);
   PredArray(length, logic);
}

void Main()
{
    int length = 20;

    PrintArray("Even numbers: ", length, Even);
    PrintArray("Decimal numbers:", length, Decimal);
    PrintArray("Positive numbers:", length, Positive);
    PrintArray("Negative numbers:", length, Negative);
    PrintArray("Odd numbers: ", length, x => x % 2 != 0);
    PrintArray("Prime numbers: ", length, x =>
    {
        if (x < 2) return false;
        for (int i = 2; i <= Math.Sqrt(x); i++) {if (x % i == 0) return false;} 
        return true;
    });
}

try
{
    Main();
}
catch(System.Exception)
{
    Console.WriteLine("ERROR");
}

delegate bool NumberPredicate(int number);


 
