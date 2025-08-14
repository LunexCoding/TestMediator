using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.SecondExample
{
    public class ScoreSubscriber
    {
        public void Subscribe(GamePublisher publisher)
        {
            // Подписываемся на событие с помощью оператора +=
            publisher.OnScoreUpdatedWithAction += HandleScoreUpdate;
            Console.WriteLine("ScoreSubscriber подписался на событие.");
        }

        public void Unsubscribe(GamePublisher publisher)
        {
            // Отписываемся с помощью оператора -=
            publisher.OnScoreUpdatedWithAction -= HandleScoreUpdate;
            Console.WriteLine("ScoreSubscriber отписался.");
        }

        private void HandleScoreUpdate(int score, string name)
        {
            Console.WriteLine($"ПОДПИСЧИК: Игрок {name} теперь имеет {score} очков.");
        }
    }
}
