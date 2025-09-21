using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPTCheck1.Classes
{
    internal class Player
    {
        public virtual  int choose_pos (int deck_pos) { return deck_pos; }
    }

    // Для игрока есть только 1 метод - выбор ячейки для хода
    class fst_player : Player
    {
        public override int choose_pos(int deck_pos)
        {
            return choose_pos(deck_pos);
        }
    }

    
    class AI_player : Player
    {
        
        private char[] loc_game_deck = new char[9]; // Массив, который представляет референс игрового поля.
        private  int size; // Переменная, задающая размерность списка valid_pos
        private int standart_dec_size = 9;

        private List<int> valid_pos; 
        //Массив, размерностью size, собирает в себя все возможные позиции для хода AI 
        //Массив получает значения индекса свободной ячейки, увеличивает их на 1 чтобы можно было выбирать позицию на игровой доске, а не индекс самой ячейки.

        public AI_player()
        {
            valid_pos = new List<int>(); // Инициализация пустого списка (конструктор)
        }

        public int valid_size(char [] game_deck) // Метод задает занчение size для указания размерности массива valid_pos
        {
            for (int i = 0; i < game_deck.Length; i++)
            {
                loc_game_deck[i] = game_deck[i];
                
                if (game_deck[i] == '\0')
                {
                    size++;
                }
            }
            
            return size;

        }
        
        public void get() 
        {
            Console.WriteLine("size " + size);
            for (int i = 0; i < valid_pos.Count; i++)
            {
                Console.WriteLine("valid_pos " + valid_pos[i]);
            }
        }                                        
        public void met_valid_pos(int size) 
        {
            int n = 0;
            for (int i = 0; i < standart_dec_size; i++) // Наполнение массива значениями, которые отражают доступные ячейки для хода
            {
                if (loc_game_deck[i] == '\0')
                {
                    valid_pos.Add(i + 1);
                    n++;
                }
            }
           
        }


        public int rand_pos() // Метод выбирает рандомное значение из массива valid_pos и возвращает выбранное значение
        {
            Random random = new Random();

            byte choose = Convert.ToByte (valid_pos[random.Next(0,valid_pos.Count)]) ;
            Console.WriteLine("Я хожу на клетку " + choose);
            return choose;
        }
        

    }
}
// Запрет на переопределение знаяения ячейки с X или O так же в классе rules
// до выбора ячейки AI проверка свободных позиций в мклассе rules 
// Реализовать метод выбора поля для хода AI в одну из свободных ячеек
// Реализовать токен очередности хода игроков или игрока vs AI