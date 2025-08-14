using System;
using TestMediator.FirstExample;
using TestMediator.SchoolExample;
using TestMediator.SecondExample;

public class HelloWorld
{
    //public static void Main(string[] args)
    //{
    //    // Пример Александра
    //    //var game = new Game();
    //    //var ui = new UIManager();

    //    //ui.Subscribe(game);
    //    //game.UpdateScore(100, "PlayerOne");

    //    //ui.Unsubscribe(game);
    //    //game.UpdateScore(200, "PlayerOne"); // Это сообщение уже не будет обработано UIManager



    //    // альтернатива походу, от джемини
    //    var publisher = new GamePublisher();
    //    var subscriber = new ScoreSubscriber();

    //    subscriber.Subscribe(publisher);
    //    publisher.UpdateScore(150, "PlayerTwo");

    //    subscriber.Unsubscribe(publisher);
    //    publisher.UpdateScore(300, "PlayerTwo"); // Этот вызов не будет обработан
    //}

    public static void Main(string[] args)
    {
        var school = new School();
        var schedule = new Schedule(school);

        // Создаём классы
        var firstClass = new Classroom("9-А", lessons: new List<string> { "Алгебра", "Геометрия" });
        var secondClass = new Classroom("10-Б", lessons: new List<string> { "История" });

        // Добавляем классы в школу
        school.AddClassroom(firstClass);
        school.AddClassroom(secondClass);

        // Создаём студентов
        var student1 = new Student("Иван Петров", WantsToEat: false);
        var student2 = new Student("Мария Сидорова");
        var student3 = new Student("Алексей Иванов");
        var student4 = new Student("Олег Карпов", IsInSchool: false);

        // Распределяем студентов по классам
        firstClass.AddStudent(student1);
        firstClass.AddStudent(student2);
        secondClass.AddStudent(student3);
        secondClass.AddStudent(student4);
        Console.WriteLine();

        // Запускаем уроки
        Console.WriteLine("Начало дня");
        Console.WriteLine();

        schedule.BeginNextLesson();
        schedule.EndCurrentLesson();
        Console.WriteLine();

        // Обед
        // если столовая почему-то закрыта например
        // school.DiningRoom.UnsubcrideToSchoolEvents(school); 
        schedule.StartLunch();
        schedule.EndLunch();
        Console.WriteLine();

        schedule.BeginNextLesson();
        Console.WriteLine();

        Console.WriteLine("Конец дня");
        schedule.EndAllLessons();
    }

}













