using System.Net.Mail;

namespace ConsoleApp47
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Device smartphone = new SmartPhone("Apple","Apple");
            smartphone.StartDevice();
            smartphone.DisplayInfo();
            
        }
    }

    public interface IConnectable
    {
        void ConnectToWifi();
        void DisconnectWifi();
    }
    public abstract class Device
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Model: {Model}");
        }
        public abstract void StartDevice();
    }

    public class SmartPhone : Device, IConnectable
    {
        public SmartPhone(string brand, string model)
        {
            Brand = brand;
            Model = model;
        }
        public override void StartDevice()
        {
            Console.WriteLine("This is StartDevice!");
        }
        public void ConnectToWifi()
        {
            Console.WriteLine("Smartphone is connect wifi");
        }
        public void DisconnectWifi()
        {
            Console.WriteLine("Smartphone is disconnect");
        }

    }

    public class SmartWatch : Device, IConnectable
    {
        public SmartWatch(string brand, string model)
        {
            Brand = brand;
            Model = model;
        }
        public override void StartDevice()
        {
            Console.WriteLine("This is StartDevice!");
        }
        public void ConnectToWifi()
        {
            Console.WriteLine("Smartwatch is connect wifi");
        }
        public void DisconnectWifi()
        {
            Console.WriteLine("Smartwatch is disconnect");
        }

    }
}
