using System;
using System.Collections.Generic;
using System.Text;



   class Character
    {
        public string Name;
    //  public int Health=100;

    /*  public Character(string name)
    {
        Name = name;
    }
    }
   */

    public int Health { get; private set;}= 100;
public void TakeDamage(int damage)
{
    if (damage <= 0) return;
    Health -= damage;
}