using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.SchoolExample
{
    public class Student
    {
        public string Name { get; }
        public Classroom CurrentClassroom { get; private set; }
        public bool WantsToEat { get; set; }
        public bool IsInClass { get; set; }
        public bool IsInSchool { get; set; }

        public Student(string Name, bool IsInSchool = true, bool WantsToEat = true)
        {
            this.Name = Name;
            this.WantsToEat = WantsToEat;
            this.IsInSchool = IsInSchool;
            IsInClass = false;
        }

        // Прикрепляем студента к классу
        public void AssignToClassroom(Classroom classroom)
        {
            CurrentClassroom = classroom;
            Console.WriteLine($"{Name} зачислен в {classroom.Name}");
        }

        public void GoToLunch()
        {
            if (!IsInSchool)
            {
                return;
            }

            if (WantsToEat)
            {
                IsInClass = false;
                Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Иду в столовую.");
            }
            else
            {
                Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Я не голоден, остаюсь в классе.");
            }
        }

        public void ReturnToClassroom()
        {
            if (!IsInSchool)
            {
                return;
            }

            if (IsInClass)
            {
                Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Готов к уроку!");
            }
            else
            {
                IsInClass = true;
                Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Иду в класс");
            }
            
        }


        public void OnLessonStarted()
        {
            if (!IsInSchool)
            {
                Console.WriteLine($"{Name} ({CurrentClassroom.Name}): сегодня отсутвует");
                return;
            }

            if (CurrentClassroom == null)
            {
                Console.WriteLine($"{Name}: Ошибка — не прикреплён к классу!");
                return;
            }

            if (IsInClass)
            {
                Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Готов к уроку!");
            }
            else
            {
                ReturnToClassroom();
                Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Готов к уроку!");
            }
        }

        public void OnLessonEnded()
        {
            if (!IsInSchool)
            {
                return;
            }

            if (CurrentClassroom == null)
            {
                Console.WriteLine($"{Name}: Ошибка — не прикреплён к классу!");
                return;
            }
            Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Урок окончен!");
        }

        public void OnAllLessonsEnded()
        {
            if (!IsInSchool)
            {
                return;
            }

            if (CurrentClassroom == null)
            {
                Console.WriteLine($"{Name}: Ошибка — не прикреплён к классу!");
                return;
            }
            Console.WriteLine($"{Name} ({CurrentClassroom.Name}): Идет домой");
            IsInSchool = false;
        }
    }
}
