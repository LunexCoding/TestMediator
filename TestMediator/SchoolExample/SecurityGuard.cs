using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.SchoolExample
{
    // нужно ли ему подписываться на school.OnLunchTimeStarted ?
    // или просто из school.StartLunch можно вызывать ArriveAtDiningRoom как сделано сейчас
    public class SecurityGuard
    {
        public string Name { get; }
        public bool IsPresentInDiningRoom { get; private set; } = false;
        public bool IsSchoolClosed { get; private set; } = false;

        public SecurityGuard(string name)
        {
            Name = name;
        }

        public void ArriveAtDiningRoom()
        {
            IsPresentInDiningRoom = true;
            Console.WriteLine($"Охранник {Name}: Прибыл в столовую. Можно открывать.");
        }

        public void LeaveDiningRoom()
        {
            IsPresentInDiningRoom = false;
            Console.WriteLine($"Охранник {Name}: Ушел из столовой.");
        }

        public void CloseSchoolAndGoHome()
        {
            IsPresentInDiningRoom = false; // Уходит из столовой
            IsSchoolClosed = true;
            Console.WriteLine($"Охранник {Name}: Проверил все классы и закрыл школу. Иду домой.");
        }
    }
}
