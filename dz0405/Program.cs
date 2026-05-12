// Program.cs
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string program = @"
int n = input();
int i = 0;
while(i < n)
{
    Console.WriteLine(n);
    n--;
}";

        CustomLanguage.Execute(program);
    }
}