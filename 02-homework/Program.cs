#region functions
void printArray(int[] arr)
{
    foreach (var item in arr)
    {
        Console.WriteLine(item);
    }

}
void parniyArray(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] % 2 == 0)
            Console.WriteLine(arr[i]);
        Console.WriteLine();
    }
}

void minValues(int value, int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] < value)
            Console.WriteLine(arr[i]);
    }
    Console.WriteLine();
}
#endregion
#region array
int[] arr = new int[8];
for (int i = 0; i < arr.Length; i++)
{
    arr[i] = i;
}
#endregion

Console.WriteLine("array");
printArray(arr);

Console.WriteLine("парнi елементи списку: ");
parniyArray(arr);

int value = 5;
Console.WriteLine($"елементи списку меншi за {value}: ");
minValues(value, arr);



