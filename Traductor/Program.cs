using System;
using System.Collections.Generic;
using System.Linq;

namespace Traductor
{
    class Program
    {
        // Diccionarios para traducción en ambos sentidos
        static Dictionary<string, string> inglesEspanol = new Dictionary<string, string>();
        static Dictionary<string, string> espanolIngles = new Dictionary<string, string>();

        static void Main(string[] args)
        {
            CargarPalabrasBase();
            
            int opcion;
            
            do
            {
                Console.Clear();
                Console.WriteLine("===== TRADUCTOR =====");
                Console.WriteLine("1. Traducir frase");
                Console.WriteLine("2. Agregar palabras");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");
                
                opcion = int.Parse(Console.ReadLine());
                
                switch(opcion)
                {
                    case 1:
                        Traducir();
                        break;
                    case 2:
                        Agregar();
                        break;
                    case 0:
                        Console.WriteLine("¡Chau!");
                        break;
                }
                
                if(opcion != 0)
                {
                    Console.WriteLine("\nPresiona una tecla...");
                    Console.ReadKey();
                }
                
            } while(opcion != 0);
        }

        static void CargarPalabrasBase()
        {
            // 10 palabras básicas
            inglesEspanol["hello"] = "hola";
            inglesEspanol["dog"] = "perro";
            inglesEspanol["cat"] = "gato";
            inglesEspanol["house"] = "casa";
            inglesEspanol["car"] = "auto";
            inglesEspanol["water"] = "agua";
            inglesEspanol["food"] = "comida";
            inglesEspanol["book"] = "libro";
            inglesEspanol["pen"] = "lapiz";
            inglesEspanol["table"] = "mesa";
            
            // Llenamos el diccionario inverso
            foreach(var palabra in inglesEspanol)
            {
                espanolIngles[palabra.Value] = palabra.Key;
            }
        }

        static void Traducir()
        {
            Console.Clear();
            Console.WriteLine("--- TRADUCIR FRASE ---");
            Console.Write("Frase: ");
            string frase = Console.ReadLine().ToLower();
            
            Console.WriteLine("\nTraducir a:");
            Console.WriteLine("1. Español");
            Console.WriteLine("2. Inglés");
            Console.Write("Elige: ");
            int dir = int.Parse(Console.ReadLine());
            
            string[] palabras = frase.Split(' ');
            string resultado = "";
            
            foreach(string palabra in palabras)
            {
                string palabraLimpia = palabra.Trim(',', '.', '!', '?');
                
                if(dir == 1 && inglesEspanol.ContainsKey(palabraLimpia))
                    resultado += inglesEspanol[palabraLimpia] + " ";
                else if(dir == 2 && espanolIngles.ContainsKey(palabraLimpia))
                    resultado += espanolIngles[palabraLimpia] + " ";
                else
                    resultado += palabra + " ";
            }
            
            Console.WriteLine("\nResultado: " + resultado);
        }

        static void Agregar()
        {
            Console.Clear();
            Console.WriteLine("--- AGREGAR PALABRAS ---");
            
            Console.Write("Palabra en inglés: ");
            string ing = Console.ReadLine().ToLower();
            
            Console.Write("Traducción en español: ");
            string esp = Console.ReadLine().ToLower();
            
            if(!inglesEspanol.ContainsKey(ing))
            {
                inglesEspanol[ing] = esp;
                espanolIngles[esp] = ing;
                Console.WriteLine("¡Palabra agregada!");
                Console.WriteLine($"Total: {inglesEspanol.Count} palabras");
            }
            else
            {
                Console.WriteLine("Esa palabra ya existe");
            }
        }
    }
}