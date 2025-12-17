string[] array = { "101", "11", "1001", "10", "111" };
Console.WriteLine("Был массив:");
for (int i = 0; i < array.Length; i++)
{
    Console.Write(array[i] + " ");
}
Console.WriteLine();

int indexMin = 0;
int indexMax = 0;

for (int i = 1; i < array.Length; i++)
{
    int currentValue = Convert.ToInt32(array[i], 2);
    int minValue = Convert.ToInt32(array[indexMin], 2);
    int maxValue = Convert.ToInt32(array[indexMax], 2);

    if (currentValue < minValue)
    {
        indexMin = i;
    }
    if (currentValue > maxValue)
    {
        indexMax = i;
    }
}

Console.WriteLine("Минимальное двоичное число: " + array[indexMin]);
Console.WriteLine("Максимальное двоичное число: " + array[indexMax]);

string temp = array[indexMin];
array[indexMin] = array[indexMax];
array[indexMax] = temp;

Console.WriteLine("Стал массив:");
for (int i = 0; i < array.Length; i++)
{
    Console.Write(array[i] + " ");
}
Console.WriteLine();