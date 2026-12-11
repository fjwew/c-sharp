Console.WriteLine("Hello, World!");

#region oneDementionArray

int[] arr = new int[5];
arr[0] = 0;
arr[1] = 1;
arr[2] = 2;
arr[3] = 3;
arr[4] = 4;

Console.WriteLine(arr[0]);
Console.WriteLine(arr[1]);
Console.WriteLine(arr[2]);
Console.WriteLine(arr[3]);
Console.WriteLine(arr[4]);

int[] arr2 = new int[5];

for (int i = 0; i < arr2.Length; i++)
{
    Console.WriteLine(arr[i] + " ");
}

Console.WriteLine("\n");

for (int i = 0; i < arr2.Length; i++)
{
    arr2[i] = i * 2;
    Console.WriteLine(arr2[i] + " ");
}


foreach (int elem in arr2)
{
    // read only
    Console.WriteLine(elem + " ");
}

#endregion

#region twoDementionArray

int[,] tableau = new int[3, 3];

for (int i = 0; i < tableau.GetLength(0); i++) // GetLength(0) - rows(3)
{
    for (int j = 0; j < tableau.GetLength(1); j++) // GetLength(1) - columns(3)
    {
        tableau[i, j] = i * j + 1;
    }
}

for (int i = 0; i <= tableau.GetUpperBound(0); i++) // GetUpperBound() - index of last element(2)
{
    for (int j = 0; j <= tableau.GetUpperBound(1); j++) // GetUpperBound() - index of last element(2)
    {
        Console.WriteLine(tableau[i, j] + " ");
    }
    Console.WriteLine();
}

#endregion

#region threeDementionArray

int[,,] tableau3 = new int[3, 3, 3];

#endregion

#region methodsArray

int[] arra = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
printArray("original array: ", arra);

int[] tempArr = (int[]) arra.Clone();
printArray("cloned array: ", tempArr);

Array.Reverse(tempArr);
printArray("reversed array: ", tempArr);

arra = tempArr;
printArray("original array: ", arra);

int[] copy = new int[20];
arra.CopyTo(copy, 9);
printArray("copied array: ", copy);

Array.Clear(arr, 5, 3);
printArray("cleared array: ", arr);

Array.Resize(ref copy, 3);
printArray("resized array: ", copy);

Array.Sort(copy);
printArray("sorted array: ", copy);

Console.WriteLine($"found 5 -> {Array.IndexOf(copy, 5)}");
Console.WriteLine($"found 55 -> {Array.IndexOf(copy, 55)}");
Console.WriteLine($"min element -> {copy.Min()}");
Console.WriteLine($"max element -> {copy.Max()}");
Console.WriteLine($"average element -> {copy.Average()}");
Console.WriteLine($"suma element -> {copy.Sum()}");

printArray("original array: ", copy);
modifyArray(copy, 5);
printArray("modified array: ", copy);

#endregion

void printArray(string text, int[] arr)
{
    Console.WriteLine(text + " ");
    foreach (var item in arr)
    {
        Console.WriteLine(item);
    }
    Console.WriteLine();
}

void modifyArray(int[]arr, int modifier)
{
    for (int i = 0; i < copy.Length; i++)
    {
        arr[i] *= modifier;
    }
}