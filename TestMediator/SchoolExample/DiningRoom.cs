using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace TestMediator.SchoolExample
{
    public class DiningRoom
    {
        public bool IsOpen { get; private set; } = false;

        public void SubcrideToSchoolEvents(School school)
        {
            school.OnLunchTimeStarted += Open;
            school.OnLunchTimeEnded += Close;
        }

        public void UnsubcrideToSchoolEvents(School school)
        {
            school.OnLunchTimeStarted -= Open;
            school.OnLunchTimeEnded -= Close;
        }

        public void Open()
        {
            IsOpen = true;
            Console.WriteLine("Столовая: открыта на обед");
        }

        public void Close()
        {
            IsOpen = false;
            Console.WriteLine("Столовая: Закрыта. Обед закончен.");
        }
    }
}
