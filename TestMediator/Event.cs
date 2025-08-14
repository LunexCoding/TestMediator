using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace TestMediator
{
    // Базовый класс для всех событий
    public abstract class EventBase
    {
        protected readonly Dictionary<int, Delegate> listeners = new Dictionary<int, Delegate>();
        private int nextListenerId = 0;

        protected int GetNextId()
        {
            return nextListenerId++;
        }

        public void Unsubscribe(int listenerId)
        {
            listeners.Remove(listenerId);
        }
    }

    // Класс для события без параметров
    public class Event : EventBase
    {
        public int Subscribe(Action listener)
        {
            int id = GetNextId();
            listeners[id] = listener;
            return id;
        }

        public void Invoke()
        {
            // Создаем копию, чтобы избежать проблем при отписке во время вызова
            var currentListeners = new List<Delegate>(listeners.Values);
            foreach (Action listener in currentListeners)
            {
                listener?.Invoke();
            }
        }
    }

    // Класс для события с одним параметром
    public class Event<T> : EventBase
    {
        public int Subscribe(Action<T> listener)
        {
            int id = GetNextId();
            listeners[id] = listener;
            return id;
        }

        public void Invoke(T param)
        {
            var currentListeners = new List<Delegate>(listeners.Values);
            foreach (Action<T> listener in currentListeners)
            {
                listener?.Invoke(param);
            }
        }
    }

    // Класс для события с двумя параметрами
    public class Event<T1, T2> : EventBase
    {
        public int Subscribe(Action<T1, T2> listener)
        {
            int id = GetNextId();
            listeners[id] = listener;
            return id;
        }

        public void Invoke(T1 param1, T2 param2)
        {
            var currentListeners = new List<Delegate>(listeners.Values);
            foreach (Action<T1, T2> listener in currentListeners)
            {
                listener?.Invoke(param1, param2);
            }
        }
    }
}
