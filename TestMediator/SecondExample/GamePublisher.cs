using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.SecondExample
{
    public class GamePublisher
    {
        // 1. Объявляем делегат, который определяет сигнатуру методов-обработчиков
        // (Этот шаг можно пропустить и использовать встроенные Action/Func)
        public delegate void ScoreUpdatedHandler(int score, string playerName);

        // 2. Объявляем событие с использованием этого делегата (или Action)
        public event ScoreUpdatedHandler OnScoreUpdated;

        // Альтернативный, более частый вариант без объявления делегата - с помощью Action
        public event Action<int, string> OnScoreUpdatedWithAction;


        public void UpdateScore(int newScore, string playerName)
        {
            Console.WriteLine("...Обновляем счет в игре...");

            // 3. Вызываем событие, безопасно проверяя, есть ли подписчики
            // Оператор ?. (null-conditional) вызывает Invoke только если OnScoreUpdated не null.
            OnScoreUpdated?.Invoke(newScore, playerName);
            OnScoreUpdatedWithAction?.Invoke(newScore, playerName);
        }
    }
}
