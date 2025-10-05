int input = int.Parse(Console.ReadLine());

int lineNum = 1;

int positionNumber = 1;

for (int i = 1; i <= input; i++)
{
    Console.Write($"{i} ");
    positionNumber++;
    if (positionNumber > lineNum)
    {
        lineNum++;
        Console.WriteLine();
        positionNumber = 1;
    }
}