

using System;
using System.Security.Cryptography;
using System.Timers;

string[] nombre = new string[3];   // variable globales 
int[] edad = new int[] {20, 25, 30, 35, 40};

int TAM= 40;

string[] articulo = new string[TAM];
float[] precio = new float[TAM];
int[] stock = new int[TAM];

int IndiceGlobal = 0;
char salir;

void ingresarArticulos()
{
    
    do
    {
        if (IndiceGlobal > TAM)
        {
            Console.WriteLine("EL arreglo esta lleno");
        } else {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Nombre de articulo: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            articulo[IndiceGlobal] = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Precio: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            precio[IndiceGlobal] = float.Parse(Console.ReadLine());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Desea continua s/n: ");
            salir = char.Parse(Console.ReadLine());
            IndiceGlobal++;
                }

    } while (salir !='n');
    
        
 
}

void listadoArticulos()
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Listado de Articulos");
    Console.WriteLine("--------------------");
    Console.ForegroundColor = ConsoleColor.White;
    for (int i = 0; i < articulo.Length; i++)
    {
        Console.WriteLine($"Articulo: {articulo[i]}, Precio: {precio[i]}");
    }
    Console.WriteLine("***Fin de resporte***");
    Console.WriteLine("--------------------");
}


void BuscarArticulos()
{
    Console.Write("Ingrese el nombre del articulo a buscar: ");
    string articuloBuscado = Console.ReadLine();
    int indice = 0;
    while ((indice < articulo.Length) && (articulo[indice] != articuloBuscado))
    {
        indice++;
    }

    if (indice>=articulo.Length)
        Console.WriteLine("articulo no encontrado");
    else
    {
        Console.WriteLine($"Precio {precio[indice]}");
    }
   
}

void ModificarArticulos()
{
     Console.Write("Ingrese el nombre del articulo a buscar: ");
    string articuloBuscado = Console.ReadLine();
    int indice = 0;
    while ((indice < articulo.Length) && (articulo[indice] != articuloBuscado))
    {
        indice++;
    }

    if (indice>=articulo.Length)
        Console.WriteLine("articulo no encontrado");
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Nombre de articulo: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        articulo[indice] = Console.ReadLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Precio: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        precio[indice] = float.Parse(Console.ReadLine());
        Console.ForegroundColor = ConsoleColor.White;
    }
}

void Menu()
{
    int opcion;   //variable locales
    do
    {
        Console.WriteLine("1-ingresar Articulos");
        Console.WriteLine("2-Listado Articulos");
        Console.WriteLine("3-Buscar Articulos");
        Console.WriteLine("4-Modificar Articulos");
        Console.WriteLine("5-Salir");
        Console.Write("Ingrese una opcion: ");
        opcion = int.Parse(Console.ReadLine());
        switch (opcion)
        {
            case 1:
                ingresarArticulos();
                break;
            case 2:
                listadoArticulos();
                break;
            case 3:
                BuscarArticulos();
                break;
            case 4:
                ModificarArticulos();
                break;

            case 5:
                Console.WriteLine("Saliendo del sistema...");
                return;
            default:
                Console.WriteLine("Opcion no valida");
                break;
        }

    } while (true);

}

Menu(); 

