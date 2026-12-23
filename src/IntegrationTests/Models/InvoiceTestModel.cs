using BillerContracts.Enums;

namespace IntegrationTests.Models;

public record InvoiceGenerateTestModel
{
    public Language LanguageCode { get; set; }
    public DocumentType DocumentType { get; set; }
}

public record InvoiceTestModel
{
    public string BucketKey { get; set; } = string.Empty;
    public string SellerEmail { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public List<InvoiceItemTestModel> Items { get; set; } = [];
    public string Comments { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public DateOnly CreatedDate { get; set; }
}

public record InvoiceItemTestModel
{
    public string Name = string.Empty;
    public decimal Quantity;
    public string Comments = string.Empty;
}

public record InvoiceDetaisUpdateTestModel
{
    public string BucketKey { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly CreatedDate { get; set; }
}

public record InvoiceIdsUpdateTestModel
{
    public string BucketKey { get; set; } = string.Empty;
    public string SellerEmail { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public List<InvoiceItemTestModel> Items { get; set; } = [];
}

// A line version an invoice add (POST) or update (PUT) rejects. OwnName names the test's own user,
// seller, customer and item, so it must differ between cases.
public record InvoiceLineVersionTestModel
{
    public string OwnName { get; set; } = string.Empty;
    public bool Update { get; set; }
    public int? Version { get; set; }
}

public record InvoiceStatusChangeTestModel
{
    public InvoiceStatus StartStatus { get; set; }
    public InvoiceStatus Status { get; set; }
}

// The id of an invoice add request that a test replaces with one that exists nowhere
public enum InvoiceAddId
{
    User,
    Seller,
    Customer,
    Item
}

