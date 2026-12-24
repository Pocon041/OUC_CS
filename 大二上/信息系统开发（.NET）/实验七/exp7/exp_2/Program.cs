/*
定义磁盘类Disk及其派生类HardDisk(硬盘)、Flash(闪盘)和CDROM(光盘)，在其中定义记录磁盘容量的属性，
	并通过虚拟方法和重写方法来模拟对磁盘内容的写入和删除。
实验分析：根据题目要求，使用控制台程序设计实现类结构，
	父类(基类)中的写入和删除是虚方法 virtual，派生类中的是重写（重载）override方法。
*/

namespace FileExplorer
{
	public class Disk
	{
		//public double capacity {  get; set; }
		public virtual void Write() {; }
		public virtual void Delete() {; }
	}

	public class HardDisk : Disk
	{
		//public new double capacity;
		public double capacity;
		public HardDisk(double capacity) { this.capacity = capacity; }
		public override void Write() 
		{
            Console.Write("Memory：");
            string input = Console.ReadLine();
            double memory = Convert.ToDouble(input);
            this.capacity -= memory;
            Console.WriteLine($"HardDisk空间减少{memory}MB");
        }
		public override void Delete() 
		{
            Console.Write("Memory：");
            string input = Console.ReadLine();
            double memory = Convert.ToDouble(input);
            this.capacity += memory;
            Console.WriteLine($"HardDisk空间释放{memory}MB");
        }
	}

    public class Flash : Disk
    {
        public double capacity;
        public Flash(double capacity) { this.capacity = capacity; }
        public override void Write()
        {
            Console.Write("Memory：");
            string input = Console.ReadLine();
            double memory = Convert.ToDouble(input);
            this.capacity -= memory;
            Console.WriteLine($"Flash空间减少{memory}MB");
        }
        public override void Delete()
        {
            Console.Write("Memory：");
            string input = Console.ReadLine();
            double memory = Convert.ToDouble(input);
            this.capacity += memory;
            Console.WriteLine($"Flash空间释放{memory}MB");
        }
    }

    public class CDROM : Disk
	{
		public double capacity;
		public CDROM(double capacity) { this.capacity = capacity; }

		public override void Write() 
		{
            Console.Write("Memory：");
            string input = Console.ReadLine();
            double memory = Convert.ToDouble(input);
            this.capacity -= memory;
            Console.WriteLine($"CDROM空间减少{memory}MB");
        }

        public override void Delete()
        {
            Console.Write("Memory：");
            string input = Console.ReadLine();
            double memory = Convert.ToDouble(input);
            this.capacity += memory;
            Console.WriteLine($"CDROM空间释放{memory}MB");
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            HardDisk hardisk = new HardDisk(20480);
            Flash flash = new Flash(10240);
            CDROM cdrom = new CDROM(4096);

            Console.WriteLine(hardisk.capacity);
            hardisk.Delete();
            Console.WriteLine(hardisk.capacity);
        }
    }
}