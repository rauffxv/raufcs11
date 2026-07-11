using System;

public delegate void Func(string str);

public class MyClass
{
    public MyClass(string str)
    {
    }

    public void Space(string str)
    {
        string result = "";
        for (int i = 0; i < str.Length; i++)
        {
            result += str[i];
            if (i < str.Length - 1)
            {
                result += "_";
            }
        }
        Console.WriteLine(result);
    }

    public void Reverse(string str)
    {
        string result = "";
        for (int i = str.Length - 1; i >= 0; i--)
        {
            result += str[i];
        }
        Console.WriteLine(result);
    }
}

public class Run
{
    public void runFunc(Func funcDelegate, string argument)
    {
        if (funcDelegate != null)
        {
            funcDelegate(argument);
        }
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter string");
        var str = Console.ReadLine();

        MyClass cls = new MyClass(str);

        Func funcDell = new Func(cls.Space);
        funcDell += cls.Reverse;

        Run run = new Run();
        run.runFunc(funcDell, str);
    }
}
