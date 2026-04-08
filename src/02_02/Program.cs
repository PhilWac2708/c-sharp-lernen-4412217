int Variable1 = 10;
int Variable2 = 2;

while (Variable1 < Variable2)
{
  Variable1++;
  Variable2 = Variable2 + 2;
}

Console.PrintLine("Variable 1 = ", Variable1);
Console.PrintLine("Variable 2 = ", Variable2);
