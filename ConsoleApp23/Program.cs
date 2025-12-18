var random = new Random();
int[] arrange = new int[5];
for (int i = 0; i < 5; i++)
{
    arrange[i] = random.Next(-10, 10);
}

foreach (int i in arrange)
    Console.Write(i + " ");
Console.WriteLine();

Console.WriteLine("Redeem index of number you want to delete");
int index = int.Parse(Console.ReadLine());

if (index < 0 || index >= arrange.Length)
{
    Console.WriteLine("Incorrect index");
    return;
}

int[] secarrange = new int[arrange.Length - 1];

for (int i = 0, j = 0;  i < arrange.Length; i++)
{
    if (i == index)
        continue;

    secarrange[j] = arrange[i];
    j++;
}
Console.WriteLine();
foreach (int i in secarrange)
    Console.Write(i + " ");
Console.WriteLine();