using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.FirstExample
{
    public class Game
    {
        // Событие, которое отправляет счет и имя игрока
        public Event<int, string> OnScoreUpdated { get; } = new Event<int, string>();

        public void UpdateScore(int newScore, string playerName)
        {
            Console.WriteLine("...Обновляем счет в игре...");
            // Вызываем событие для всех подписчиков
            OnScoreUpdated.Invoke(newScore, playerName);
        }
    }
}
