//Лабораторная работа 3.1
//Базовый уровень
Console.Write("Введите число N: ");
int N = int.Parse(Console.ReadLine());
int i = 1;   
int s = 0;   
do
{
    int x = 2 * i - 1; 
    int y = x * x * x;
    if (i == 1)
        s = y;             
    else
        s = s - y;         
    i++;
}
while (i <= N);
Console.WriteLine("Разность кубов = " + s);
