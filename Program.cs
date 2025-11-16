using System;

class Person
{
    private string _name;
    private int _age;

    public string Name { get => _name; set => _name = value; }
    public int Age
    {
        get => _age;
        set
        {
            if (value >= 0 && value <= 120)
                _age = value;
            else
                Console.WriteLine("Возраст должен быть от 0 до 120!");
        }
    }

    public Person(string name, int age)
    {
        this.Name = name;
        this.Age = age;
    }

    public void SayHello()
    {
        Console.WriteLine($"Привет, я {this.Name}, мне {this.Age} лет!");
    }
}


class Phone
{

    private string _brand;
    private int _batteryLevel;


    public string Brand { get => _brand; set => _brand = value; }
    public int BatteryLevel
    {
        get => _batteryLevel;
        set
        {
            if (value >= 0 && value <= 100)
                _batteryLevel = value;
            else
                Console.WriteLine("Заряд должен быть от 0 до 100!");
        }
    }


    public Phone(string brand, int batteryLevel)
    {
        this.Brand = brand;
        this.BatteryLevel = batteryLevel;
    }


    public void UsePhone()
    {
        if (this._batteryLevel >= 10)
            this._batteryLevel -= 10;

        Console.WriteLine($"Телефон {this.Brand}, заряд: {this._batteryLevel}%.");
    }
}

class BankAccount
{

    private string _owner;
    private double _balance;

    public string Owner { get => _owner; set => _owner = value; }
    public double Balance
    {
        get => _balance;
        set
        {
            if (value >= 0)
                _balance = value;
            else
                Console.WriteLine("Баланс не может быть отрицательным!");
        }
    }

    public BankAccount(string owner, double balance)
    {
        this.Owner = owner;
        this.Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            this._balance += amount;
            Console.WriteLine($"{this.Owner}, баланс: {this._balance}.");
        }
        else
            Console.WriteLine("Сумма депозита должна быть положительной!");
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= this._balance)
        {
            this._balance -= amount;
            Console.WriteLine($"{this.Owner}, баланс: {this._balance}.");
        }
        else
            Console.WriteLine("Недостаточно средств!");
    }
}


class Circle
{
    private double _radius;

    public double Radius
    {
        get => _radius;
        set
        {
            if (value > 0)
                _radius = value;
            else
                Console.WriteLine("Радиус должен быть больше 0!");
        }
    }

    public Circle(double radius)
    {
        this.Radius = radius;
    }

    public void GetArea()
    {
        var area = Math.PI * Math.Pow(_radius, 2);
        Console.WriteLine($"Площадь круга: {area}.");
    }
}

class Pet
{

    private string _name;
    private int _energy;


    public string Name { get => _name; set => _name = value; }
    public int Energy
    {
        get => _energy;
        set
        {
            if (value >= 0 && value <= 100)
                _energy = value;
            else
                Console.WriteLine("Энергия должна быть от 0 до 100!");
        }
    }
    public Pet(string name, int energy)
    {
        this.Name = name;
        this.Energy = energy;
    }


    public void Play()
    {
        if (this._energy >= 20)
            this._energy -= 20;
        else
            this._energy = 0;

        Console.WriteLine($"{this.Name} играет, энергия: {this._energy}.");
    }

    public void Rest()
    {
        if (this._energy + 30 <= 100)
            this._energy += 30;
        else
            this._energy = 100;

        Console.WriteLine($"{this.Name} отдыхает, энергия: {this._energy}.");
    }
}

class Program
{
    static void Main()
    {
        // Задача #1: Человек
        Person person = new Person("Маша", 25);
        person.SayHello();
        person.Age = 150;  
        person.SayHello();
        person.Age = -5;    
        person.SayHello();

        Console.WriteLine("\n\n");

        // Задача #2: Телефон
        Phone phone = new Phone("Samsung", 90);
        phone.UsePhone();
        phone.UsePhone();
        phone.BatteryLevel = -10;  
        phone.UsePhone();

        Console.WriteLine("\n\n");

        // Задача #3: Банковский счет
        BankAccount account = new BankAccount("Иван", 1000);
        account.Deposit(500);      
        account.Withdraw(500);     
        account.Withdraw(1000);   

        Console.WriteLine("\n\n");

        // Задача #4: Круг
        Circle circle = new Circle(5);
        circle.GetArea();
        circle.Radius = -2;        
        circle.GetArea();

        Console.WriteLine("\n\n");

        // Задача #5: Домашнее животное
        Pet pet = new Pet("Рекс", 80);
        pet.Play();
        pet.Rest();
        pet.Energy = 150;         
        pet.Play();

       
        Console.ReadLine();
    }
}