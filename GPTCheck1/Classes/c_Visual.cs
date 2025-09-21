using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPTCheck1.Classes
{
    public class c_Visual
    {
        private byte deck_size = 9;
        public void paint_desk()
        {

            int[] krestiki = new int[deck_size];
            Console.WriteLine("Нумерация клеток игрового поля");

            for (int i = 0; i < deck_size; i++)
            {
                krestiki[i] = i + 1;

            }



            for (int i = 0; i < krestiki.Length; i++)
            {
                int conter = i + 1;
                Console.Write(krestiki[i] + " | ");
                if (conter % 3 == 0)
                {

                    Console.Write("\n----------\n");
                }


            }

        }

        public void Paint_Current_Deck(char[] current_d) // Метод для отображения текущего состояния игрового поля
        {
           
            Console.WriteLine("Текущее состояние игрового поля");

            for (int i = 0; i < current_d.Length; i++)
            {
                
                Console.Write(current_d[i] + " | ");
                if ((i+1) % 3 == 0)
                {

                    Console.WriteLine("\n----------");
                }


            }
        }

    }

}


