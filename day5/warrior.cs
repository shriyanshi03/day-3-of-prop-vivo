using System;
using System.Collections.Generic;
using System.Text;


     class Warrior : Character
{
    public Warrior(string name) : base(name) { }
    public void HeavySlash() =>
        Console.WriteLine($"{Name} uses Heavy Slash!");
}
    
    
