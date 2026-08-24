namespace C__4_1;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

// DAL: skjuler hvor produktene faktisk lagres.
public interface IProductRepository
{
    Product? GetById(int id);
}

public class ProductRepository : IProductRepository
{
    private readonly List<Product> _products =
    [
        new Product { Id = 1, Name = "Laptop", Price = 12000m },
        new Product { Id = 2, Name = "Skjerm", Price = 3000m },
        new Product { Id = 3, Name = "Tastatur", Price = 900m }
    ];

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(product => product.Id == id);
    }
}

// BLL: inneholder regler og prosessering.
public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public Product? GetProduct(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID må være større enn 0.", nameof(id));
        }

        var product = _repository.GetById(id);

        if (product is not null && product.Price < 0)
        {
            throw new InvalidOperationException("Pris kan ikke være negativ.");
        }

        return product;
    }

    public decimal CalculateTax(decimal price)
    {
        return price * 0.25m;
    }
}

// View: har kun ansvar for presentasjon.
public static class ProductView
{
    public static void ShowProduct(Product product)
    {
        Console.WriteLine($"Produkt: {product.Name}");
        Console.WriteLine($"Pris: {product.Price:C2}");
    }

    public static void ShowNotFound(int id)
    {
        Console.WriteLine($"Fant ikke et produkt med ID {id}.");
    }
}

// Controller: kobler brukerinput sammen med service og view.
public class ProductController
{
    private readonly ProductService _service;

    public ProductController(ProductService service)
    {
        _service = service;
    }

    public void ShowProduct(int id)
    {
        var product = _service.GetProduct(id);

        if (product is null)
        {
            ProductView.ShowNotFound(id);
            return;
        }

        ProductView.ShowProduct(product);
        Console.WriteLine($"MVA (25 %): {_service.CalculateTax(product.Price):C2}");
    }
}

class Program
{
    static void Main()
    {
        var repository = new ProductRepository();
        var service = new ProductService(repository);
        var controller = new ProductController(service);

        Console.WriteLine("Produktoppslag (Layered Architecture + MVC)");
        Console.WriteLine("Skriv 1, 2 eller 3 for et produkt. Skriv 0 for å avslutte.");

        while (true)
        {
            Console.Write("ID: ");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out var id))
            {
                Console.WriteLine("Skriv inn et heltall.");
                continue;
            }

            if (id == 0)
            {
                break;
            }

            try
            {
                controller.ShowProduct(id);
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }
}
