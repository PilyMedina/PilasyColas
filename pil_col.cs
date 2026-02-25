using System;
using System.Collections.Generic;
using System.Data;
using System.Linq.Expressions;
class pil_col
{
    static void Main(string[] args)
    {
        Stack<string> pila = new Stack<string>();
        Queue<string> cola = new Queue<string>();
        int opcion;
        do
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
            MENU
            [1] PILAS
            [2] COLAS
            [3] SALIR ");
            Console.ResetColor();
            int.TryParse(Console.ReadLine(), out opcion);
            switch (opcion)
            {
                case 1:
                    pilas();
                    break;
                case 2: colas();
                    break;
                case 3: Console.WriteLine("SALIENDO....");
                break;
            }
            void pilas()
            {
                do
                {
                     Console.WriteLine(@"
                        MENU: PILAS
                        [1] AGREGAR VALOR
                        [2] VER ULTIMO VALOR
                        [3] ELIMINAR VALOR
                        [4] MOSTRAR TODOS 
                        [5] REGRESAR
                        ");
                        int.TryParse(Console.ReadLine(), out opcion);

                        switch (opcion)
                        {
                            case 1:
                                agregar();
                                break;
                            case 2:
                                ver();
                                break;
                            case 3:
                                eliminar();
                                break;
                            case 4:
                                mostrar();
                                break;
                            case 5:
                                Console.WriteLine("REGRESANDO....");
                                break;
                            default:
                                break;
                        }
                            void agregar()
                            {
                                Console.WriteLine("Cuantos valores deseas agregar?");
                                int valores = int.Parse(Console.ReadLine()!);
                                for(int i = 0; i < valores; i++)
                                {
                                    Console.WriteLine("Ingresa un Valor");
                                    string dato = Console.ReadLine()!;
                                    pila.Push(dato);
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("AGREGADO");
                                    Console.ResetColor();
                                }
                               

                            }
                            void ver()
                            {
                                if(pila.Count > 0)
                                {
                                    Console.ForegroundColor = ConsoleColor.Blue;
                                    Console.WriteLine("ULTIMO VALOR AGREGADO:");
                                    Console.ResetColor();
                                    Console.WriteLine(pila.Peek());    
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("La pila esta vacia");
                                    Console.ResetColor();
                                }
                                
                            }
                            void eliminar()
                            {
                                if(pila.Count > 0)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("ELIMINANDO ULTIMO VALOR:");
                                    Console.ResetColor();
                                    Console.WriteLine(pila.Pop());
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("La pila esta vacia");
                                    Console.ResetColor();
                                }
                                
                            }
                            void mostrar()
                            {
                                if(pila.Count > 0)
                                {
                                    Console.ForegroundColor = ConsoleColor.Magenta;
                                    Console.WriteLine("MOSTRANDO TODOS LOS VALORES:");
                                    Console.ResetColor();
                                    foreach(var datos in pila)
                                    {
                                        
                                        Console.WriteLine(datos);
                                        
                                    }
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("La pila esta vacia");
                                    Console.ResetColor();
                                }

                            }
                } while (opcion != 5) ;
            } 
             void colas()
            {
                do
                {
                    
                    Console.WriteLine(@"
                        MENU: COLAS
                        [1] AGREGAR VALOR
                        [2] VER PRIMER VALOR
                        [3] ELIMINAR VALOR
                        [4] MOSTRAR TODOS 
                        [5] REGRESAR
                        ");
                        int.TryParse(Console.ReadLine(), out opcion);

                        switch (opcion)
                        {
                            case 1:
                                agregar();
                                break;
                            case 2:
                                ver();
                                break;
                            case 3:
                                eliminar();
                                break;
                            case 4:
                                mostrar();
                                break;
                            case 5: Console.WriteLine("REGRESANDO.....");
                            break;
                            default:
                                break;
                        }
                        void agregar()
                        {
                            Console.WriteLine("Cuantos valores deseas agregar?");
                            int valores = int.Parse(Console.ReadLine()!);
                            for(int i =0; i < valores; i++)
                            {
                                Console.WriteLine("Ingresa un Valor");
                                string valor = Console.ReadLine()!;
                                cola.Enqueue(valor);
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("AGREGADO");
                                Console.ResetColor();
                            }
                           
                        }
                        void ver()
                        {
                            
                            if(cola. Count > 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("PRIMER VALOR AGREGADO");
                                Console.ResetColor();
                                Console.WriteLine(cola.Peek());
                            }
                            else
                            {
                                Console.WriteLine("La cola esta vacia");
                            }
                        }
                        void eliminar()
                        {
                            if(cola.Count > 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("PRIMER VALOR ELIMINADO");
                                Console.ResetColor();
                                Console.WriteLine(cola.Dequeue());
                            }
                            else
                            {
                                Console.WriteLine("La cola esta vacia");
                            }
                        }
                        void mostrar()
                        {
                            if(cola.Count > 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Magenta;
                                Console.WriteLine("MOSTRANDO TODOS LOS VALORES");
                                Console.ResetColor();
                                foreach(var datos in cola)
                                {
                                    Console.WriteLine(datos);
                                }
                            }
                            else
                            {
                                Console.WriteLine("La cola esta vacia");
                            }
                        }
                } while (opcion != 5) ;
            }
        } while (opcion != 3);
    }
}
