using Operatori;
using System.Linq.Expressions;

Razlomak[] razlomci = new Razlomak[3];
// razlomci[0], razlomci[1] i razlomci[2] - svi null

razlomci[0] = new Razlomak(-4, 6);
Console.WriteLine(razlomci[0].Brojnik + "/"
    + razlomci[0].Nazivnik);
razlomci[1] = razlomci[0];
razlomci[2] = razlomci[0] + razlomci[1];
razlomci[2] += razlomci[2];
Console.WriteLine(razlomci[2].Brojnik + "/"
    + razlomci[2].Nazivnik);

razlomci[1] = razlomci[0] / razlomci[1];
Console.WriteLine(razlomci[1].Brojnik + "/"
    + razlomci[1].Nazivnik);

razlomci[2] += (Razlomak)2;
Console.WriteLine(razlomci[2].Brojnik + "/"
    + razlomci[2].Nazivnik);
//Console.WriteLine(2 + razlomci[0]); - uz implicitnu konverziju

if (razlomci[1])
    Console.WriteLine(razlomci[0] / razlomci[1]);

razlomci[0] = new Razlomak(-2, 6);
if (razlomci[0])
    Console.WriteLine("Istina");
else if (!razlomci[0])
    Console.WriteLine("Laz");
else
    Console.WriteLine("Nesto drugo");


Console.WriteLine(razlomci[0]); // -1/3
razlomci[1] = new Razlomak(-1,3);
if (razlomci[0] == razlomci[1])
    Console.WriteLine("Isti su!");
else
    Console.WriteLine("Nisu isti!");

if (razlomci[0].Equals(razlomci[1]))
    Console.WriteLine("Isti su!");
else
    Console.WriteLine("Nisu isti!");
if (razlomci[0] && razlomci[1])
    Console.WriteLine("AND");

