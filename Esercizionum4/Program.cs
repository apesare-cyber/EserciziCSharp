Console.WriteLine("Inserisci un numero intero: ");
int.TryParse(Console.ReadLine(), out int numero);

if(numero > 0)
{
    Console.WriteLine("Il numero inserito è positivo"); 
} else if (numero == 0)
{
    Console.WriteLine("Il numero vale 0");
}
else
{
    Console.WriteLine("Il numero inserito è negativo");
}
 
if(numero % 2 == 0)
{
    Console.WriteLine("Il numero è pari");
}
else
{
    Console.WriteLine("Il numero è dispari");
}