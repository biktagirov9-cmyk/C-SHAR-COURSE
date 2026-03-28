namespace CarCatalog;

enum CarType
{
    Tesla,
    BMW,
    Toyota,
    MercedesBenz,
    Audi
}

interface ICar
{
    string GetDescription();
}

interface IElectric
{
    int BatteryCapacityKWh { get; }
    int RangeKm { get; }
}

interface IMechanical
{
    string EngineType { get; }
    double EngineLiters { get; }
}

interface IAutomatical
{
    string AutomaticTransmissionType { get; }
}

interface IMechanicalTransmission
{
    int GearsCount { get; }
}

abstract class ACar : ICar
{
    public string Brand { get; protected set; }
    public int SeatsCount { get; protected set; }
    public bool HasAndroid { get; protected set; }

    protected ACar(string brand, int seatsCount, bool hasAndroid)
    {
        Brand = brand;
        SeatsCount = seatsCount;
        HasAndroid = hasAndroid;
    }

    public abstract string GetDescription();

    protected string GetBaseDescription()
    {
        string androidInfo = HasAndroid ? "Андроид на борту" : "без Андроида на борту";
        return $"{SeatsCount} местами, {androidInfo}";
    }
}

abstract class ElectricCar : ACar, IElectric, IAutomatical
{
    public int BatteryCapacityKWh { get; protected set; }
    public int RangeKm { get; protected set; }
    public string AutomaticTransmissionType { get; protected set; }

    protected ElectricCar(string brand, int seatsCount, bool hasAndroid, 
                         int batteryCapacityKWh, int rangeKm, string automaticTransmissionType)
        : base(brand, seatsCount, hasAndroid)
    {
        BatteryCapacityKWh = batteryCapacityKWh;
        RangeKm = rangeKm;
        AutomaticTransmissionType = automaticTransmissionType;
    }

    public override string GetDescription()
    {
        return $"{Brand}: электрический автомобиль с автоматической коробкой передач ({AutomaticTransmissionType}), " +
               $"{GetBaseDescription()}, батарея {BatteryCapacityKWh} кВт·ч, запас хода {RangeKm} км";
    }
}

abstract class MechanicalCar : ACar, IMechanical
{
    public string EngineType { get; protected set; }
    public double EngineLiters { get; protected set; }

    protected MechanicalCar(string brand, int seatsCount, bool hasAndroid, 
                           string engineType, double engineLiters)
        : base(brand, seatsCount, hasAndroid)
    {
        EngineType = engineType;
        EngineLiters = engineLiters;
    }
}

abstract class MechanicalCarWithAutomatic : MechanicalCar, IAutomatical
{
    public string AutomaticTransmissionType { get; protected set; }

    protected MechanicalCarWithAutomatic(string brand, int seatsCount, bool hasAndroid,
                                        string engineType, double engineLiters, string automaticTransmissionType)
        : base(brand, seatsCount, hasAndroid, engineType, engineLiters)
    {
        AutomaticTransmissionType = automaticTransmissionType;
    }

    public override string GetDescription()
    {
        return $"{Brand}: автомобиль с автоматической коробкой передач ({AutomaticTransmissionType}), " +
               $"двигатель {EngineType} {EngineLiters}L, {GetBaseDescription()}";
    }
}

abstract class MechanicalCarWithManual : MechanicalCar, IMechanicalTransmission
{
    public int GearsCount { get; protected set; }

    protected MechanicalCarWithManual(string brand, int seatsCount, bool hasAndroid,
                                     string engineType, double engineLiters, int gearsCount)
        : base(brand, seatsCount, hasAndroid, engineType, engineLiters)
    {
        GearsCount = gearsCount;
    }

    public override string GetDescription()
    {
        return $"{Brand}: автомобиль с механической коробкой передач ({GearsCount} передач), " +
               $"двигатель {EngineType} {EngineLiters}L, {GetBaseDescription()}";
    }
}

class TeslaCar : ElectricCar
{
    public TeslaCar()
        : base("Tesla", 5, true, 100, 600, "одноступенчатая")
    {
    }
}

class BMWCar : MechanicalCarWithAutomatic
{
    public BMWCar()
        : base("BMW", 5, true, "бензиновый", 3.0, "8-ступенчатая")
    {
    }
}

class ToyotaCar : MechanicalCarWithManual
{
    public ToyotaCar()
        : base("Toyota", 5, false, "бензиновый", 1.8, 6)
    {
    }
}

class MercedesBenzCar : MechanicalCarWithAutomatic
{
    public MercedesBenzCar()
        : base("Mercedes-Benz", 5, true, "дизельный", 2.0, "9-ступенчатая")
    {
    }
}

class AudiCar : MechanicalCarWithAutomatic
{
    public AudiCar()
        : base("Audi", 5, true, "бензиновый", 2.5, "7-ступенчатая")
    {
    }
}

class CarFactory
{
    public static ICar? CreateCar(CarType carType)
    {
        return carType switch
        {
            CarType.Tesla => new TeslaCar(),
            CarType.BMW => new BMWCar(),
            CarType.Toyota => new ToyotaCar(),
            CarType.MercedesBenz => new MercedesBenzCar(),
            CarType.Audi => new AudiCar(),
            _ => null
        };
    }
}

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("Введите марку автомобиля или done для остановки ввода: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || input.Equals("done", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Программа завершена.");
                break;
            }

            if (Enum.TryParse<CarType>(input, true, out CarType carType))
            {
                ICar? car = CarFactory.CreateCar(carType);
                if (car != null)
                {
                    Console.WriteLine(car.GetDescription());
                }
                else
                {
                    Console.WriteLine($"Марка '{input}' не найдена в каталоге.");
                }
            }
            else
            {
                Console.WriteLine($"Марка '{input}' не найдена в каталоге. Доступные марки: {string.Join(", ", Enum.GetNames<CarType>())}");
            }

            Console.WriteLine();
        }
    }
}
