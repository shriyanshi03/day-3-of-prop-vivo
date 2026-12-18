int attendance=78;
if(attendance>=75){
    Console.WriteLine("eligible for exam");

}

else{
    Console.WriteLine("attendance short");
}

string status = (attendance>=75)?"pass":"detained";


Console.WriteLine("you are"+status);

for(int i=1 ; i <=3;i++){
     Console.WriteLine($"Attempt{i}");

}
var battery=10;
while (battery > 0)
{
    Console.WriteLine($"your battery percentage is {battery}");
battery--;
}





string[]squads={"quantum compilers","stark stack","binary marvels","vibranium core"};
foreach(var squad in squads)
{
    Console.WriteLine(squad);
}

 Console.WriteLine("enter your name ");
 string? name=Console.ReadLine();

Console.Write("enter your birth year:");
int.TryParse(Console.ReadLine(),out int birthYear);

//string interpolation($")
 Console.WriteLine($"hi {name} you are roughly{2026-birthYear}years old.");
 

