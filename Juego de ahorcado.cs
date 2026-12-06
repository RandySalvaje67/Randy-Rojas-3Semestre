using System;
class Program
{
    static void Main()
    {
    string palabra = "Lucia";
    char[] letras = { '_', '_', '_', '_', '_' };
    int vidas = 6;
    char letra;
    bool encontrada;
    Console.WriteLine("=====JUEGO DE AHORCADO=====");
      while (vidas > 0)
        {
          Console.WriteLine("\nPalabra: ");
          for (int i = 0; i < letras.Length; i++)
            {
                Console.Write(letras[i] + " ");
            }
          Console.WriteLine("\nVidas restantes: " + vidas);
          Console.Write("\nIngresa una letra: ");
          letra = char.ToLower(char.Parse(Console.ReadLine()));
          encontrada = false;
          for (int i = 0; i < palabra.Length; i++)
            {
              if (char.ToLower(palabra[i]) == letra)
                {
                    letras[i] = palabra[i];
                    encontrada = true;
                }
            }
            if (encontrada == false)
            {
                vidas--;
                Console.WriteLine("Letra incorrecta");
            }
            else
            {
                Console.WriteLine("Letra correcta");
            }
            bool completo = true;
            for (int i = 0; i < letras.Length; i++)
            {
                if (letras[i] == '_')
                {
                    completo = false;
                }
            }
            if (completo == true)
            {
                break;
            }
        }
        if (vidas > 0)
        {
          Console.WriteLine("\nHas ganado");
          Console.WriteLine("La palabra era: " + palabra);
        }
        else
        {
          Console.WriteLine("\nPerdiste");
          Console.WriteLine("La palabra era: " + palabra);
     
     
        }
   
    }
}

