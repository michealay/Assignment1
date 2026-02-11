Console.WriteLine("write the bill amount to calculate the finel price");
double billAmount = Convert.ToDouble(Console.ReadLine());
if (billAmount >= 500)
{
    Console.WriteLine(billAmount * (.80));
}
else if (billAmount <= 499 && billAmount > 299)
{
    Console.WriteLine(billAmount * (.90));
}
else
{
    Console.WriteLine(billAmount + " thers no discount ");

}