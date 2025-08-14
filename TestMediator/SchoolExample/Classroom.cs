using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.SchoolExample
{
    // мне кажется что он уж слишком много всего делает
    // я спрошивал у разных нейронок, все +- одно и то же отвечали
    // что так типо лучше что он будут своих студентов уведомлять
    // если делать через School то там типо слишком много ивентов будет,
    // производительность хуже, увеличивает связанность между School и Student
    // и это противоречит паттерну посредник, и придется переделывать,
    // но при этом если все таки студентов подписывать на ивенты School
    // то, можно будет задавать индивидуальное поведение
    public class Classroom
    {
        private School _school;

        public string Name { get; }
        private string _currentLesson;
        private List<Student> _students = new List<Student>();
        private List<string> _lessonsSchedule;

        public Classroom(string name, List<string> lessons)
        {
            Name = name;
            _lessonsSchedule = lessons;
        }

        // Добавляем студента в класс
        public void AddStudent(Student student)
        {
            _students.Add(student);
            student.AssignToClassroom(this);
        }

        // Реакция на сигналы от школы
        private void OnStartLesson()
        {
            if (_lessonsSchedule.Count > 0)
            {
                _currentLesson = _lessonsSchedule[0];;
                _lessonsSchedule.RemoveAt(0); // Удаляем урок из расписания

                Console.WriteLine($"{Name}: Начался урок '{_currentLesson}'");

                // Оповещаем всех студентов
                foreach (var student in _students)
                {
                    student.OnLessonStarted();
                }
            }
            else
            {
                Console.WriteLine($"{Name}: Расписание закончилось!");
                _currentLesson = null;

                UnsubscribeFromSchoolEvents(_school);

                foreach (var student in _students)
                {
                    student.OnAllLessonsEnded();
                }
            }
        }

        private void OnEndLesson()
        {
            if (string.IsNullOrEmpty(_currentLesson))
            {
                Console.WriteLine($"{Name}: Нет активного урока!");
                return;
            }

            Console.WriteLine($"{Name}: Урок '{_currentLesson}' завершён");
            _currentLesson = null;

            // Оповещаем всех студентов
            foreach (var student in _students)
            {
                student.OnLessonEnded();
            }  
        }

        private void OnAllLessonsEnded()
        {
            Console.WriteLine($"{Name}: Все уроки завершены!");
            _currentLesson = null;

            UnsubscribeFromSchoolEvents(_school);

            // Оповещаем всех студентов
            foreach (var student in _students)
            {
                student.OnAllLessonsEnded();
            }
            
        }

        private void OnStartLunch()
        {
            Console.WriteLine($"{Name}: Начался обед!");
            bool diningRoomIsOpen = _school.DiningRoom.IsOpen;

            if (!diningRoomIsOpen)
            { 
                Console.WriteLine($"{Name}: Столовая закрыта!");
                return;
            }

            foreach (var student in _students)
            {
                student.GoToLunch();
            }
        }

        // событие
        //private void OnEndLunch()
        //{
        //    Console.WriteLine($"{Name}: Обед закончился!");
        //    foreach (var student in _students)
        //    {
        //        student.ReturnToClassroom();
        //    }

        // если нужно задать порядок
        public void OnEndLunch()
        {
            Console.WriteLine($"{Name}: Обед закончился!");
            foreach (var student in _students)
            {
                student.ReturnToClassroom();
            }
        }

        public void SubscribeToSchoolEvents(School school)
        {
            _school = school;
            school.OnLessonStarted += OnStartLesson;
            school.OnLessonEnded += OnEndLesson;
            school.OnAllLessonsEnded += OnAllLessonsEnded;
            school.OnLunchTimeStarted += OnStartLunch;
            // school.OnLunchTimeEnded += OnEndLunch; // событие

        }

        public void UnsubscribeFromSchoolEvents(School school)
        {
            school.OnLessonStarted -= OnStartLesson;
            school.OnLessonEnded -= OnEndLesson;
            school.OnAllLessonsEnded -= OnAllLessonsEnded;
            school.OnLunchTimeStarted -= OnStartLunch;
            // school.OnLunchTimeEnded -= OnEndLunch; // событие
            _school = null;
        }
    }
}
