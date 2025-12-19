// See https://aka.ms/new-console-template for more information
//Definicion de variables semana 1
//int miEdad =25;
//float precioChicle =0.50f;
//bool tengoSueño = true;

//Console.WriteLine(miEdad);

//Console.WriteLine(precioChicle);
//Console.WriteLine(tengoSueño);

int FuerzaBase =100;
// deidido usar como 100 de FuerzaBase para tener un rango de 0 a 100
int DefensaEnemigo =50;
// utilizo 100 debido a que la defensa debe ser equitativa con oponente
float MultiplicadorCritico =1.50f;
// el daño se multplica x1,5
bool Golpecritico= true;
// pensaba poner si el personaje dal al pecho ejem, 
//-50 o si da a la cabeza -80

float dañoFinal =(FuerzaBase - DefensaEnemigo) * MultiplicadorCritico;
//Resultados
Console.WriteLine("El daño total es");
Console.WriteLine(dañoFinal);

float vidaEnemigo =100.0f;
if (dañoFinal >= vidaEnemigo)
{
    Console.WriteLine("¡Enemigo Eliminado!");
}
else
{
    Console.WriteLine("El Enemigo sigue en pie...");
}