using System;

namespace TestConsoleApp
{
    public class ClsSpecialClass
    {
        
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        
        
        public ClsSpecialClass()
        {
            Id = -1;
            Name = string.Empty;
            Age = 0;
        }
        
        public ClsSpecialClass(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        
        public void PrintInfo()
        {
            Console.WriteLine(this.Name + "'s Info");
            Console.WriteLine(this.Id);
            Console.WriteLine(this.Name);
            Console.WriteLine(this.Age);
        }
        
    }
}