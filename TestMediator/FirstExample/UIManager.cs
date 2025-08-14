using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.FirstExample
{
    public class UIManager
    {
        private int subscriptionId;

        public void Subscribe(Game game)
        {
            // Подписываемся на событие и сохраняем ID
            subscriptionId = game.OnScoreUpdated.Subscribe(HandleScoreUpdate);
            Console.WriteLine("UIManager подписался на событие OnScoreUpdated.");
        }

        public void Unsubscribe(Game game)
        {
            // Отписываемся по ID
            game.OnScoreUpdated.Unsubscribe(subscriptionId);
            Console.WriteLine("UIManager отписался.");
        }

        private void HandleScoreUpdate(int score, string name)
        {
            Console.WriteLine($"UI ОБНОВЛЕН: Игрок {name} набрал {score} очков.");
        }
    }
}
