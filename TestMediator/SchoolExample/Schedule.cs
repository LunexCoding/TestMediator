using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMediator.SchoolExample
{
    public class Schedule
    {
        private School _school;
        private int _currentLessonID;

        public Schedule(School school)
        {
            _school = school;
            _currentLessonID = 1;
        }

        public void BeginNextLesson()
        {
            Console.WriteLine($"Расписание: Настало время следующего урока ({_currentLessonID})");
            _school.BeginLesson();
        }


        // Завершаем текущий урок
        public void EndCurrentLesson()
        {
            _school.EndLesson();
            _currentLessonID++;
        }

        // Завершаем все уроки (например, конец учебного дня)
        public void EndAllLessons()
        {
            _school.EndAllLessons();
        }

        public void StartLunch()
        {
            _school.StartLunch();
        }

        public void EndLunch()
        {
            _school.EndLunch();
        }
    }
}
