using System;

namespace DevicesApp
{
    public class Device
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Device(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Звук: [Невідомий звук пристрою]");
        }

        public void Show()
        {
            Console.WriteLine($"Назва пристрою: {Name}");
        }

        public void Desc()
        {
            Console.WriteLine($"Опис: {Description}");
        }
    }

    public class Kettle : Device
    {
        public Kettle(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Звук: Шшшшш-свист! (Чайник закипів)");
        }
    }

    public class Microwave : Device
    {
        public Microwave(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Звук: Ммммм... Дзінь! (Їжа розігріта)");
        }
    }

    public class Car : Device
    {
        public Car(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Звук: Врррум-врррум! Бі-біп!");
        }
    }

    public class Steamboat : Device
    {
        public Steamboat(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Звук: Ту-ту-у-у-у! (Гудок пароплава)");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Device[] devices = new Device[]
            {
                new Kettle("Tefal", "Електричний чайник з контролем температури, об'єм 1.7 л."),
                new Microwave("Samsung", "Мікрохвильова піч із функцією гриля, потужність 800 Вт."),
                new Car("Toyota Camry", "Легковий автомобіль, седан, бензиновий двигун 2.5 л."),
                new Steamboat("Борисфен", "Великий річковий пасажирський пароплав з каютами.")
            };

            foreach (var device in devices)
            {
                device.Show();
                device.Desc();
                device.Sound();
                Console.WriteLine(new string('-', 50));
            }

            Console.ReadLine();
        }
    }
}