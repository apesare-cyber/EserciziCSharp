//chiedi un voto da 0 a 30. Stampa "non valido" fuori intervallo "respinto" sotto i 18 e "promosso"
//da 18 a 27 e ottimo da 28 in su

//Ragionamento, si potrebbe fare con if oppure con switch, il secondo è più moderno ma per alcuni meno leggibile

Console.WriteLine("Inserisci il voto da 0 a 30");
bool votoValido = int.TryParse(Console.ReadLine(), out int voto);

if(voto< 0 || voto > 30 || !votoValido)
{
    Console.WriteLine("Valore non valido");
} else if(voto<= 17)
{
    Console.WriteLine("RESPINTO");
} else if(voto<=27)
{
    Console.WriteLine("PROMOSSO");
} else
{
    Console.WriteLine("OTTIMO");
}