// 

using GPTCheck1.Classes;


Rules rules = new Rules();
c_Visual visual = new c_Visual();
AI_player aI = new AI_player();
fst_player player = new fst_player();


main_menu();
void main_menu()
{
    Console.WriteLine("Добро пожаловать в игру Крестики-Нолики! \n" +
        "1. Для начала новой игры нажмите 1 \n" +
        "0. Для выхода из игры нажмите 0 \n");
    try
    {
        byte menu_nav = Convert.ToByte(Console.ReadLine());
        if (menu_nav < 2 && menu_nav >= 0)
        {
            switch (menu_nav)
            {
                case 1:
                    {
                        Console.WriteLine("Начинаем новую игру!");
                        sub_menu();
                        break;
                    }
                case 0:
                    {
                        Console.WriteLine("Выход из игры");
                        break;
                    }
                default:
                    Console.WriteLine("Дефолт");
                    break;
            }
        }
        else { Console.WriteLine("Введите значения 1 или 0"); main_menu(); }
    }
    catch
    {
        Console.WriteLine("Мы словили ИСКЛЮЧЕНИЕ(. Запускай снова");
        main_menu();
    }
    finally { Console.WriteLine("GGs"); }
}

void sub_menu() //Это подменю дает варианты сделать ход(для игрока), посмотреть поле и выйти из игры
{
    char[] test = new char[9];
    int size = 0;
    Random rnd = new Random();
    int token = rnd.Next(1,2);
    char[]  symbols = new char[2] {'X','O'};

    size = aI.valid_size(test);
    aI.met_valid_pos(size);


    Console.WriteLine("1. Для хода нажмите 1 \n" +
        "2. Для вывода базового вида поля нажмите 2 \n" +
        "3. Для отображения текущего состояния игрового поля нажмите 3\n" +
        "0. Для выхода нажмите 0 \n");
    int game_win  = rules.win_game(test);
    try
    {
        if (game_win == 0) { Console.WriteLine("Игра продолжается"); } 
        else if (game_win == 1) { Console.WriteLine("Победил игрок!"); return; } 
        else if (game_win == 2) { Console.WriteLine("Победил AI!"); return; }
        byte menu_nav = Convert.ToByte(Console.ReadLine());
        if (menu_nav < 4 && menu_nav >= 0)
        {

            switch (menu_nav)
            {
                case 1:
                    {
                        Console.WriteLine("Сделать ход");
                        if (token == 1) 
                        {
                            Console.Write("Выберите ячейку для хода");
                            int pl_pos = player.choose_pos(Convert.ToInt16(Console.ReadLine()));
                            rules.PlayerMoveCheck(pl_pos, aI.met_valid_pos(test));
                        }
                        sub_menu();
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("Вариант 2 позволяет вывести игровое поле с нумерацией клеток");
                        visual.paint_desk();
                        sub_menu();
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("Вариант 3 позволяет вывести текущее состояние игрового поля");
                        visual.Paint_Current_Deck(test);
                        sub_menu();
                        break;
                    }
                case 0:
                    {
                        Console.WriteLine("Выход из игры");
                        break;
                    }
                default:
                    Console.WriteLine("Дефолт");
                    break;
            }
        }
        else { Console.WriteLine("Введите значения 1, 2, 3 или 0"); sub_menu(); }
    }
    catch
    {
        Console.WriteLine("Мы словили ИСКЛЮЧЕНИЕ(. Запускай снова");
        sub_menu();

    }
    finally { Console.WriteLine("GGs"); }



}

