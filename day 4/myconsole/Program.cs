class Character
{
   public virtual void Attack(){Console.WriteLine("character attacks");}
   
}

class Warrior : Character
{
    public override void Attack (){Console.WriteLine("character attacks from sword");}
}
class Mage : Character
{
    public override void Attack (){Console.WriteLine("character attacks with magic");}
}

interface Iflyable
{
    void Fly();
}
class Bird:Iflyable
{
public void Fly(){Console.WriteLine("bird can fly");}
    
}

class Program
{
    static void Main()
    {
        Warrior w=new Warrior();
        Mage m= new Mage();
        Bird b = new Bird();
        w.Attack();
        m.Attack();
        b.Fly();
    }
}



int []marks=new int[2];
marks[0]=1;
marks[1]=3;
Console.WriteLine($" marks are :{marks[0]}");


int [] prices={450,474,749,467};

Array.Sort(prices);
Array.Reverse(prices);

foreach(int price in prices){
    Console.Write($"{price},");

}

Console.WriteLine($"hightest price is{prices[0]}");


var studentScores=new Dictionary<string, int>
{
    {"Aarav",88},
    {"Priya",94}
     
};
foreach(var enrty in studentScores)
{
    Console.WriteLine($"{enrty.Key}:{enrty.Value}");
}


 Console.WriteLine("heloo");

