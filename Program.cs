internal class Program
{
    static void Main(string[] args)
    {
        // Matriz de 2 equipos (entrenador y CPU), cada uno con 3 Pokémon
        Pokemon[,] equipos = new Pokemon[2, 3];

        // Equipo del jugador
        equipos[0, 0] = new Pokemon { nombre = "Mewtwo_EX✨", tipo = "Psiquico", vida = 70, vidaMaxima = 70, ataque = 45, defensa = 20, estaVivo = true };

        equipos[0, 1] = new Pokemon { nombre = "Groudon_EX", tipo = "Tierra", vida = 75, vidaMaxima = 75, ataque = 50, defensa = 25, estaVivo = true };

        equipos[0, 2] = new Pokemon { nombre = "Dialga_EX✨", tipo = "Acero/Dragón", vida = 65, vidaMaxima = 65, ataque = 40, defensa = 25, estaVivo = true };

        // Equipo de la CPU
        equipos[1, 0] = new Pokemon { nombre = "Mew_EX✨", tipo = "Psiquico", vida = 60, vidaMaxima = 60, ataque = 40, defensa = 15, estaVivo = true };

        equipos[1, 1] = new Pokemon { nombre = "Kyogre_EX", tipo = "Agua", vida = 70, vidaMaxima = 70, ataque = 40, defensa = 20, estaVivo = true };

        equipos[1, 2] = new Pokemon { nombre = "Palkia_EX✨", tipo = "Agua/Dragón", vida = 65, vidaMaxima = 65, ataque = 40, defensa = 20, estaVivo = true };


        System.Console.WriteLine("Pokemon DAW version ");
        Console.WriteLine("=== EQUIPO DEL ENTRENADOR ===");

        // Muestra los nombres del equipo del jugador
        for (int j = 0; j < equipos.GetLength(1); j++)
        {
            System.Console.WriteLine(equipos[0, j].nombre);
        }

        Console.WriteLine("=== EQUIPO DEL CPU ===");

        // Muestra los nombres del equipo de la CPU
        for (int j = 0; j < equipos.GetLength(1); j++)
        {
            System.Console.WriteLine(equipos[1, j].nombre);
        }

        //variables
        int numerodeturno = 1;
        int PokemonActualEntrenador = 0;
        int PokemonActualCPU = 0;
        bool combateActivo = true;
        string respuesta;
        Random random = new Random();
        int dañocritico = 0;
        int x = 1; // multiplicador de crítico
        int personalizacion = 0; //para que lo pregunte solo una vez

        // Bucle principal del combate
        while (combateActivo == true)
        {
            System.Console.WriteLine("--- TURNO " + numerodeturno + "--- ");

            // Muestra estadísticas de los Pokemones actuales
            System.Console.WriteLine(equipos[0, PokemonActualEntrenador].nombre + " HP: " + equipos[0, PokemonActualEntrenador].vida + "/" + equipos[0, PokemonActualEntrenador].vidaMaxima + " ATQ: " + equipos[0, PokemonActualEntrenador].ataque + " | DEF: " + equipos[0, PokemonActualEntrenador].defensa);
            System.Console.WriteLine("VS");
            System.Console.WriteLine(equipos[1, PokemonActualCPU].nombre + " HP: " + equipos[1, PokemonActualCPU].vida + "/" + equipos[1, PokemonActualCPU].vidaMaxima + " ATQ: " + equipos[1, PokemonActualCPU].ataque + " | DEF: " + equipos[1, PokemonActualCPU].defensa);

            // Personalización del primer Pokemon del jugador solo una vez en la partida
            if (equipos[0, PokemonActualEntrenador].estaVivo == true && personalizacion == 0)
            {
                personalizacion = 1;
                Console.WriteLine("¿Deseas personalizar tu primer Pokémon? (s/n): ");
                respuesta = Console.ReadLine();

                //hace que pueda editar el pokemon si teclea S minuscula o mayuscula
                if (respuesta == "s" || respuesta == "S")
                {
                    Console.Write("Nombre: ");
                    equipos[0, PokemonActualEntrenador].nombre = Console.ReadLine();

                    Console.Write("Vida (50-150): ");
                    equipos[0, PokemonActualEntrenador].vida = int.Parse(Console.ReadLine());

                    equipos[0, PokemonActualEntrenador].vidaMaxima = equipos[0, PokemonActualEntrenador].vida;

                    Console.Write("Ataque (20-50): ");
                    equipos[0, PokemonActualEntrenador].ataque = int.Parse(Console.ReadLine());

                    Console.Write("Defensa (10-35): ");
                    equipos[0, PokemonActualEntrenador].defensa = int.Parse(Console.ReadLine());
                }
                // Este nos muestra que el usuario no quiso modificar las estadisticas del pokemon 
                else if (respuesta == "n" || respuesta == "N")
                {
                    System.Console.WriteLine("Staks no modificadas");
                }
            }

            //si el pokemon actual del usuario esta vivo le permite atacar o no si no quiere
            if (equipos[0, PokemonActualEntrenador].estaVivo == true)
            {
                System.Console.WriteLine("Turno del Entrenador");
                Console.Write("¿Atacar? (s/n): ");
                string accion = Console.ReadLine();

                if (accion == "s" || accion == "S") //atacas
                {
                    int daño = equipos[0, PokemonActualEntrenador].ataque - equipos[1, PokemonActualCPU].defensa;
                    int dañosincritico = daño;

                    if (daño < 1) //si el ataque es menor a 1 se establece que el minimo sea 1
                    {
                        int dañominimo = 1;
                        daño = dañominimo;
                    }

                    if (daño > 50) //si el ataque es mas de 50 se establece que el maximo sea 50
                    {
                        int dañomaximo = 50;
                        daño = dañomaximo;
                    }

                    int numeroAleatorio = random.Next(0, 100);

                    if (numeroAleatorio < 15) //aqui si el numero aleatorio que nos da la variable de arriba es menor a 15 es decir, el 15% estrara aqui y hara un daño critico
                    {
                        dañocritico = daño * 2;
                        daño = dañocritico;
                        x = 2;
                    }
                    else if (numeroAleatorio > 15) //si no es critico igualo el daño critico a daño para que sea el valo x1 y poder printar bien en la variable de las estadisticas
                    {
                        dañocritico = daño;
                    }

                    equipos[1, PokemonActualCPU].vida = equipos[1, PokemonActualCPU].vida - (int)daño; //aqui se le resta la vida al PCU

                    System.Console.WriteLine(equipos[0, PokemonActualEntrenador].nombre + " ataca a " + equipos[1, PokemonActualCPU].nombre + " ! Daño inflingido: " + dañosincritico + " ¡Golpe crítico! (x" + x + ") " + equipos[1, PokemonActualCPU].nombre + " ha recibido " + dañocritico + " de daño");

                }

                //si no atacas te rinde y sale de la partida automaticamente
                else if (accion == "n" || accion == "N")
                {
                    Console.WriteLine("¡Te has rendido! La CPU gana.");
                    combateActivo = false;
                    break;
                }

                //si teclea otra letra hace la funcion de como si la accion fuera s y hace lo mismo
                else
                {
                    int daño = equipos[0, PokemonActualEntrenador].ataque - equipos[1, PokemonActualCPU].defensa;
                    int dañosincritico = daño;

                    if (daño < 1)
                    {
                        int dañominimo = 1;
                        daño = dañominimo;
                    }

                    if (daño > 50)
                    {
                        int dañomaximo = 50;
                        daño = dañomaximo;
                    }

                    int numeroAleatorio = random.Next(0, 100);

                    if (numeroAleatorio < 15)
                    {
                        dañocritico = daño * 2;
                        daño = dañocritico;
                        x = 2;
                    }
                    else if (numeroAleatorio > 15)
                    {
                        dañocritico = daño;
                    }

                    equipos[1, PokemonActualCPU].vida = equipos[1, PokemonActualCPU].vida - (int)daño;

                    System.Console.WriteLine(equipos[0, PokemonActualEntrenador].nombre + " ataca a " + equipos[1, PokemonActualCPU].nombre + " ! Daño inflingido: " + dañosincritico + " ¡Golpe crítico! (x" + x + ") " + equipos[1, PokemonActualCPU].nombre + " ha recibido " + dañocritico + " de daño");
                }

                // verifica Si el Pokémon enemigo sigue con vida 
                if (equipos[1, PokemonActualCPU].vida <= 0)
                {
                    equipos[1, PokemonActualCPU].estaVivo = false; //si es menor o igual a 0 se hace false
                    equipos[1, PokemonActualCPU].vida = 0; //aqui la vida pasa a ser 0 para que en las estadisticas finales al mostrarse sean 0 si muere y no -x numero
                    System.Console.WriteLine("El pokemon " + equipos[1, PokemonActualCPU].nombre + " ha sido derrotado");
                    PokemonActualCPU++; //aumento el numero para pasar al siguiente pokemon
                }
            }


            //si los tres pokemones estan muertos el combate activo psa a ser falso para parar el bucle y se iguala a 2 el pokemon actual para evitar que siga buscando una coordenada en la matriz que no existe el siguiente codigo de ataque
            if (equipos[1, 0].estaVivo == false && equipos[1, 1].estaVivo == false && equipos[1, 2].estaVivo == false)
            {
                combateActivo = false;
                PokemonActualCPU = 2;
            }


            //ataque de cpu

            if (equipos[1, PokemonActualCPU].estaVivo == true)
            {
                System.Console.WriteLine("Turno del PCU");

                //el mismo sistema de ataque que el entrenador/usuario
                int daño = equipos[1, PokemonActualCPU].ataque - equipos[0, PokemonActualEntrenador].defensa;
                int dañosincritico = daño;

                if (daño < 1)
                {
                    int dañominimo = 1;
                    daño = dañominimo;
                }

                if (daño > 50)
                {
                    int dañomaximo = 50;
                    daño = dañomaximo;
                }

                int numeroAleatorio = random.Next(0, 100);

                if (numeroAleatorio < 15)
                {
                    dañocritico = 0;
                    dañocritico = daño * 2;
                    daño = dañocritico;
                    x = 2;
                }
                else if (numeroAleatorio > 15)
                {
                    dañocritico = daño;
                }

                equipos[0, PokemonActualEntrenador].vida = equipos[0, PokemonActualEntrenador].vida - (int)daño;


                System.Console.WriteLine(equipos[1, PokemonActualCPU].nombre + " ataca a " + equipos[0, PokemonActualEntrenador].nombre + " ! Daño inflingido: " + dañosincritico + " ¡Golpe crítico! (x" + x + ") " + equipos[0, PokemonActualEntrenador].nombre + " ha recibido " + dañocritico + " de daño");
            }

            //verifica Si el Pokémon del jugador sigue con vida
            if (equipos[0, PokemonActualEntrenador].vida <= 0)
            {
                equipos[0, PokemonActualEntrenador].estaVivo = false;
                equipos[0, PokemonActualEntrenador].vida = 0;
                System.Console.WriteLine("El pokemon " + equipos[0, PokemonActualEntrenador].nombre + " ha sido derrotado");
                PokemonActualEntrenador++;
            }

            //si los tres pokemones estan muertos el combate activo psa a ser falso para parar el bucle
            if (equipos[0, 0].estaVivo == false && equipos[0, 1].estaVivo == false && equipos[0, 2].estaVivo == false)
            {
                combateActivo = false;
            }

            //si alguno de los equipos del entrenador o el CPU mueren sacamos mensaje final mas estadisticas 
            if (combateActivo == false)
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine(" FIN DEL COMBATE");
                Console.WriteLine("=================================");
                Console.WriteLine();
                Console.WriteLine("===== Estadisticas finales =====");

                // printamos cada pokemon con sus estadisticas
                for (int i = 0; i < equipos.GetLength(1); i++)
                {
                    System.Console.WriteLine(equipos[0, i].nombre + " HP: " + equipos[0, i].vida + "/" + equipos[0, i].vidaMaxima + " ATQ: " + equipos[0, i].ataque + " | DEF: " + equipos[0, i].defensa);
                    System.Console.WriteLine(equipos[1, i].nombre + " HP: " + equipos[1, i].vida + "/" + equipos[1, i].vidaMaxima + " ATQ: " + equipos[1, i].ataque + " | DEF: " + equipos[1, i].defensa);
                }

                // saca por pantalla todos los pokemones que recorriendo la matriz tengan el estavivo en true
                System.Console.WriteLine("===== Pokemos que han sobrevivdo =====");
                for (int i = 0; i < equipos.GetLength(1); i++)
                {
                    if (equipos[0, i].estaVivo == true)
                    {
                        Console.WriteLine(equipos[0, i].nombre);

                    }

                    else if (equipos[1, i].estaVivo == true)
                    {
                        Console.WriteLine(equipos[1, i].nombre);

                    }

                }

            }

            numerodeturno++; // cada turno que pasa va aumentando 1 mas
        }
    }
    struct Pokemon
    {
        public string nombre;
        public string tipo;
        public int vida;
        public int vidaMaxima;
        public int ataque;
        public int defensa;
        public bool estaVivo;
    }
}