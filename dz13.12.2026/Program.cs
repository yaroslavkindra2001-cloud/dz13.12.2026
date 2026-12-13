using System;
using System.Text;

namespace CarBuilder
{
    class Car
    {
        public string Name { get; }
        public string Body { get; set; } = "";
        public int Engine { get; set; }          
        public int Wheels { get; set; }   
        public string Transmission { get; set; } = "";

        public Car(string name)
        {
            Name = name;
        }

        public void Show()
        {
            Console.WriteLine($"Автомобіль: {Name}");
            Console.WriteLine($"  Корпус:  {Body}");
            Console.WriteLine($"  Двигун:  {Engine} к.с.");
            Console.WriteLine($"  Колеса:  R{Wheels}");
            Console.WriteLine($"  КПП:     {Transmission}");
            Console.WriteLine();
        }
    }

    abstract class CarBuilderBase
    {
        protected Car car;

        protected CarBuilderBase(string name)
        {
            car = new Car(name);
        }

        public abstract void BuildBody();
        public abstract void BuildEngine();
        public abstract void BuildWheels();
        public abstract void BuildTransmission();

        public Car GetResult() => car;
    }

    class DaewooLanosBuilder : CarBuilderBase
    {
        public DaewooLanosBuilder() : base("Daewoo Lanos") { }

        public override void BuildBody() => car.Body = "Седан";
        public override void BuildEngine() => car.Engine = 98;
        public override void BuildWheels() => car.Wheels = 13;
        public override void BuildTransmission() => car.Transmission = "5 Manual";
    }

    class FordProbeBuilder : CarBuilderBase
    {
        public FordProbeBuilder() : base("Ford Probe") { }

        public override void BuildBody() => car.Body = "Купе";
        public override void BuildEngine() => car.Engine = 160;
        public override void BuildWheels() => car.Wheels = 14;
        public override void BuildTransmission() => car.Transmission = "4 Auto";
    }

    class BmwX1Builder : CarBuilderBase
    {
        public BmwX1Builder() : base("BMW X1") { }

        public override void BuildBody() => car.Body = "Універсал";
        public override void BuildEngine() => car.Engine = 120;
        public override void BuildWheels() => car.Wheels = 16;
        public override void BuildTransmission() => car.Transmission = "4 Manual";
    }

    class HyundaiGetzBuilder : CarBuilderBase
    {
        public HyundaiGetzBuilder() : base("Hyundai Getz") { }

        public override void BuildBody() => car.Body = "Хетчбек";
        public override void BuildEngine() => car.Engine = 66;
        public override void BuildWheels() => car.Wheels = 13;
        public override void BuildTransmission() => car.Transmission = "4 Auto";
    }

    class Shop
    {
        public Car Construct(CarBuilderBase builder)
        {
            builder.BuildBody();
            builder.BuildEngine();
            builder.BuildWheels();
            builder.BuildTransmission();
            return builder.GetResult();
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Shop shop = new Shop();

            CarBuilderBase[] builders =
            {
                new DaewooLanosBuilder(),
                new FordProbeBuilder(),
                new BmwX1Builder(),
                new HyundaiGetzBuilder()
            };

            foreach (CarBuilderBase builder in builders)
            {
                Car car = shop.Construct(builder);
                car.Show();
            }
        }
    }
}