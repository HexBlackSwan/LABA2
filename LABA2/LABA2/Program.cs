
using System;
using System.Collections.Generic;
using System.Linq;

public class Tariff
{
    public int Id { get; }
    public string Name { get; }
    public double PricePerTon { get; }

    public Tariff(int id, string name, double pricePerTon)
    {
        Id = id;
        Name = name;
        PricePerTon = pricePerTon;
    }
}

public class Client
{
    public int Id { get; }
    public string Name { get; }

    public Client(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Order
{
    public int Id { get; }
    public int ClientId { get; }
    public int TariffId { get; }
    public double Volume { get; }
    public double TotalPrice { get; }

    public Order(int id, int clientId, int tariffId, double volume, double totalPrice)
    {
        Id = id;
        ClientId = clientId;
        TariffId = tariffId;
        Volume = volume;
        TotalPrice = totalPrice;
    }
}

public sealed class FreightSystem
{
    private static readonly Lazy<FreightSystem> _instance =
        new Lazy<FreightSystem>(() => new FreightSystem());

    public static FreightSystem Instance => _instance.Value;

    private List<Tariff> _tariffs;
    private List<Client> _clients;
    private List<Order> _orders;

    private int _nextTariffId = 1;
    private int _nextClientId = 1;
    private int _nextOrderId = 1;

    private FreightSystem()
    {
        _tariffs = new List<Tariff>();
        _clients = new List<Client>();
        _orders = new List<Order>();
    }

    public void AddTariff(string name, double pricePerTon)
    {
        _tariffs.Add(new Tariff(_nextTariffId++, name, pricePerTon));
    }

    public void PrintTariffs()
    {
        if (!_tariffs.Any())
        {
            Console.WriteLine("Тарифов пока нет.");
            return;
        }

        Console.WriteLine("Список тарифов:");
        foreach (var tariff in _tariffs)
        {
            Console.WriteLine($"ID: {tariff.Id}, название: {tariff.Name}, цена за 1 тонну: {tariff.PricePerTon:F2}");
        }
    }

    private Tariff FindTariffById(int id)
    {
        return _tariffs.FirstOrDefault(t => t.Id == id);
    }

    public int RegisterClient(string name)
    {
        _clients.Add(new Client(_nextClientId, name));
        Console.WriteLine($"Клиент зарегистрирован с ID: {_nextClientId}");
        return _nextClientId++;
    }

    public void PrintClients()
    {
        if (!_clients.Any())
        {
            Console.WriteLine("Клиентов пока нет.");
            return;
        }

        Console.WriteLine("Список клиентов:");
        foreach (var client in _clients)
        {
            Console.WriteLine($"ID: {client.Id}, имя: {client.Name}");
        }
    }

    private bool ClientExists(int clientId)
    {
        return _clients.Any(c => c.Id == clientId);
    }

    public void CreateOrder(int clientId, int tariffId, double volume)
    {
        if (!ClientExists(clientId))
        {
            Console.WriteLine("Ошибка: клиента с таким ID не существует.");
            return;
        }

        var tariff = FindTariffById(tariffId);
        if (tariff == null)
        {
            Console.WriteLine("Ошибка: тарифа с таким ID не существует.");
            return;
        }

        if (volume <= 0)
        {
            Console.WriteLine("Ошибка: объём должен быть > 0.");
            return;
        }

        double price = tariff.PricePerTon * volume;
        _orders.Add(new Order(_nextOrderId++, clientId, tariffId, volume, price));
        Console.WriteLine($"Заказ создан. Стоимость: {price:F2}");
    }

    public double GetClientOrdersSum(int clientId)
    {
        return _orders.Where(o => o.ClientId == clientId).Sum(o => o.TotalPrice);
    }

    public double GetTotalOrdersSum()
    {
        return _orders.Sum(o => o.TotalPrice);
    }
}

public class Employee
{
    public int Id { get; }
    public string FullName { get; }
    public string Position { get; }
    public double Salary { get; }

    public Employee(int id, string fullName, string position, double salary)
    {
        Id = id;
        FullName = fullName;
        Position = position;
        Salary = salary;
    }
}

public sealed class HRDepartment
{
    private static readonly Lazy<HRDepartment> _instance =
        new Lazy<HRDepartment>(() => new HRDepartment());

    public static HRDepartment Instance => _instance.Value;

    private List<Employee> _employees;
    private int _nextEmployeeId = 1;

    private HRDepartment()
    {
        _employees = new List<Employee>();
    }

    public int AddEmployee(string fullName, string position, double salary)
    {
        _employees.Add(new Employee(_nextEmployeeId++, fullName, position, salary));
        return _nextEmployeeId - 1;
    }

    public void PrintEmployees()
    {
        if (!_employees.Any())
        {
            Console.WriteLine("Сотрудников пока нет.");
            return;
        }

        Console.WriteLine("Список сотрудников:");
        foreach (var employee in _employees)
        {
            Console.WriteLine($"ID: {employee.Id}, ФИО: {employee.FullName}, " +
                            $"должность: {employee.Position}, зарплата: {employee.Salary:F2}");
        }
    }
}

class Program
{
    static void Main()
    {
        var system = FreightSystem.Instance;
        var hr = HRDepartment.Instance;

        hr.AddEmployee("Иванов Иван", "Менеджер по перевозкам", 50000);
        hr.AddEmployee("Петров Петр", "Логист", 55000);

        int choice;

        do
        {
            Console.WriteLine("\n=== МЕНЮ ФИРМЫ ГРУЗОПЕРЕВОЗОК ===");
            Console.WriteLine("1. Ввод тарифа");
            Console.WriteLine("2. Регистрация клиента");
            Console.WriteLine("3. Оформить заказ на перевозку");
            Console.WriteLine("4. Вывести сумму заказов для клиента");
            Console.WriteLine("5. Подсчитать суммарную стоимость всех заказов");
            Console.WriteLine("6. Показать тарифы");
            Console.WriteLine("7. Показать клиентов");
            Console.WriteLine("8. Показать сотрудников (Отдел кадров)");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Ошибка ввода. Повторите.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Введите название тарифа: ");
                    string name = Console.ReadLine();
                    Console.Write("Введите цену за 1 тонну: ");
                    if (double.TryParse(Console.ReadLine(), out double price) && price >= 0)
                    {
                        system.AddTariff(name, price);
                        Console.WriteLine("Тариф добавлен.");
                    }
                    else
                    {
                        Console.WriteLine("Некорректная цена.");
                    }
                    break;

                case 2:
                    Console.Write("Введите имя клиента: ");
                    string clientName = Console.ReadLine();
                    system.RegisterClient(clientName);
                    break;

                case 3:
                    Console.Write("Введите ID клиента: ");
                    if (int.TryParse(Console.ReadLine(), out int clientId))
                    {
                        Console.Write("Введите ID тарифа: ");
                        if (int.TryParse(Console.ReadLine(), out int tariffId))
                        {
                            Console.Write("Введите объём груза (тонны): ");
                            if (double.TryParse(Console.ReadLine(), out double volume))
                            {
                                system.CreateOrder(clientId, tariffId, volume);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка ввода объёма.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ошибка ввода ID тарифа.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка ввода ID клиента.");
                    }
                    break;

                case 4:
                    Console.Write("Введите ID клиента: ");
                    if (int.TryParse(Console.ReadLine(), out int clientIdForSum))
                    {
                        double sum = system.GetClientOrdersSum(clientIdForSum);
                        Console.WriteLine($"Суммарная стоимость заказов клиента {clientIdForSum} = {sum:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка ввода.");
                    }
                    break;

                case 5:
                    double totalSum = system.GetTotalOrdersSum();
                    Console.WriteLine($"Суммарная стоимость всех заказов = {totalSum:F2}");
                    break;

                case 6:
                    system.PrintTariffs();
                    break;

                case 7:
                    system.PrintClients();
                    break;

                case 8:
                    hr.PrintEmployees();
                    break;

                case 0:
                    Console.WriteLine("Выход...");
                    break;

                default:
                    Console.WriteLine("Нет такого пункта меню.");
                    break;
            }

        } while (choice != 0);
    }
}