Console.WriteLine("zadejte cislo 1:");
decimal cislo1 = int.Parse(Console.ReadLine());

Console.WriteLine("zadejte cislo 2:");
decimal cislo2 = int.Parse(Console.ReadLine());

Console.WriteLine("zadejte operaciu:");
string operacia = Console.ReadLine();

decimal vysledok = 0;
switch (operacia)
{
    case "+":
        vysledok = cislo1 + cislo2;
        break;
    case "-":
        vysledok = cislo1 - cislo2;
        break;
    case "*":
        vysledok = cislo1 * cislo2;
        break;
    case "/":
        vysledok = (cislo1 / cislo2);
        break;
}
            

    

//if (operacia == "+")
//{
//    vysledok = cislo1 + cislo2;
//}
//else if (operacia == "-")
//{
//    vysledok += cislo1 - cislo2;
//}
//else if (operacia == "*")
//{
//    vysledok -= cislo1 * cislo2;
//}
//else if (operacia == "/")
//{
//    if (cislo2 != 0)
//    {
//        vysledok = cislo1 / cislo2;
//    }
//    else
//    {
//        Console.WriteLine("Chyba: delenie nulou nie je mozne");
//    }
//}

Console.WriteLine("vysledok " + vysledok);

int number 3;

string numberDescription = number switch
{
    1 => "jeden",
    2 => "dva",
    3 => "tri",
    _=> "neznname cislo"

};