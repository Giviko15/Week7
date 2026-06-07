#region დავ2
var arr = new [] { "@","@","@","@","@" };
for (int i = 0; i < arr.Length; i++)
{
    if (arr[i] != arr[1])
    {
        Console.WriteLine("No win");
        
    }
    else
    {
        Console.WriteLine("Jackpot");
    }
}
#endregion

#region დავ3
Console.WriteLine("Win");
var win =int.Parse(Console.ReadLine());
Console.WriteLine("Draw");
var draw =int.Parse(Console.ReadLine());
Console.WriteLine("Lose");
var lose =int.Parse(Console.ReadLine());

var sum = win * 3 + draw - lose;
Console.WriteLine(sum);
#endregion

#region დავ4
Console.WriteLine("ENTER HOURS");
var hours = Console.ReadLine().Split(',').Select(int.Parse).ToArray();
for (int i = 0; i < 7; i++)
{
    var salary = 0;
    if (i == 5 || i == 6)
    {
        salary = hours[i] *20 ;
    }

    if (hours[i] <= 8)
    {
        salary = hours[i] * 10;
    }
    else
    {

        salary = (hours[i] - 8) * 5;
    }


    Console.WriteLine($"Salary: {salary}");
}
#endregion

#region დავ5
Console.WriteLine("Enter Days");
var days = Console.ReadLine().Split(',').Select(int.Parse).ToArray();
int count = 0;
for (int i = 1; i <=days.Length ; i++)
{
    if (days[i] > days[i - 1])
    {
        count++;
        Console.WriteLine($"Result: {count}");
    }
  
}


#endregion

#region დავ6

var list = new List<string>(){"hello", "world","Programming", "communication"};
var number =int.Parse(Console.ReadLine());
var count = list.Where(x =>x.Length==number );
if (!count.Any())
{
    Console.WriteLine("No elements found");
}
else
{
    foreach (var item in count){
        Console.WriteLine(item);
    }

}

#endregion