using KaperKarNumber;
// MohamadReza Panahandeh
// Karper Number

Console.WriteLine("enter a four-digit number from 1000 to 9999 :");
string? input=Console.ReadLine();
if (!int.TryParse(input , out int value))
{
    Console.WriteLine("Invalid input!");
}
  string KarperNumber(int n)
  {
    if (n < 1000 || n > 9999)
    {
        return "Number must be in the range of 1000 to 9999";
    }

    string initialStr = n.ToString("D4");

    if (initialStr.Distinct().Count() == 1)
    {
        return "number wont be converted to 6174";
    }

    int iteration = 0;
    int currentNumber = n;

    while (currentNumber != 6174)
    {
        iteration++;

        string s = currentNumber.ToString("D4");
        char[] chars = s.ToCharArray();

        Array.Sort(chars);
        Array.Reverse(chars);
        int MaxNum = int.Parse(new string(chars));

        char[] chars02 = s.ToCharArray();
        Array.Sort(chars02);
        int MinNum = int.Parse(new string(chars02));

        currentNumber = MaxNum - MinNum;

        Console.WriteLine($"{currentNumber} = {MaxNum} - {MinNum}");
    }

    if (iteration <= 7)
    {
        return $"iteration :{iteration}";
    }
    else
    {
        return "number wont be converted to 6174";
    }
  }
Console.WriteLine(KarperNumber(value));
