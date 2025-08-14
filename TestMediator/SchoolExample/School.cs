using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.SchoolExample
{
    public class School : IDisposable
    {
        private List<Classroom> classrooms;
        public DiningRoom DiningRoom { get; }
        private SecurityGuard _securityGuard { get; set; }
        

        public event Action OnLessonEnded;
        public event Action OnLessonStarted;
        public event Action OnAllLessonsEnded;

        public event Action OnLunchTimeStarted;
        public event Action OnLunchTimeEnded;

        public School()
        {
            DiningRoom = new DiningRoom();
            DiningRoom.SubcrideToSchoolEvents(this);

            _securityGuard = new SecurityGuard("Василий");

            classrooms = new List<Classroom>();
        }

        public void AddClassroom(Classroom classroom)
        {
            if (!classrooms.Contains(classroom))
            {
                classrooms.Add(classroom);
                classroom.SubscribeToSchoolEvents(this);
            }
        }

        public void RemoveClassroom(Classroom classroom)
        {  
            if (classrooms.Contains(classroom))
            {
                classroom.UnsubscribeFromSchoolEvents(this);
                classrooms.Remove(classroom);
            }

        }

        public void BeginLesson()
        {
            Console.WriteLine($"Школа: Начался урок (звонок)");
            OnLessonStarted.Invoke();
        }

        public void EndLesson()
        {
            Console.WriteLine($"Школа: Урок закончился  (звонок)");
            OnLessonEnded.Invoke();
        }

        public void EndAllLessons()
        {
            Console.WriteLine("Школа: Все уроки закончены!");
            OnAllLessonsEnded.Invoke();
            _securityGuard.CloseSchoolAndGoHome();
        }

        public void StartLunch()
        {
            Console.WriteLine("Школа: Объявлено начало обеда");
            _securityGuard.ArriveAtDiningRoom();

            if (_securityGuard.IsPresentInDiningRoom)
            {
                Console.WriteLine($"Школа: Начался обед");
                OnLunchTimeStarted.Invoke();
            }
        }

        // событие
        //public void EndLunch()
        //{
        //    Console.WriteLine($"Школа: Обед завершен");
        //    OnLunchTimeEnded.Invoke();
        //    _securityGuard.LeaveDiningRoom();
        //}

        // если нужно задать порядок
        public void EndLunch()
        {
            Console.WriteLine($"Школа: Обед завершен");
            
            foreach(var classroom in classrooms)
            {
                classroom.OnEndLunch();
            }

            DiningRoom.Close();

            _securityGuard.LeaveDiningRoom();
        }

        public void Dispose()
        {
            foreach (var classroom in classrooms.ToList())
            {
                RemoveClassroom(classroom);
            }

            DiningRoom.UnsubcrideToSchoolEvents(this);

            Console.WriteLine("Школа закрыта.");
        }
    }
}
