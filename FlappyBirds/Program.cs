using System;
using System.Collections.Generic;
using System.Threading;

class FlappyBird
{
    // Configuración del juego
    const int ANCHO = 50;
    const int ALTO = 25;
    const int GRAVEDAD = 1;
    const int SALTO = -3;
    const int ANCHO_TUBO = 6;
    const int ESPACIO_TUBO = 7; // Espacio entre tubos superior e inferior

    // Estado del juego
    static int birdY;
    static int birdX = 10;
    static int velocidadY = 0;
    static int puntuacion = 0;
    static int mejorPuntuacion = 0;
    static bool gameOver = false;
    static bool enMenu = true;
    static bool pausa = false;

    // Obstáculos (tuberías)
    static List<Tubo> tubos = new List<Tubo>();
    static int frameCount = 0;
    static Random random = new Random();

    // Fondo decorativo
    static List<(int x, int y)> nubes = new List<(int, int)>();

    class Tubo
    {
        public int X;
        public int AltoSuperior;
        public int AltoInferior;
        public bool pasado;

        public Tubo(int x)
        {
            X = x;
            // Generar altura aleatoria para el espacio entre tubos
            int minCentro = 5;
            int maxCentro = ALTO - ESPACIO_TUBO - 3;
            int espacioCentro = random.Next(minCentro, maxCentro);
            AltoSuperior = espacioCentro;
            AltoInferior = ALTO - espacioCentro - ESPACIO_TUBO - 1; // -1 por el suelo
            pasado = false;
        }
    }

    static void Main(string[] args)
    {
        Console.CursorVisible = false;
        try
        {
            Console.SetWindowSize(ANCHO + 2, ALTO + 6);
            Console.SetBufferSize(ANCHO + 2, ALTO + 6);
        }
        catch { }

        GenerarFondo();

        while (true)
        {
            if (enMenu)
            {
                MostrarMenu();
            }
            else
            {
                Jugar();
            }
        }
    }

    static void GenerarFondo()
    {
        // Generar nubes
        nubes.Clear();
        for (int i = 0; i < 6; i++)
        {
            nubes.Add((random.Next(0, ANCHO), random.Next(1, 10)));
        }
    }

    static void MostrarMenu()
    {
        Console.Clear();

        // Título
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine();
        Console.WriteLine("    ============================================");
        Console.WriteLine("         F L A P P Y   B I R D   C O N S O L E    ");
        Console.WriteLine("    ============================================");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("              +---------------------------+");
        Console.WriteLine("              |                           |");
        Console.WriteLine("              |   Presiona ESPACIO para   |");
        Console.WriteLine("              |        volar              |");
        Console.WriteLine("              |                           |");
        Console.WriteLine("              |   [ESPACIO] Saltar        |");
        Console.WriteLine("              |   [P] Pausa               |");
        Console.WriteLine("              |   [ESC] Salir             |");
        Console.WriteLine("              |                           |");

        if (mejorPuntuacion > 0)
        {
            Console.WriteLine($"              |   Mejor: {mejorPuntuacion,3}                |");
        }
        else
        {
            Console.WriteLine("              |                           |");
        }

        Console.WriteLine("              +---------------------------+");

        // Pájaro animado en el menú
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.SetCursorPosition(20, 16);
        Console.Write(">>>");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.SetCursorPosition(20, 17);
        Console.Write(" >");

        // Esperar input
        while (enMenu)
        {
            if (Console.KeyAvailable)
            {
                var tecla = Console.ReadKey(true);
                if (tecla.Key == ConsoleKey.Spacebar)
                {
                    enMenu = false;
                    InicializarJuego();
                    return;
                }
                else if (tecla.Key == ConsoleKey.Escape)
                {
                    Environment.Exit(0);
                }
            }
            Thread.Sleep(50);
        }
    }

    static void InicializarJuego()
    {
        birdY = ALTO / 2;
        velocidadY = 0;
        puntuacion = 0;
        gameOver = false;
        pausa = false;
        tubos.Clear();
        frameCount = 0;

        // Primer tubo
        tubos.Add(new Tubo(ANCHO + 5));
    }

    static void Jugar()
    {
        DateTime ultimoFrame = DateTime.Now;

        while (!gameOver)
        {
            ProcesarInput();

            if (!pausa)
            {
                ActualizarFisica();
                ActualizarTubos();
                VerificarColisiones();
                frameCount++;
            }

            Dibujar();

            // Control de FPS (~30 FPS)
            var tiempoFrame = DateTime.Now - ultimoFrame;
            int delay = Math.Max(0, 33 - (int)tiempoFrame.TotalMilliseconds);
            Thread.Sleep(delay);
            ultimoFrame = DateTime.Now;
        }

        // Game Over
        if (puntuacion > mejorPuntuacion)
            mejorPuntuacion = puntuacion;

        PantallaGameOver();
    }

    static void ProcesarInput()
    {
        while (Console.KeyAvailable)
        {
            var tecla = Console.ReadKey(true);

            switch (tecla.Key)
            {
                case ConsoleKey.Spacebar:
                    if (!pausa && !gameOver)
                    {
                        velocidadY = SALTO;
                    }
                    break;
                case ConsoleKey.P:
                    pausa = !pausa;
                    break;
                case ConsoleKey.Escape:
                    enMenu = true;
                    gameOver = true;
                    return;
            }
        }
    }

    static void ActualizarFisica()
    {
        // Aplicar gravedad
        velocidadY += GRAVEDAD;
        birdY += velocidadY;

        // Limitar velocidad terminal
        if (velocidadY > 4) velocidadY = 4;

        // Límites del mundo
        if (birdY < 0)
        {
            birdY = 0;
            velocidadY = 0;
        }
        if (birdY >= ALTO - 2) // -2 porque el pájaro ocupa 2 filas y hay suelo
        {
            birdY = ALTO - 2;
            gameOver = true;
        }
    }

    static void ActualizarTubos()
    {
        // Mover tubos
        foreach (var tubo in tubos)
        {
            tubo.X -= 1;
        }

        // Eliminar tubos fuera de pantalla
        tubos.RemoveAll(t => t.X + ANCHO_TUBO < 0);

        // Generar nuevos tubos cada 20 frames si hay espacio
        if (frameCount % 20 == 0)
        {
            bool puedeGenerar = true;
            foreach (var tubo in tubos)
            {
                if (tubo.X > ANCHO - 15)
                {
                    puedeGenerar = false;
                    break;
                }
            }

            if (puedeGenerar)
            {
                tubos.Add(new Tubo(ANCHO));
            }
        }

        // Verificar puntos (pasar tubo)
        foreach (var tubo in tubos)
        {
            if (!tubo.pasado && tubo.X + ANCHO_TUBO < birdX)
            {
                tubo.pasado = true;
                puntuacion++;
            }
        }
    }

    static void VerificarColisiones()
    {
        // El pájaro ocupa 2x2 aproximadamente
        int birdSizeX = 2;
        int birdSizeY = 1; // Solo la fila principal para colisión más justa

        foreach (var tubo in tubos)
        {
            // Verificar colisión con tubo
            if (birdX + birdSizeX > tubo.X && birdX < tubo.X + ANCHO_TUBO)
            {
                // Colisión con tubo superior
                if (birdY < tubo.AltoSuperior)
                {
                    gameOver = true;
                    return;
                }
                // Colisión con tubo inferior
                if (birdY + birdSizeY >= ALTO - tubo.AltoInferior - 1) // -1 por el suelo
                {
                    gameOver = true;
                    return;
                }
            }
        }
    }

    static void Dibujar()
    {
        // Crear buffer de pantalla
        char[,] buffer = new char[ALTO, ANCHO];
        ConsoleColor[,] colores = new ConsoleColor[ALTO, ANCHO];

        // Inicializar con cielo (espacios)
        for (int y = 0; y < ALTO; y++)
        {
            for (int x = 0; x < ANCHO; x++)
            {
                buffer[y, x] = ' ';
                colores[y, x] = ConsoleColor.Black;
            }
        }

        // Dibujar nubes (fondo)
        foreach (var nube in nubes)
        {
            if (nube.x >= 0 && nube.x < ANCHO && nube.y >= 0 && nube.y < ALTO)
            {
                buffer[nube.y, nube.x] = (char)176; // ░
                colores[nube.y, nube.x] = ConsoleColor.White;
                if (nube.x + 1 < ANCHO)
                {
                    buffer[nube.y, nube.x + 1] = (char)176;
                    colores[nube.y, nube.x + 1] = ConsoleColor.White;
                }
            }
        }

        // Dibujar tuberías
        foreach (var tubo in tubos)
        {
            // Tubo superior
            for (int y = 0; y < tubo.AltoSuperior; y++)
            {
                for (int x = 0; x < ANCHO_TUBO; x++)
                {
                    int px = tubo.X + x;
                    if (px >= 0 && px < ANCHO)
                    {
                        buffer[y, px] = (char)219; // █
                        // Borde del tubo
                        if (y == tubo.AltoSuperior - 1 || x == 0 || x == ANCHO_TUBO - 1)
                            colores[y, px] = ConsoleColor.DarkGreen;
                        else
                            colores[y, px] = ConsoleColor.Green;
                    }
                }
            }

            // Tubo inferior
            int inicioInferior = ALTO - tubo.AltoInferior - 1;
            for (int y = inicioInferior; y < ALTO - 1; y++)
            {
                for (int x = 0; x < ANCHO_TUBO; x++)
                {
                    int px = tubo.X + x;
                    if (px >= 0 && px < ANCHO && y >= 0 && y < ALTO)
                    {
                        buffer[y, px] = (char)219; // █
                        // Borde del tubo
                        if (y == inicioInferior || x == 0 || x == ANCHO_TUBO - 1)
                            colores[y, px] = ConsoleColor.DarkGreen;
                        else
                            colores[y, px] = ConsoleColor.Green;
                    }
                }
            }
        }

        // Dibujar suelo
        for (int x = 0; x < ANCHO; x++)
        {
            buffer[ALTO - 1, x] = '=';
            colores[ALTO - 1, x] = ConsoleColor.DarkYellow;
        }

        // Dibujar pájaro (asegurar que está dentro de límites)
        int birdDrawY = Math.Max(0, Math.Min(ALTO - 2, birdY));
        if (birdDrawY >= 0 && birdDrawY < ALTO - 1)
        {
            // Cuerpo del pájaro
            buffer[birdDrawY, birdX] = '>';
            colores[birdDrawY, birdX] = ConsoleColor.Yellow;

            if (birdX + 1 < ANCHO)
            {
                buffer[birdDrawY, birdX + 1] = '>';
                colores[birdDrawY, birdX + 1] = ConsoleColor.Yellow;
            }

            // Alas/cola
            if (birdDrawY + 1 < ALTO - 1)
            {
                buffer[birdDrawY + 1, birdX] = 'v';
                colores[birdDrawY + 1, birdX] = ConsoleColor.DarkYellow;
            }
        }

        // Renderizar buffer a pantalla
        Console.SetCursorPosition(0, 0);

        for (int y = 0; y < ALTO; y++)
        {
            for (int x = 0; x < ANCHO; x++)
            {
                Console.ForegroundColor = colores[y, x];
                Console.Write(buffer[y, x]);
            }
            Console.WriteLine();
        }

        // UI inferior
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("====================================================");
        Console.WriteLine($" Score: {puntuacion,3}    Best: {mejorPuntuacion,3}    [P]Pause  [ESC]Menu ");
        Console.WriteLine("====================================================");

        if (pausa)
        {
            Console.SetCursorPosition(ANCHO / 2 - 5, ALTO / 2);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("[ PAUSA ]");
        }
    }

    static void PantallaGameOver()
    {
        // Animación de parpadeo
        for (int i = 0; i < 3; i++)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(10, 8);
            Console.WriteLine("G A M E   O V E R");
            Thread.Sleep(200);
            Console.Clear();
            Thread.Sleep(100);
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine();
        Console.WriteLine("    +=======================================+");
        Console.WriteLine("    |                                       |");
        Console.WriteLine("    |          G A M E   O V E R            |");
        Console.WriteLine("    |                                       |");
        Console.WriteLine("    +=======================================+");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"              Puntuacion: {puntuacion}");
        if (puntuacion == mejorPuntuacion && puntuacion > 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("              !NUEVO RECORD!");
        }
        Console.WriteLine($"              Mejor: {mejorPuntuacion}");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("    +=======================================+");
        Console.WriteLine("    |     [ESPACIO] Reintentar              |");
        Console.WriteLine("    |     [M] Menu principal                |");
        Console.WriteLine("    |     [ESC] Salir                       |");
        Console.WriteLine("    +=======================================+");

        // Esperar input
        while (true)
        {
            if (Console.KeyAvailable)
            {
                var tecla = Console.ReadKey(true);
                if (tecla.Key == ConsoleKey.Spacebar)
                {
                    InicializarJuego();
                    return;
                }
                else if (tecla.Key == ConsoleKey.M)
                {
                    enMenu = true;
                    return;
                }
                else if (tecla.Key == ConsoleKey.Escape)
                {
                    Environment.Exit(0);
                }
            }
            Thread.Sleep(50);
        }
    }
}