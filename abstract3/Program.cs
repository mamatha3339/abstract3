using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstract3
{
    abstract class person
    {
        public string name;
        public int age;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
      
    public  void display()
        {
            Console.WriteLine("person name" + name);
            Console.WriteLine("person age" + age);
        }
        public abstract void role();
     }
     class student : person
    {
        int rollno;
        public void study()
        {
            Console.WriteLine("student is studing"); 
        }
        public override void role()
        {
            Console.WriteLine("student role is to study");
        }
    }
     class teacher:person
    {
        string subject;

        public teacher(string name,int age,string subject)
         
        {
            this.name = name;
            this.age = age;
            this.subject = subject;
        }
        public override void role()
        {
            Console.WriteLine("teacher role is to teach");
        }
        public void teach()
        {
            Console.WriteLine("teacher is teaching");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {

            student s = new student();
            s.display();
            s.role();
            s.study();

            Console.WriteLine("teachger deatils");
            teacher t = new teacher("ram",23,"telugu");
            t.teach();
            t.role();   




        }
    }
}
