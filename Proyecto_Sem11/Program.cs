using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;

namespace Proyecto_Sem11
{
    internal class Program
    {
        static string[] ListaCanciones = { "Agua Marina.mp3", "ACDC.mp3", "A Puro Dolor.mp3" };
        static void Main(string[] args)
        {
            mostrar();
        }
        static void mostrar()
        {
            for (int i = 0; i < ListaCanciones.Length; i++)
            {
                Console.WriteLine(ListaCanciones[i]);
                AudioFileReader cancionACTUAL = new AudioFileReader(ListaCanciones[i]);
                WaveOutEvent reproductor = new WaveOutEvent();
                reproductor.Init(cancionACTUAL);
                reproductor.Play();
                Console.ReadKey();
                reproductor.Stop();
            }
        }
    }
}
