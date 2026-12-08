using System;

namespace note777
{
    class Program
    {
        static int Main()
        {
            var employees = new List<string> { "Tom", "Sam", "Bob" };
            Stack<string> people = new Stack<string>(employees);
            /* очередь (стэк) - перебирается строго по порядку от первого верхнего
             до последнего нижнего. если стэк ограничен кол-вом записей, тут вступает 
            в работу принцип FIFO (first in, last out) - первый зашёл, последний вышел.
            */
            foreach (var person in people)
            {
                Console.WriteLine(person);
            }
            return 0;

            /*Clear - очищает
            Contains - проверяет наличие в стэке элемента и возвращает true при его наличии
            Push - добавляет элемент в верхушку стэка
            Pop - извлекает и возвращает первый элемент из стэка без его удаления
            Peek - просто возвращает первый элемент из стэка без его удаления
            */


            Dictionary<string, int> DictionaryDict = new Dictionary<string, int>();
            DictionaryDict.Add("acc-1", 10);
            DictionaryDict.Add("acc-2", 20);
            DictionaryDict.Remove("acc-2");
            var number = DictionaryDict["acc-1"];
            //название у значения -> КЛЮЧ : ЗНАЧЕНИЕ

            DictionaryDict["acc-1"] = 500;


            Dictionary<string, Note> Notes = new Dictionary<string, Note>();
            Dictionary<string, List<Student>> Groups = new Dictionary<string, List<Student>>();
            
        }

    }
        
        class Note()
        {
            public DateTime Date_Time = DateTime.Now;
            public string Bio { get; set; }
            public string Login_owner { get; set; }
        }


        class Student()
        {
            public string name { get; set; }
            public double mdl_grade { get; set; }
        }
}