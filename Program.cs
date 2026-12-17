//DrawSquare(5, '*');

//void DrawSquare(int side, char symbol)
//{
//    for (int i = 0; i < side; i++)
//    {
//        for (int j = 0; j < side; j++)
//        {
//            Console.Write(symbol + " ");
//        }
//        Console.WriteLine();
//    }
//}



//Console.WriteLine(IsPalindrome(1221));
//Console.WriteLine(IsPalindrome(3443));
//Console.WriteLine(IsPalindrome(7854));

//bool IsPalindrome(int number)
//{
//    if (number < 0) return false;

//    string text = number.ToString();
//    for (int i = 0; i < text.Length / 2; i++)
//    {
//        if (text[i] != text[text.Length - 1 - i])
//            return false;
//    }

//    return true;
//}





//int[] original = { 1, 2, 6, -1, 88, 7, 6 };
//int[] filter = { 6, 88, 7 };

//int[] result = FilterArray(original, filter);
//Console.WriteLine(string.Join(" ", result));

//int[] FilterArray(int[] source, int[] toRemove)
//{
//    List<int> resultList = new List<int>();

//    foreach (int item in source)
//    {
//        if (Array.IndexOf(toRemove, item) == -1)
//        {
//            resultList.Add(item);
//        }
//    }

//    return resultList.ToArray();
//}






//Website site = new Website();
//site.Input();
//site.Print();

//site.SetName("Новое название");
//Console.WriteLine("Обновленное название: " + site.GetName());

//class Website
//{
//    private string name = "";
//    private string path = "";
//    private string description = "";
//    private string ip = "";

//    public void Input()
//    {
//        Console.Write("Название сайта: ");
//        name = Console.ReadLine() ?? "";
//        Console.Write("Путь (URL): ");
//        path = Console.ReadLine() ?? "";
//        Console.Write("Описание: ");
//        description = Console.ReadLine() ?? "";
//        Console.Write("IP-адрес: ");
//        ip = Console.ReadLine() ?? "";
//    }

//    public void Print()
//    {
//        Console.WriteLine($"\nСайт: {name}\nURL: {path}\nОписание: {description}\nIP: {ip}");
//    }

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public string GetPath() => path;
//    public void SetPath(string value) => path = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetIp() => ip;
//    public void SetIp(string value) => ip = value;
//}






//Journal journal = new Journal();
//journal.Input();
//journal.Print();

//journal.SetYear(2025);
//Console.WriteLine("Год основания: " + journal.GetYear());

//class Journal
//{
//    private string name = "";
//    private int year;
//    private string description = "";
//    private string phone = "";
//    private string email = "";

//    public void Input()
//    {
//        Console.Write("Название журнала: ");
//        name = Console.ReadLine() ?? "";
//        Console.Write("Год основания: ");
//        int.TryParse(Console.ReadLine(), out year);
//        Console.Write("Описание: ");
//        description = Console.ReadLine() ?? "";
//        Console.Write("Телефон: ");
//        phone = Console.ReadLine() ?? "";
//        Console.Write("Email: ");
//        email = Console.ReadLine() ?? "";
//    }

//    public void Print()
//    {
//        Console.WriteLine($"\nЖурнал: {name} ({year})\nОписание: {description}\nТел: {phone}\nEmail: {email}");
//    }

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public int GetYear() => year;
//    public void SetYear(int value) => year = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetPhone() => phone;
//    public void SetPhone(string value) => phone = value;

//    public string GetEmail() => email;
//    public void SetEmail(string value) => email = value;
//}




//Shop shop = new Shop();
//shop.Input();
//shop.Print();

//shop.SetAddress("ул. Дерибасовская, 1");
//Console.WriteLine("Новый адрес: " + shop.GetAddress());

//class Shop
//{
//    private string name = "";
//    private string address = "";
//    private string profile = "";
//    private string phone = "";
//    private string email = "";

//    public void Input()
//    {
//        Console.Write("Название магазина: ");
//        name = Console.ReadLine() ?? "";
//        Console.Write("Адрес: ");
//        address = Console.ReadLine() ?? "";
//        Console.Write("Описание профиля: ");
//        profile = Console.ReadLine() ?? "";
//        Console.Write("Телефон: ");
//        phone = Console.ReadLine() ?? "";
//        Console.Write("Email: ");
//        email = Console.ReadLine() ?? "";
//    }

//    public void Print()
//    {
//        Console.WriteLine($"\nМагазин: {name}\nАдрес: {address}\nПрофиль: {profile}\nТел: {phone}\nEmail: {email}");
//    }

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public string GetAddress() => address;
//    public void SetAddress(string value) => address = value;

//    public string GetProfile() => profile;
//    public void SetProfile(string value) => profile = value;

//    public string GetPhone() => phone;
//    public void SetPhone(string value) => phone = value;

//    public string GetEmail() => email;
//    public void SetEmail(string value) => email = value;
//}




