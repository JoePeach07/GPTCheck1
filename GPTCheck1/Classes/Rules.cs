using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Метод проверки занятости поля для хода игрока
// Правило победы игрока или AI (внести победные комбинации)
// Актуализация состояния игрового поля и передача этих данных классу c_Visual. После хода доска должна выводдиться автоматически (без команды меню)
// 

namespace GPTCheck1.Classes
{
    internal class Rules
    {
        private int ret_pos = 0;
        private char[] game_deck = new char[9]; // Локальная копия игрового поля

        public int PlayerMoveCheck(int pos, int[]free_pos)
        {
            foreach (int i in free_pos) 
            {
                if (i == pos) { ret_pos = pos; } else { ret_pos = 404; }
            }
            return ret_pos;
        }

        public void Update_Deck(char[] current_deck, int pos, char symb) // Метод для обновления состояния игрового поля
        {
            for (int i = 0; i < current_deck.Length; i++)
            {
                game_deck[i] = current_deck[i];
            }
            game_deck[pos-1] = symb; // -1 потому что pos это номер ячейки на поле, а не индекс массива
        }

        public int win_game(char[] currend_dec)
        {
            int win = 0;
            if ((currend_dec[0] == 'X' && currend_dec[1] == 'X' && currend_dec[2] == 'X') ||
                (currend_dec[3] == 'X' && currend_dec[4] == 'X' && currend_dec[5] == 'X') ||
                (currend_dec[6] == 'X' && currend_dec[7] == 'X' && currend_dec[8] == 'X') ||
                (currend_dec[0] == 'X' && currend_dec[3] == 'X' && currend_dec[6] == 'X') ||
                (currend_dec[1] == 'X' && currend_dec[4] == 'X' && currend_dec[7] == 'X') ||
                (currend_dec[2] == 'X' && currend_dec[5] == 'X' && currend_dec[8] == 'X') ||
                (currend_dec[0] == 'X' && currend_dec[4] == 'X' && currend_dec[8] == 'X') ||
                (currend_dec[2] == 'X' && currend_dec[4] == 'X' && currend_dec[6] == 'X'))
            {
                win = 1; // Победа игрока
            }
            else if (
                (currend_dec[0] == 'O' && currend_dec[1] == 'O' && currend_dec[2] == 'O') ||
                (currend_dec[3] == 'O' && currend_dec[4] == 'O' && currend_dec[5] == 'O') ||
                (currend_dec[6] == 'O' && currend_dec[7] == 'O' && currend_dec[8] == 'O') ||
                (currend_dec[0] == 'O' && currend_dec[3] == 'O' && currend_dec[6] == 'O') ||
                (currend_dec[1] == 'O' && currend_dec[4] == 'O' && currend_dec[7] == 'O') ||
                (currend_dec[2] == 'O' && currend_dec[5] == 'O' && currend_dec[8] == 'O') ||
                (currend_dec[0] == 'O' && currend_dec[4] == 'O' && currend_dec[8] == 'O') ||
                (currend_dec[2] == 'O' && currend_dec[4] == 'O' && currend_dec[6] == 'O')) { win = 2; }
                return win;
        }
    }
}
