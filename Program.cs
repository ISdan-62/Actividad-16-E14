int numero;
int numeroMayor = 0;
do
{
    Console.Write("Ingrese un numero: ");
    numero = int.Parse(Console.ReadLine());
    if (numero > numeroMayor)
    {
        numeroMayor = numero;
    }
} while (numero != 0);
Console.WriteLine($"El número mayor es: {numeroMayor} ");