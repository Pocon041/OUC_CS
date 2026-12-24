namespace BookStore
{
    // 创建委托
    public delegate void BookEventHandler(string title, string author, double price);

    public class Shelf
    {
        public List<Book> Books { get; set; }

        public Shelf()
        {
            Books = new List<Book>();
        }

        public void ShowBooks()
        {
            Console.WriteLine("书架上的书籍：");
            foreach (var book in Books)
            {
                Console.WriteLine($"标题：{book.Title} | 作者：{book.Author} | 价格：{book.Price} | 库存：{book.Stock}");
            }
            Console.WriteLine();
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

        public event BookEventHandler OnSellBook;

        // 构造函数
        public Book(string title, string author, double price, int stock)
        {
            Title = title;
            Author = author;
            Price = price;
            Stock = stock;
        }

        public Book(string title, double price, int stock)
        {
            Title = title;
            Author = "未知";
            Price = price;
            Stock = stock;
        }

        // 销售图书的方法
        public bool SellBook()
        {
            if (Stock > 0)
            {
                Stock--;
                OnSellBook?.Invoke(Title, Author, Price);  // 触发事件
                return true;
            }
            else
            {
                Console.WriteLine($"库存不足，无法销售 {Title}。");
                return false;
            }
        }
    }

    public class Buyer
    {
        public string Name { get; set; }
        public List<Book> Backpack { get; set; }

        public Buyer(string name)
        {
            Name = name;
            Backpack = new List<Book>();
        }

        // 订阅书籍销售事件
        public void SubscribeToBookEvent(Book book)
        {
            book.OnSellBook += OnBookSold;
        }

        // 事件处理方法
        private void OnBookSold(string title, string author, double price)
        {
            Console.WriteLine($"{Name} 购买了书籍：{title} | 作者：{author} | 价格：{price}");
        }

        // 买书方法
        public void BuyBook(Book book)
        {
            if (book.SellBook())  // 销售成功
            {
                Backpack.Add(book);
                Console.WriteLine($"{Name} 已购买：{book.Title}");
                Console.WriteLine();
                book.OnSellBook -= OnBookSold;
            }
            else
            {
                Console.WriteLine($"很遗憾，书籍 {book.Title} 库存不足，无法购买。");
                Console.WriteLine();
                book.OnSellBook -= OnBookSold;
            }
        }

        public void ShowBackpack()
        {
            Console.WriteLine($"{Name} 的背包内容：");
            foreach (var book in Backpack)
            {
                Console.WriteLine($"标题：{book.Title} | 作者：{book.Author}");
            }
            Console.WriteLine();
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            // 创建购买者
            Buyer buyer = new Buyer("czh");

            // 创建书籍
            Book book1 = new Book("C#编程", "路人甲", 50.0, 10);
            Book book2 = new Book("计算机组成原理", 60.0, 5);
            Book book3 = new Book("离散数学", 80.5, 0);

            // 创建书架并添加书籍
            Shelf shelf = new Shelf();
            shelf.Books.Add(book1);
            shelf.Books.Add(book2);
            shelf.Books.Add(book3);

            // 展示书架上的书籍
            shelf.ShowBooks();

            // 订阅书籍销售事件
            buyer.SubscribeToBookEvent(book1);
            buyer.SubscribeToBookEvent(book2);

            // 购买书籍
            buyer.BuyBook(book1);
            buyer.BuyBook(book2);
            buyer.BuyBook(book3); // 这本书库存已售完，无法购买

            // 展示更新后的书架和背包内容
            shelf.ShowBooks();
            buyer.ShowBackpack();
        }
    }
}