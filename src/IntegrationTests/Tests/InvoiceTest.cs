using BillerContracts;
using BillerContracts.Clients;
using BillerContracts.Clients.Interfaces;
using BillerContracts.Enums;
using BillerContracts.Requests.Customer;
using BillerContracts.Requests.Invoice;
using BillerContracts.Requests.Item;
using BillerContracts.Requests.Seller;
using BillerContracts.Requests.Series;
using BillerContracts.Requests.User;
using BillerContracts.Responses;
using BillerContracts.Responses.Customer;
using BillerContracts.Responses.Invoice;
using BillerContracts.Responses.Item;
using BillerContracts.Responses.Seller;
using BillerContracts.Responses.Series;
using BillerContracts.Responses.User;
using IntegrationTests.ApiClients;
using IntegrationTests.Models;
using System.Collections.Concurrent;
using System.Net;

namespace BillioIntegrationTest.Tests;

public static class InvoiceTestDataSources
{
    public static ConcurrentDictionary<string, UserResponse> SavedUsers = new();
    public static ConcurrentDictionary<string, SellerResponse> SavedSellers = new();
    public static ConcurrentDictionary<string, CustomerResponse> SavedCustomers = new();
    public static ConcurrentDictionary<string, ItemResponse> SavedItems = new();
    public static ConcurrentDictionary<string, InvoiceResponse> SavedInvoices = new();

    public static IEnumerable<string> InvoiceKeys()
    {
        yield return "Invoice 1";
        yield return "Invoice 2";
        yield return "Invoice 3";
        yield return "Invoice 4";
    }

    // In place of an email or item name: an id that exists nowhere
    public const string Unknown = "Unknown";

    public static string User0 = "TheSpider@spymaster.com";
    public static string User1 = "ThreeEyedRaven@winterfell.com";

    private static string Seller0 = "Night_watch";
    private static string Seller1 = "Whispering_associates";

    private static string Customer0 = "White_walkers";
    private static string Customer1 = "Grove_druids";

    private static string Item0 = "Crossbow";
    private static string Item1 = "Halbert";

    public static string User0_Seller0 = Seller0 + User0;
    public static string User0_Seller1 = Seller1 + User0;
    public static string User1_Seller0 = Seller0 + User1;
    public static string User1_Seller1 = Seller1 + User1;

    public static string User0_Seller0_Customer0 = Customer0 + Seller0 + User0;
    public static string User0_Seller0_Customer1 = Customer1 + Seller0 + User0;
    public static string User0_Seller1_Customer0 = Customer0 + Seller1 + User0;
    public static string User0_Seller1_Customer1 = Customer1 + Seller1 + User0;
    public static string User1_Seller0_Customer0 = Customer0 + Seller0 + User1;
    public static string User1_Seller0_Customer1 = Customer1 + Seller0 + User1;
    public static string User1_Seller1_Customer0 = Customer0 + Seller1 + User1;
    public static string User1_Seller1_Customer1 = Customer1 + Seller1 + User1;

    public static string User0_Seller0_Customer0_Item0 = Item0 + Customer0 + Seller0 + User0;
    public static string User0_Seller0_Customer0_Item1 = Item1 + Customer0 + Seller0 + User0;
    public static string User0_Seller0_Customer1_Item0 = Item0 + Customer1 + Seller0 + User0;
    public static string User0_Seller0_Customer1_Item1 = Item1 + Customer1 + Seller0 + User0;
    public static string User0_Seller1_Customer0_Item0 = Item0 + Customer0 + Seller1 + User0;
    public static string User0_Seller1_Customer0_Item1 = Item1 + Customer0 + Seller1 + User0;
    public static string User0_Seller1_Customer1_Item0 = Item0 + Customer1 + Seller1 + User0;
    public static string User0_Seller1_Customer1_Item1 = Item1 + Customer1 + Seller1 + User0;
    public static string User1_Seller0_Customer0_Item0 = Item0 + Customer0 + Seller0 + User1;
    public static string User1_Seller0_Customer0_Item1 = Item1 + Customer0 + Seller0 + User1;
    public static string User1_Seller0_Customer1_Item0 = Item0 + Customer1 + Seller0 + User1;
    public static string User1_Seller0_Customer1_Item1 = Item1 + Customer1 + Seller0 + User1;
    public static string User1_Seller1_Customer0_Item0 = Item0 + Customer0 + Seller1 + User1;
    public static string User1_Seller1_Customer0_Item1 = Item1 + Customer0 + Seller1 + User1;
    public static string User1_Seller1_Customer1_Item0 = Item0 + Customer1 + Seller1 + User1;
    public static string User1_Seller1_Customer1_Item1 = Item1 + Customer1 + Seller1 + User1;

    public static IEnumerable<string> UserEmails()
    {
        yield return User0;
        yield return User1;
    }
    public static IEnumerable<string> SellerNames()
    {
        yield return Seller0;
        yield return Seller1;
    }
    public static IEnumerable<string> CustomerNames()
    {
        yield return Customer0;
        yield return Customer1;
    }
    public static IEnumerable<string> ItemNames()
    {
        yield return Item0;
        yield return Item1;
    }

    public static IEnumerable<Func<TestCaseModel<InvoiceTestModel>>> AddData()
    {
        yield return () => new()
        {
            TestName = InvoiceKeys().First().ToString(),
            Data = new()
            {
                BucketKey = InvoiceKeys().First(),
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 1,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 2,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = DateOnly.FromDateTime(DateTime.Now),
                CreatedDate = DateOnly.FromDateTime(DateTime.Now),
            }
        };
        yield return () => new()
        {
            TestName = InvoiceKeys().ToArray()[1].ToString() + " same 2 items",
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[1],
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer1,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer1_Item0,
                        Quantity = 3,
                    },
                    new (){
                        Name = User0_Seller0_Customer1_Item0,
                        Quantity = 4,
                    },
                ],
                DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(365)).AddDays(5),
                CreatedDate = DateOnly.FromDateTime(DateTime.Now.AddDays(365))
            }
        };
        yield return () => new()
        {
            TestName = InvoiceKeys().ToArray()[2].ToString() + " without comment",
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                UserEmail = User1,
                SellerEmail = User1_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User1_Seller0_Customer0_Item0,
                        Quantity = 5,
                        Comments = "New"
                    }
                ],
                DueDate = DateOnly.FromDateTime(DateTime.Now).AddDays(5),
                CreatedDate = DateOnly.FromDateTime(DateTime.Now),
            }
        };
        yield return () => new()
        {
            TestName = InvoiceKeys().ToArray()[3].ToString() + " without items comments",
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[3],
                UserEmail = User1,
                SellerEmail = User1_Seller1,
                CustomerEmail = User1_Seller1_Customer0,
                Items =
                [
                    new (){
                        Name = User1_Seller1_Customer0_Item0,
                        Quantity = 7,
                    },
                    new (){
                        Name = User1_Seller1_Customer0_Item1,
                        Quantity = 8,
                    },
                ],
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1),
            }
        };
    }
    public static IEnumerable<Func<TestCaseError<InvoiceTestModel>>> AddDataInvalid()
    {
        yield return () => new()
        {
            TestName = "Comment with a character the PDF can't show",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please use only characters the invoice PDF can show in Comments. Can't show: 🔥 (U+1F525)"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                ],
                Comments = "Fire 🔥",
                DueDate = new DateOnly(2024, 1, 1).AddDays(10),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Line comment with a character the PDF can't show",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please use only characters the invoice PDF can show in Comments. Can't show: 🔥 (U+1F525)"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "Fire 🔥"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(10),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "No user id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify user id"
            },
            Data = new()
            {
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1),
            }
        };
        yield return () => new()
        {
            TestName = "No seller id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify seller Id"
            },
            Data = new()
            {
                UserEmail = User0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        // An unknown user owns no seller, so it gets the same 400 as another user's seller
        yield return () => new()
        {
            TestName = "Unknown user id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = Unknown,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Unknown seller id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = Unknown,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Invalid seller id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User1_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "No customer id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify customer id"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Unknown customer id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = Unknown,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Invalid customer id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "No items",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please provide at least one item"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Empty item list",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please provide at least one item"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items = [],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Unknown item id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = Unknown,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Invalid items id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User1_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                    new (){
                        Name = User1_Seller0_Customer1_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Invalid item quantity",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(5),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "No due date",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify due date >= create date"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Due date < create date",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify due date >= create date"
            },
            Data = new()
            {
                UserEmail = User0,
                SellerEmail = User0_Seller0,
                CustomerEmail = User0_Seller0_Customer0,
                Items =
                [
                    new (){
                        Name = User0_Seller0_Customer0_Item0,
                        Quantity = 10,
                        Comments = "New"
                    },
                    new (){
                        Name = User0_Seller0_Customer0_Item1,
                        Quantity = 15,
                        Comments = "Old"
                    },
                ],
                Comments = "Invoice com",
                DueDate = new DateOnly(2024, 1, 1).AddDays(-1),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
    }
    public static IEnumerable<Func<TestCaseModel<InvoiceDetaisUpdateTestModel>>> UpdateDetailsData()
    {
        yield return () => new()
        {
            TestName = "Update all details",
            Data = new()
            {
                BucketKey = InvoiceKeys().First(),
                Comments = "Updated invoice com",
                DueDate = new DateOnly(2026, 1, 1).AddDays(33),
                CreatedDate = new DateOnly(2024, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "Update all details and remove comment",
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[1],
                DueDate = new DateOnly(2027, 1, 1).AddDays(33),
                CreatedDate = new DateOnly(2027, 1, 1)
            }
        };
    }
    public static IEnumerable<Func<TestCaseError<InvoiceDetaisUpdateTestModel>>> UpdateDataInvalid()
    {
        yield return () => new()
        {
            TestName = "Comment with a character the PDF can't show",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please use only characters the invoice PDF can show in Comments. Can't show: 🔥 (U+1F525)"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().First(),
                Comments = "Fire 🔥",
                DueDate = new DateOnly(2027, 1, 1).AddDays(33),
                CreatedDate = new DateOnly(2027, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "No due date",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify due date >= create date"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().First(),
                CreatedDate = new DateOnly(2027, 1, 1)
            }
        };
        yield return () => new()
        {
            TestName = "No create date",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify create date"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().First(),
                DueDate = new DateOnly(2027, 1, 1).AddDays(33)
            }
        };
    }

    // The validator messages have {0} for the line's item id, which the test creates; the
    // foreign key message for an unknown version names the constraint, not the item
    public static IEnumerable<Func<TestCaseError<InvoiceLineVersionTestModel>>> LineVersionDataInvalid()
    {
        static ErrorModel Error(string extendedMessage) => new()
        {
            StatusCode = HttpStatusCode.BadRequest,
            Message = "Validation failure",
            ExtendedMessage = extendedMessage
        };

        yield return () => new()
        {
            TestName = "Update line without a version",
            Error = Error("Please specify item version for {0}"),
            Data = new() { OwnName = "Jojen", Update = true, Version = null }
        };
        yield return () => new()
        {
            TestName = "Update line with version 0",
            Error = Error("Please specify item version >= 1 for {0}"),
            Data = new() { OwnName = "Rickard", Update = true, Version = 0 }
        };
        yield return () => new()
        {
            TestName = "Update line with a version the item doesn't have",
            Error = Error("Key does not exist: invoice_items_item_id_version"),
            Data = new() { OwnName = "Lyanna", Update = true, Version = 99 }
        };
        yield return () => new()
        {
            TestName = "Add line with version 0",
            Error = Error("Please specify item version >= 1 for {0}"),
            Data = new() { OwnName = "Benjen", Update = false, Version = 0 }
        };
        yield return () => new()
        {
            TestName = "Add line with a version the item doesn't have",
            Error = Error("Key does not exist: invoice_items_item_id_version"),
            Data = new() { OwnName = "Brandon", Update = false, Version = 99 }
        };
    }

    public static IEnumerable<Func<TestCaseError<InvoiceIdsUpdateTestModel>>> UpdateIdsDataInvalid()
    {
        yield return () => new()
        {
            TestName = "No seller id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify seller Id"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                CustomerEmail = User1_Seller0_Customer0,
                Items = [new() { Name = User1_Seller0_Customer0_Item0, Quantity = 1 }]
            }
        };
        yield return () => new()
        {
            TestName = "No customer id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify customer id"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User1_Seller0,
                Items = [new() { Name = User1_Seller0_Customer0_Item0, Quantity = 1 }]
            }
        };
        yield return () => new()
        {
            TestName = "Empty item list",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please provide at least one item"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User1_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items = []
            }
        };
        yield return () => new()
        {
            TestName = "No item id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify item Id"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User1_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items = [new() { Quantity = 1 }]
            }
        };
        yield return () => new()
        {
            TestName = "Invalid item quantity",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User1_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items = [new() { Name = User1_Seller0_Customer0_Item0, Quantity = 0 }]
            }
        };
        yield return () => new()
        {
            TestName = "Line comment with a character the PDF can't show",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please use only characters the invoice PDF can show in Comments. Can't show: 🔥 (U+1F525)"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User1_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items = [new() { Name = User1_Seller0_Customer0_Item0, Quantity = 1, Comments = "Fire 🔥" }]
            }
        };
        yield return () => new()
        {
            TestName = "Another seller",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User0_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items = [new() { Name = User1_Seller0_Customer0_Item0, Quantity = 1 }]
            }
        };
        yield return () => new()
        {
            TestName = "Another customer",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User1_Seller0,
                CustomerEmail = User1_Seller1_Customer0,
                Items = [new() { Name = User1_Seller1_Customer0_Item0, Quantity = 1 }]
            }
        };
        yield return () => new()
        {
            TestName = "Item of another customer",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                BucketKey = InvoiceKeys().ToArray()[2],
                SellerEmail = User1_Seller0,
                CustomerEmail = User1_Seller0_Customer0,
                Items = [new() { Name = User1_Seller0_Customer1_Item0, Quantity = 1 }]
            }
        };
    }

    public static IEnumerable<Func<TestCaseModel<InvoiceStatusChangeTestModel>>> UpdateStatusData()
    {
        yield return () => new() { TestName = "Status payed to send", Data = new() { StartStatus = InvoiceStatus.Payed, Status = InvoiceStatus.Send, StatusAfterEdit = InvoiceStatus.Created } };
        yield return () => new() { TestName = "Status send to payed", Data = new() { StartStatus = InvoiceStatus.Send, Status = InvoiceStatus.Payed, StatusAfterEdit = InvoiceStatus.Payed } };
        yield return () => new() { TestName = "Status send to created", Data = new() { StartStatus = InvoiceStatus.Send, Status = InvoiceStatus.Created, StatusAfterEdit = InvoiceStatus.Created } };
    }

    public static IEnumerable<Func<TestCaseError<InvoiceStatus>>> UpdateStatusDataInvalid()
    {
        yield return () => new()
        {
            TestName = "Status over due can not be set by hand",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Overdue status cannot be set manually"
            },
            Data = InvoiceStatus.OverDue
        };
        yield return () => new()
        {
            TestName = "Unknown status",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Invalid invoice status: 99"
            },
            Data = (InvoiceStatus)99
        };
    }

    // The generate tests use an invoice from AddInvoiceWithOwnData(GenerateName): series TYRION, number 1.
    public const string GenerateName = "Tyrion";
    public const string GenerateFileName = "TYRION-000001.pdf";

    public static IEnumerable<Func<TestCaseModel<InvoiceGenerateTestModel>>> GenerateData()
    {
        yield return () => new()
        {
            TestName = "LT invoice",
            Data = new() { LanguageCode = Language.LT, DocumentType = DocumentType.Invoice }
        };
        yield return () => new()
        {
            TestName = "LT job done act",
            Data = new() { LanguageCode = Language.LT, DocumentType = DocumentType.JobDoneAct }
        };
        yield return () => new()
        {
            TestName = "EN invoice",
            Data = new() { LanguageCode = Language.EN, DocumentType = DocumentType.Invoice }
        };
        yield return () => new()
        {
            TestName = "EN job done act",
            Data = new() { LanguageCode = Language.EN, DocumentType = DocumentType.JobDoneAct }
        };
    }

    public static IEnumerable<Func<TestCaseError<InvoiceGenerateTestModel>>> GenerateDataInvalid()
    {
        yield return () => new()
        {
            TestName = "Undefined language",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "The value '99' is invalid."
            },
            Data = new() { LanguageCode = (Language)99, DocumentType = DocumentType.Invoice }
        };
        yield return () => new()
        {
            TestName = "Undefined document type",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "The value '99' is invalid."
            },
            Data = new() { LanguageCode = Language.LT, DocumentType = (DocumentType)99 }
        };
    }
}

public partial class Tests
{
    private static readonly IInvoiceClient _invoiceClient = TestClients.Invoice;

    public static InvoiceResponse GetInvoiceFromTest(string bucketKey)
    {
        return InvoiceTestDataSources.SavedInvoices[bucketKey];
    }
    public static InvoiceUpdateRequest UpdateRequestFromInvoice(InvoiceResponse invoice)
    {
        return new InvoiceUpdateRequest()
        {
            Id = invoice.Id,
            SellerId = invoice.SellerId,
            CustomerId = invoice.CustomerId,
            Items = invoice.Items!.Select(i => new InvoiceItemRequest()
            {
                Id = i.Id,
                Quantity = i.Quantity,
                Comments = i.Comments,
                Version = i.Version
            }).ToList(),
            Comments = invoice.Comments,
            DueDate = invoice.DueDate,
            CreatedDate = invoice.CreatedDate
        };
    }

    // A user, seller, customer and item that no other test reads, for tests that edit them.
    private static async Task<(SellerResponse seller, CustomerResponse customer, ItemResponse item, InvoiceAddRequest request, Guid invoiceId)> AddInvoiceWithOwnData(string name)
    {
        AddResponse userAdd = await _userClient.Add(new UserAddRequest()
        {
            Email = name + "@thewall.com",
            Name = "Name_" + name,
            LastName = "LastName_" + name,
            Password = "StrongPassword"
        });

        AddResponse sellerAdd = await _sellerClient.Add(new SellerAddRequest()
        {
            UserId = userAdd.Id,
            Email = "seller_" + name + "@thewall.com",
            CompanyName = "Sel_" + name,
            CompanyNumber = "Sel-12122",
            Street = "Sel_Street",
            City = "Sel_City",
            State = "Sel_State",
            Phone = "Sel_Phone",
            BankName = "Sel_BankName",
            BankNumber = "Sel_BankNumber"
        });

        AddResponse seriesAdd = await _seriesClient.Add(new SeriesAddRequest()
        {
            SellerId = sellerAdd.Id,
            Name = name.ToUpper()
        });

        AddResponse customerAdd = await _customerClient.Add(new CustomerAddRequest()
        {
            SellerId = sellerAdd.Id,
            Email = "customer_" + name + "@thewall.com",
            CompanyName = "CUS_" + name,
            CompanyNumber = "CUS-12122",
            Street = "CUS_Street",
            City = "CUS_City",
            State = "CUS_State",
            Phone = "CUS_Phone",
            SeriesId = seriesAdd.Id
        });

        AddResponse itemAdd = await _itemClient.Add(new ItemAddRequest()
        {
            SellerId = sellerAdd.Id,
            Name = "Longclaw_" + name,
            Quantity = 9999,
            Price = 10
        });

        InvoiceAddRequest request = new()
        {
            UserId = userAdd.Id,
            SellerId = sellerAdd.Id,
            CustomerId = customerAdd.Id,
            Items = [new() { Id = itemAdd.Id, Quantity = 3, Comments = "Valyrian steel" }],
            Comments = "Winter is coming",
            DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
            CreatedDate = DateOnly.FromDateTime(DateTime.Now)
        };
        AddResponse invoiceAdd = await _invoiceClient.Add(request);

        return (await _sellerClient.Get(sellerAdd.Id), await _customerClient.Get(customerAdd.Id),
            await _itemClient.Get(itemAdd.Id), request, invoiceAdd.Id);
    }

    // Asserts the fields an invoice from AddInvoiceWithOwnData keeps from its add request and its customer's series.
    private static async Task AssertOwnInvoice(InvoiceResponse actual, Guid invoiceId, InvoiceAddRequest request, CustomerResponse customer, int invoiceNumber = 1)
    {
        await Assert.That(actual.Id).IsEqualTo(invoiceId);
        await Assert.That(actual.UserId).IsEqualTo(request.UserId);
        await Assert.That(actual.SeriesId).IsEqualTo(customer.SeriesId);
        await Assert.That(actual.SeriesName).IsEqualTo(customer.SeriesName);
        await Assert.That(actual.InvoiceNumber).IsEqualTo(invoiceNumber);
        await Assert.That(actual.CreatedDate).IsEqualTo(request.CreatedDate);
        await Assert.That(actual.DueDate).IsEqualTo(request.DueDate);
        await Assert.That(actual.Comments).IsEqualTo(request.Comments);
        await Assert.That(actual.Status).IsEqualTo(InvoiceStatus.Created);
        await Assert.That(actual.SellerId).IsEqualTo(request.SellerId);
        await Assert.That(actual.CustomerId).IsEqualTo(request.CustomerId);
    }

    private static async Task AssertSingleLine(InvoiceResponse actual, Guid itemId, string name, decimal price, decimal quantity, string? comments, int version)
    {
        await Assert.That(actual.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(1);
        await Assert.That(actual.Items![0].Id).IsEqualTo(itemId);
        await Assert.That(actual.Items![0].Name).IsEqualTo(name);
        await Assert.That(actual.Items![0].Price).IsEquivalentTo(price);
        await Assert.That(actual.Items![0].Quantity).IsEquivalentTo(quantity);
        await Assert.That(actual.Items![0].Comments).IsEqualTo(comments);
        await Assert.That(actual.Items![0].Version).IsEqualTo(version);
        await Assert.That(actual.TotalPrice).IsEquivalentTo(price * quantity);
    }

    private static async Task<InvoiceResponse> AddInvoiceForUser1Customer1(string comments)
    {
        var user = InvoiceTestDataSources.SavedUsers[InvoiceTestDataSources.User1];
        var seller = InvoiceTestDataSources.SavedSellers[InvoiceTestDataSources.User1_Seller1];
        var customer = InvoiceTestDataSources.SavedCustomers[InvoiceTestDataSources.User1_Seller1_Customer1];
        var itemList = new List<InvoiceItemRequest>()
        {
            new()
            {
                Id = InvoiceTestDataSources.SavedItems[InvoiceTestDataSources.User1_Seller1_Customer1_Item0].Id,
                Quantity = 1
            }
        };

        InvoiceAddRequest addRequest = new()
        {
            UserId = user.Id,
            SellerId = seller.Id,
            CustomerId = customer.Id,
            Items = itemList,
            DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
            CreatedDate = DateOnly.FromDateTime(DateTime.Now),
            Comments = comments
        };

        AddResponse addResponse = await _invoiceClient.Add(addRequest);

        await Assert.That(addResponse.Id).IsNotDefault();

        return await GetInvoice(addResponse.Id);
    }

    private static async Task<InvoiceResponse> GetInvoice(Guid id)
    {
        InvoiceResponse getResponse = await _invoiceClient.Get(id);

        await Assert.That(getResponse).IsNotNull();

        return getResponse!;
    }

    private static async Task UpdateInvoiceStatus(Guid id, InvoiceStatus status)
    {
        InvoiceUpdateStatusRequest statusRequest = new()
        {
            Id = id,
            Status = status
        };

        await _invoiceClient.UpdateStatus(statusRequest);
    }

    private static async Task AssertListedInvoiceSeries(InvoiceResponse listed)
    {
        InvoiceResponse saved = InvoiceTestDataSources.SavedInvoices.Values.Single(i => i.Id == listed.Id);

        await Assert.That(listed.SeriesId).IsEqualTo(saved.SeriesId);
        await Assert.That(listed.SeriesName).IsEqualTo(saved.SeriesName);
        await Assert.That(listed.InvoiceNumber).IsEqualTo(saved.InvoiceNumber);
    }

    // Asserts every field except Status and Comments, which the caller checks.
    private static async Task AssertInvoiceDataUnchanged(InvoiceResponse actual, InvoiceResponse expected)
    {
        await Assert.That(actual.Id).IsEqualTo(expected.Id);
        await Assert.That(actual.UserId).IsEqualTo(expected.UserId);
        await Assert.That(actual.SeriesId).IsEqualTo(expected.SeriesId);
        await Assert.That(actual.SeriesName).IsEqualTo(expected.SeriesName);
        await Assert.That(actual.InvoiceNumber).IsEqualTo(expected.InvoiceNumber);
        await Assert.That(actual.CreatedDate).IsEqualTo(expected.CreatedDate);
        await Assert.That(actual.DueDate).IsEqualTo(expected.DueDate);
        await Assert.That(actual.TotalPrice).IsEquivalentTo(expected.TotalPrice);

        await Assert.That(actual.SellerId).IsEqualTo(expected.SellerId);
        await Assert.That(actual.SellerName).IsEqualTo(expected.SellerName);
        await Assert.That(actual.CustomerId).IsEqualTo(expected.CustomerId);
        await Assert.That(actual.CustomerName).IsEqualTo(expected.CustomerName);

        await Assert.That(actual.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(expected.Items!.Count);

        for (int i = 0; i < actual.Items!.Count; i++)
        {
            await Assert.That(actual.Items[i].Id).IsEqualTo(expected.Items[i].Id);
            await Assert.That(actual.Items[i].Name).IsEqualTo(expected.Items[i].Name);
            await Assert.That(actual.Items[i].Price).IsEquivalentTo(expected.Items[i].Price);
            await Assert.That(actual.Items[i].Quantity).IsEquivalentTo(expected.Items[i].Quantity);
            await Assert.That(actual.Items[i].Comments).IsEqualTo(expected.Items[i].Comments);
            await Assert.That(actual.Items[i].Version).IsEqualTo(expected.Items[i].Version);
        }
    }

    [Test]
    [DependsOn(nameof(UserGetAll_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(UserGetAll_SecondPage_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(UserGetAll_PagePastTheLast_ReturnsLastPage), ProceedOnFailure = true)]
    [DependsOn(nameof(UserGetAll_NegativePage_ReturnsFirstPage), ProceedOnFailure = true)]
    [DependsOn(nameof(SellerGetAll_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(SellerGetAllForUser_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(SellerGetAll_SecondPage_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(SellerGetAll_PagePastTheLast_ReturnsLastPage), ProceedOnFailure = true)]
    [DependsOn(nameof(SellerGetAll_NegativePage_ReturnsFirstPage), ProceedOnFailure = true)]
    [DependsOn(nameof(CustomerGetAll_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(CustomerGetAllForSeller_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(CustomerGetAll_SecondPage_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(CustomerGetAll_PagePastTheLast_ReturnsLastPage), ProceedOnFailure = true)]
    [DependsOn(nameof(CustomerGetAll_NegativePage_ReturnsFirstPage), ProceedOnFailure = true)]
    [DependsOn(nameof(ItemGetAll_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(ItemGetAllForCustomer_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(ItemGetAllForSeller_Valid_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(ItemGetAll_SecondPage_Success), ProceedOnFailure = true)]
    [DependsOn(nameof(ItemGetAll_PagePastTheLast_ReturnsLastPage), ProceedOnFailure = true)]
    [DependsOn(nameof(ItemGetAll_NegativePage_ReturnsFirstPage), ProceedOnFailure = true)]
    public async Task Invoice_BeforeTests_DBEmpty()
    {
        InvoiceListResponse response = await _invoiceClient.Get();

        await Assert.That(response.Invoices)
            .IsNotNull()
            .And.IsEmpty();
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task InvoiceGet_UndefinedPageSize_Fail()
    {
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Get(new InvoiceGetRequest { PageSize = UndefinedPageSize })))!.Error!;

        ErrorModel expectedError = new("Validation failure", UndefinedPageSizeMessage, HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task InvoiceGet_EmptyUserId_Fail()
    {
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Get(new InvoiceGetRequest { UserId = Guid.Empty })))!.Error!;

        ErrorModel expectedError = new("Validation failure", "Please specify valid user Id", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task InvoiceGet_EmptySellerId_Fail()
    {
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Get(new InvoiceGetRequest { SellerId = Guid.Empty })))!.Error!;

        ErrorModel expectedError = new("Validation failure", "Please specify valid seller Id", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task InvoiceGet_EmptyCustomerId_Fail()
    {
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Get(new InvoiceGetRequest { CustomerId = Guid.Empty })))!.Error!;

        ErrorModel expectedError = new("Validation failure", "Please specify valid customer Id", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task Invoice_Prepare_Data()
    {
        foreach (var userEmail in InvoiceTestDataSources.UserEmails())
        {
            UserAddRequest user = new()
            {
                Email = userEmail,
                Name = "Name_" + userEmail,
                LastName = "LastName_" + userEmail,
                Password = "StrongPassword"
            };

            AddResponse userAdd = await _userClient.Add(user);

            foreach (var sellerName in InvoiceTestDataSources.SellerNames())
            {
                SellerAddRequest seller = new()
                {
                    UserId = userAdd.Id,
                    Email = sellerName + userEmail,
                    CompanyName = sellerName + user.Name,
                    CompanyNumber = "Sel-12122",
                    Street = "Sel_Street",
                    City = "Sel_City",
                    State = "Sel_State",
                    Phone = "Sel_Phone",
                    BankName = "Sel_BankName",
                    BankNumber = "Sel_BankNumber"
                };

                AddResponse sellerAdd = await _sellerClient.Add(seller);

                foreach (var customerName in InvoiceTestDataSources.CustomerNames())
                {
                    SeriesAddRequest series = new()
                    {
                        SellerId = sellerAdd.Id,
                        Name = string.Concat(userEmail.AsSpan(0, 1), sellerName.AsSpan(0, 1), customerName.AsSpan(0, 1))
                    };

                    AddResponse seriesAdd = await _seriesClient.Add(series);

                    CustomerAddRequest customer = new()
                    {
                        SellerId = sellerAdd.Id,
                        Email = customerName + sellerName + userEmail,
                        CompanyName = customerName + seller.CompanyName,
                        CompanyNumber = "CUS-12122",
                        Street = "CUS_Street",
                        City = "CUS_City",
                        State = "CUS_State",
                        Phone = "CUS_Phone",
                        SeriesId = seriesAdd.Id
                    };

                    AddResponse customerAdd = await _customerClient.Add(customer);

                    bool firstItem = true;
                    foreach (var itemName in InvoiceTestDataSources.ItemNames())
                    {
                        // Each item is for its customer only, so another customer's item gets 400
                        ItemAddRequest item = new()
                        {
                            SellerId = sellerAdd.Id,
                            Name = itemName + customerName + sellerName + userEmail,
                            Quantity = 9999,
                            Price = firstItem ? 10 : 20,
                            CustomersOnly = true
                        };

                        AddResponse itemAdd = await _itemClient.Add(item);
                        await _itemClient.SetCustomer(itemAdd.Id, customerAdd.Id, new ItemCustomerRequest());

                        ItemResponse itemGet = await _itemClient.Get(itemAdd.Id);

                        firstItem = false;
                        if (!InvoiceTestDataSources.SavedItems.TryAdd(itemGet!.Name, itemGet))
                            throw new Exception($"Item with name:{itemGet.Name} can not add to test data");
                    }

                    CustomerResponse customerGet = await _customerClient.Get(customerAdd.Id);
                    if (!InvoiceTestDataSources.SavedCustomers.TryAdd(customerGet!.Email, customerGet))
                        throw new Exception($"Customer with email:{customerGet.Email} can not add to test data");
                }

                SellerResponse sellerGet = await _sellerClient.Get(sellerAdd.Id);
                if (!InvoiceTestDataSources.SavedSellers.TryAdd(sellerGet!.Email, sellerGet))
                    throw new Exception($"Seller with email:{sellerGet.Email} can not add to test data");
            }

            UserResponse userGet = await _userClient.Get(userAdd.Id);
            if (!InvoiceTestDataSources.SavedUsers.TryAdd(userGet!.Email, userGet))
                throw new Exception($"User with email:{userGet.Email} can not add to test data");
        }
    }
    [Test]
    [DependsOn(nameof(Invoice_Prepare_Data))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.AddData))]
    [DisplayName("Invoice add, valid data: $testCase")]
    public async Task InvoiceAdd_Valid_Success(TestCaseModel<InvoiceTestModel> testCase)
    {
        InvoiceTestModel invoiceModel = testCase.Data;

        var user = InvoiceTestDataSources.SavedUsers[invoiceModel.UserEmail];
        var seller = InvoiceTestDataSources.SavedSellers[invoiceModel.SellerEmail];
        var customer = InvoiceTestDataSources.SavedCustomers[invoiceModel.CustomerEmail];
        var itemList = invoiceModel.Items.Select(i => new InvoiceItemRequest()
        {
            Id = InvoiceTestDataSources.SavedItems[i.Name].Id,
            Quantity = i.Quantity,
            Comments = i.Comments
        }
        ).ToList();

        InvoiceAddRequest addRequest = new()
        {
            UserId = user.Id,
            SellerId = seller.Id,
            CustomerId = customer.Id,
            Items = itemList,
            Comments = invoiceModel.Comments,
            DueDate = invoiceModel.DueDate,
            CreatedDate = invoiceModel.CreatedDate,
        };

        AddResponse addResponse = await _invoiceClient.Add(addRequest);

        await Assert.That(addResponse.Id).IsNotDefault();

        InvoiceResponse getResponse = await _invoiceClient.Get(addResponse.Id);

        await Assert.That(getResponse).IsNotNull();
        await Assert.That(getResponse!.Id).IsEqualTo(addResponse.Id);
        await Assert.That(getResponse!.CreatedDate).IsEqualTo(addRequest.CreatedDate);
        await Assert.That(getResponse!.DueDate).IsEqualTo(addRequest.DueDate);
        await Assert.That(getResponse!.UserId).IsEqualTo(addRequest.UserId);
        await Assert.That(getResponse!.Comments).IsEqualTo(addRequest.Comments);
        await Assert.That(getResponse!.SeriesId).IsEqualTo(customer.SeriesId);
        await Assert.That(getResponse!.SeriesName).IsEqualTo(customer.SeriesName);
        await Assert.That(getResponse!.InvoiceNumber).IsEquivalentTo(1);
        await Assert.That(getResponse!.Status).IsEqualTo(InvoiceStatus.Created);

        await Assert.That(getResponse.SellerId).IsEqualTo(seller.Id);
        await Assert.That(getResponse.SellerName).IsEqualTo(seller.CompanyName);
        await Assert.That(getResponse.CustomerId).IsEqualTo(customer.Id);
        await Assert.That(getResponse.CustomerName).IsEqualTo(customer.CompanyName);

        await Assert.That(getResponse.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(invoiceModel.Items.Count);

        decimal totalPrice = 0;
        for (int i = 0; i < getResponse.Items!.Count; i++)
        {
            var item = InvoiceTestDataSources.SavedItems[invoiceModel.Items[i].Name];

            await Assert.That(getResponse.Items[i].Id).IsEqualTo(item.Id);
            await Assert.That(getResponse.Items[i].Name).IsEqualTo(item.Name);
            await Assert.That(getResponse.Items[i].Price).IsEquivalentTo(item.Price);

            await Assert.That(getResponse.Items[i].Comments).IsEqualTo(invoiceModel.Items[i].Comments);
            await Assert.That(getResponse.Items[i].Quantity).IsEquivalentTo(invoiceModel.Items[i].Quantity);
            // Sent without a version: the item's latest
            await Assert.That(getResponse.Items[i].Version).IsEqualTo(item.Version);

            totalPrice += invoiceModel.Items[i].Quantity * item.Price;
        }
        await Assert.That(getResponse!.TotalPrice).IsEquivalentTo(totalPrice);

        if (!InvoiceTestDataSources.SavedInvoices.TryAdd(invoiceModel.BucketKey, getResponse))
            throw new Exception($"Invoice named:{invoiceModel.BucketKey} can not add to test data");
    }

    [Test]
    [DependsOn(nameof(InvoiceAdd_Valid_Success))]
    [DisplayName("Invoice add multiple invoices to same customer")]
    public async Task InvoiceAddMultipleToSameCustomer_Valid_Success()
    {
        string userEmail = InvoiceTestDataSources.User1;
        string sellerEmail = InvoiceTestDataSources.User1_Seller1;
        string customerEmail = InvoiceTestDataSources.User1_Seller1_Customer1;
        string itemName = InvoiceTestDataSources.User1_Seller1_Customer1_Item0;

        var user = InvoiceTestDataSources.SavedUsers[userEmail];
        var seller = InvoiceTestDataSources.SavedSellers[sellerEmail];
        var customer = InvoiceTestDataSources.SavedCustomers[customerEmail];
        var itemList = new List<InvoiceItemRequest>()
        {
            new()
            {
                Id = InvoiceTestDataSources.SavedItems[itemName].Id,
                Quantity = 1
            }
        };

        InvoiceAddRequest addRequest = new()
        {
            UserId = user.Id,
            SellerId = seller.Id,
            CustomerId = customer.Id,
            Items = itemList,
            DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
            CreatedDate = DateOnly.FromDateTime(DateTime.Now),
            Comments = "Invoice number should be 1"
        };

        AddResponse addResponse = await _invoiceClient.Add(addRequest);
        Guid firstId = addResponse.Id;

        await Assert.That(addResponse.Id).IsNotDefault();

        InvoiceResponse getResponse = await _invoiceClient.Get(addResponse.Id);
        await Assert.That(getResponse).IsNotNull();
        await Assert.That(getResponse!.InvoiceNumber).IsEquivalentTo(1);
        await Assert.That(getResponse!.Status).IsEqualTo(InvoiceStatus.Created);

        addRequest.Comments = "Invoice number should be 2";
        addResponse = await _invoiceClient.Add(addRequest);

        await Assert.That(addResponse.Id).IsNotDefault();

        getResponse = await _invoiceClient.Get(addResponse.Id);
        await Assert.That(getResponse).IsNotNull();
        await Assert.That(getResponse!.InvoiceNumber).IsEquivalentTo(2);
        await Assert.That(getResponse!.Status).IsEqualTo(InvoiceStatus.Created);

        getResponse = await _invoiceClient.Get(firstId);
        await Assert.That(getResponse!.InvoiceNumber).IsEquivalentTo(1);
    }

    [Test]
    [DependsOn(nameof(InvoiceAddMultipleToSameCustomer_Valid_Success))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.AddDataInvalid))]
    [DisplayName("Invoice add, invalid data: $testCase")]
    public async Task InvoiceAdd_InValid_Fail(TestCaseError<InvoiceTestModel> testCase)
    {
        InvoiceTestModel invoiceModel = testCase.Data;

        var itemList = invoiceModel.Items?.Select(i => new InvoiceItemRequest()
        {
            Id = SavedId(InvoiceTestDataSources.SavedItems, i.Name, ii => ii.Id),
            Quantity = i.Quantity,
            Comments = i.Comments
        }
        ).ToList();

        InvoiceAddRequest addRequest = new()
        {
            UserId = SavedId(InvoiceTestDataSources.SavedUsers, invoiceModel.UserEmail, u => u.Id),
            SellerId = SavedId(InvoiceTestDataSources.SavedSellers, invoiceModel.SellerEmail, s => s.Id),
            CustomerId = SavedId(InvoiceTestDataSources.SavedCustomers, invoiceModel.CustomerEmail, c => c.Id),
            Items = itemList!,
            Comments = invoiceModel.Comments,
            DueDate = invoiceModel.DueDate,
            CreatedDate = invoiceModel.CreatedDate,
        };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Add(addRequest)))!.Error!;

        if (testCase.TestName is "Invalid seller id" or "Unknown user id" or "Unknown seller id")
            testCase.Error.ExtendedMessage = $"Seller id {addRequest.SellerId} is invalid for user id {addRequest.UserId}";
        else if (testCase.TestName is "Invalid customer id" or "Unknown customer id")
            testCase.Error.ExtendedMessage = $"Customer id {addRequest.CustomerId} is invalid for seller id {addRequest.SellerId}";
        else if (testCase.TestName == "Invalid items id")
            testCase.Error.ExtendedMessage = $"Items id {addRequest.Items[1].Id} {addRequest.Items[2].Id} is invalid for customer id {addRequest.CustomerId}";
        else if (testCase.TestName == "Unknown item id")
            testCase.Error.ExtendedMessage = $"Items id {addRequest.Items[1].Id} is invalid for customer id {addRequest.CustomerId}";
        else if (testCase.TestName == "Invalid item quantity")
            testCase.Error.ExtendedMessage = $"Please provide quantity that should > 0 for {addRequest.Items[1].Id}";

        await testCase.CheckErrors(error);
    }

    // The saved row's id; no key gives no id, InvoiceTestDataSources.Unknown an id that exists nowhere
    private static Guid SavedId<T>(ConcurrentDictionary<string, T> saved, string key, Func<T, Guid> id) => key switch
    {
        "" => Guid.Empty,
        InvoiceTestDataSources.Unknown => Guid.NewGuid(),
        _ => id(saved[key])
    };

    [Test]
    [DependsOn(nameof(InvoiceAddMultipleToSameCustomer_Valid_Success))]
    public async Task InvoiceDelete_Valid_Success()
    {
        InvoiceResponse addResponse = await AddInvoiceForUser1Customer1("Invoice number should be 1");

        await _invoiceClient.Delete(addResponse.Id);

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Get(addResponse.Id)))!.Error!;
        ErrorModel expectedError = new("Entity not found", $"Invoice:{addResponse.Id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceAddMultipleToSameCustomer_Valid_Success))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.UpdateDetailsData))]
    [DisplayName("Invoice update, details valid data: $testCase")]
    public async Task InvoiceDetailsUpdate_Valid_Success(TestCaseModel<InvoiceDetaisUpdateTestModel> testCase)
    {
        InvoiceDetaisUpdateTestModel invoiceModel = testCase.Data;

        var invoiceFromBucket = GetInvoiceFromTest(invoiceModel.BucketKey);

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(invoiceFromBucket);
        updateRequest.Comments = invoiceModel.Comments;
        updateRequest.DueDate = invoiceModel.DueDate;
        updateRequest.CreatedDate = invoiceModel.CreatedDate;

        await _invoiceClient.Update(updateRequest);

        InvoiceResponse getResponse = await _invoiceClient.Get(updateRequest.Id);

        await Assert.That(getResponse).IsNotNull();
        await Assert.That(getResponse!.Id).IsEqualTo(updateRequest.Id);
        await Assert.That(getResponse!.CreatedDate).IsEqualTo(updateRequest.CreatedDate);
        await Assert.That(getResponse!.DueDate).IsEqualTo(updateRequest.DueDate);
        await Assert.That(getResponse!.Comments).IsEqualTo(updateRequest.Comments);
        await Assert.That(getResponse!.InvoiceNumber).IsEquivalentTo(invoiceFromBucket.InvoiceNumber);
        await Assert.That(getResponse!.SeriesId).IsEqualTo(invoiceFromBucket.SeriesId);
        await Assert.That(getResponse!.SeriesName).IsEqualTo(invoiceFromBucket.SeriesName);

        await Assert.That(getResponse.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(updateRequest.Items.Count);

        decimal totalPrice = 0;
        for (int i = 0; i < getResponse.Items!.Count; i++)
        {
            ItemResponse item = InvoiceTestDataSources.SavedItems.Values.Single(s => s.Id == updateRequest.Items[i].Id);

            await Assert.That(getResponse.Items[i].Id).IsEqualTo(item.Id);
            await Assert.That(getResponse.Items[i].Name).IsEqualTo(item.Name);
            await Assert.That(getResponse.Items[i].Price).IsEquivalentTo(item.Price);
            await Assert.That(getResponse.Items[i].Quantity).IsEquivalentTo(updateRequest.Items[i].Quantity);
            await Assert.That(getResponse.Items[i].Comments).IsEqualTo(updateRequest.Items[i].Comments);
            await Assert.That(getResponse.Items[i].Version).IsEqualTo(item.Version);

            totalPrice += updateRequest.Items[i].Quantity * item.Price;
        }
        await Assert.That(getResponse.TotalPrice).IsEquivalentTo(totalPrice);
    }

    [Test]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.UpdateDataInvalid))]
    [DependsOn(nameof(InvoiceDetailsUpdate_Valid_Success))]
    [DisplayName("Invoice update, details invalid data: $testCase")]
    public async Task InvoiceDetailsUpdate_Invalid_Fail(TestCaseError<InvoiceDetaisUpdateTestModel> testCase)
    {
        InvoiceDetaisUpdateTestModel invoiceModel = testCase.Data;

        var invoiceFromBucket = GetInvoiceFromTest(invoiceModel.BucketKey);

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(invoiceFromBucket);
        updateRequest.Comments = invoiceModel.Comments;
        updateRequest.DueDate = invoiceModel.DueDate;
        updateRequest.CreatedDate = invoiceModel.CreatedDate;

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;

        await testCase.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceAddMultipleToSameCustomer_Valid_Success))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.UpdateIdsDataInvalid))]
    [DisplayName("Invoice update, seller, customer or items invalid: $testCase")]
    public async Task InvoiceIdsUpdate_Invalid_Fail(TestCaseError<InvoiceIdsUpdateTestModel> testCase)
    {
        InvoiceIdsUpdateTestModel invoiceModel = testCase.Data;

        var invoiceFromBucket = GetInvoiceFromTest(invoiceModel.BucketKey);

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(invoiceFromBucket);
        updateRequest.SellerId = string.IsNullOrEmpty(invoiceModel.SellerEmail)
            ? Guid.Empty
            : InvoiceTestDataSources.SavedSellers[invoiceModel.SellerEmail].Id;
        updateRequest.CustomerId = string.IsNullOrEmpty(invoiceModel.CustomerEmail)
            ? Guid.Empty
            : InvoiceTestDataSources.SavedCustomers[invoiceModel.CustomerEmail].Id;
        updateRequest.Items = invoiceModel.Items.Select(i => new InvoiceItemRequest()
        {
            Id = string.IsNullOrEmpty(i.Name)
                ? Guid.Empty
                : InvoiceTestDataSources.SavedItems[i.Name].Id,
            Quantity = i.Quantity,
            Comments = i.Comments,
            Version = string.IsNullOrEmpty(i.Name)
                ? 1
                : InvoiceTestDataSources.SavedItems[i.Name].Version
        }).ToList();

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;

        if (testCase.TestName == "Invalid item quantity")
            testCase.Error.ExtendedMessage = $"Please provide quantity that should > 0 for {updateRequest.Items[0].Id}";
        // Another seller or customer is rejected before it is looked up: an invoice keeps both.
        else if (testCase.TestName == "Another seller")
            testCase.Error.ExtendedMessage = $"Invoice id {updateRequest.Id} can't be moved to another seller";
        else if (testCase.TestName == "Another customer")
            testCase.Error.ExtendedMessage = $"Invoice id {updateRequest.Id} can't be moved to another customer";
        else if (testCase.TestName == "Item of another customer")
            testCase.Error.ExtendedMessage = $"Items id {updateRequest.Items[0].Id} is invalid for customer id {updateRequest.CustomerId}";

        await testCase.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceAddMultipleToSameCustomer_Valid_Success))]
    public async Task InvoiceUpdate_NotFound_Fail()
    {
        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().ToArray()[2]));
        updateRequest.Id = Guid.NewGuid();

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;

        ErrorModel expectedError = new("Entity not found", $"Invoice:{updateRequest.Id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    public async Task InvoiceDelete_InValid_Fail()
    {
        Guid id = Guid.NewGuid();

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Delete(id)))!.Error!;

        ErrorModel expectedError = new("Entity not found", $"Invoice:{id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    public async Task InvoiceGetAll_Valid_Success()
    {
        InvoiceListResponse listResponse = await _invoiceClient.Get();

        await Assert.That(listResponse.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(6);
        await Assert.That(listResponse.TotalCount).IsEqualTo(6);
        await Assert.That(listResponse.Page).IsEqualTo(1);
        await Assert.That(listResponse.PageSize).IsEqualTo(PageSize.p25);
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    public async Task InvoiceGetAllForCustomer_Valid_Success()
    {
        var invoiceModel = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First());
        var request = new InvoiceGetRequest()
        {
            CustomerId = invoiceModel.CustomerId
        };

        InvoiceListResponse listResponse = await _invoiceClient.Get(request);

        await Assert.That(listResponse.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(1);
        await Assert.That(listResponse.TotalCount).IsEqualTo(1);
        await Assert.That(listResponse.Page).IsEqualTo(request.Page);
        await Assert.That(listResponse.PageSize).IsEqualTo(request.PageSize);

        await Assert.That(listResponse.Invoices[0].CustomerId).IsEquivalentTo(request.CustomerId!.Value);
        await AssertListedInvoiceSeries(listResponse.Invoices[0]);
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    public async Task InvoiceGetAllForSeller_Valid_Success()
    {
        var invoiceModel = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First());
        var request = new InvoiceGetRequest()
        {
            SellerId = invoiceModel.SellerId
        };

        InvoiceListResponse listResponse = await _invoiceClient.Get(request);

        await Assert.That(listResponse.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(2);
        await Assert.That(listResponse.TotalCount).IsEqualTo(2);
        await Assert.That(listResponse.Page).IsEqualTo(request.Page);
        await Assert.That(listResponse.PageSize).IsEqualTo(request.PageSize);

        foreach (var invoice in listResponse.Invoices)
        {
            await Assert.That(invoice.SellerId).IsEquivalentTo(request.SellerId!.Value);
            await AssertListedInvoiceSeries(invoice);
        }
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    [DependsOn(nameof(InvoiceDetailsUpdate_Valid_Success), [typeof(TestCaseModel<InvoiceDetaisUpdateTestModel>)])]
    public async Task InvoiceGetAllForSeller_PagesOfOne_Success()
    {
        var invoiceModel = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First());
        // Newest first: every UpdateDetailsData case leaves Invoice 2 created after Invoice 1
        InvoiceResponse expectedFirst = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().ToArray()[1]);
        InvoiceResponse expectedSecond = invoiceModel;
        var firstRequest = new InvoiceGetRequest { SellerId = invoiceModel.SellerId, Page = 1, PageSize = PageSize.p1 };
        var secondRequest = new InvoiceGetRequest { SellerId = invoiceModel.SellerId, Page = 2, PageSize = PageSize.p1 };

        InvoiceListResponse firstPage = await _invoiceClient.Get(firstRequest);
        InvoiceListResponse secondPage = await _invoiceClient.Get(secondRequest);

        await Assert.That(firstPage.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(1);
        await Assert.That(firstPage.TotalCount).IsEqualTo(2);
        await Assert.That(firstPage.Page).IsEqualTo(1);
        await Assert.That(firstPage.PageSize).IsEqualTo(PageSize.p1);

        await Assert.That(secondPage.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(1);
        await Assert.That(secondPage.TotalCount).IsEqualTo(2);
        await Assert.That(secondPage.Page).IsEqualTo(2);
        await Assert.That(secondPage.PageSize).IsEqualTo(PageSize.p1);

        await Assert.That(firstPage.Invoices[0].Id).IsEqualTo(expectedFirst.Id);
        await Assert.That(secondPage.Invoices[0].Id).IsEqualTo(expectedSecond.Id);
        await AssertListedInvoiceSeries(firstPage.Invoices[0]);
        await AssertListedInvoiceSeries(secondPage.Invoices[0]);
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    [DependsOn(nameof(InvoiceDetailsUpdate_Valid_Success), [typeof(TestCaseModel<InvoiceDetaisUpdateTestModel>)])]
    public async Task InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage()
    {
        await AssertSellerInvoicePageOfOne(page: int.MaxValue, expectedPage: 2);
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    [DependsOn(nameof(InvoiceDetailsUpdate_Valid_Success), [typeof(TestCaseModel<InvoiceDetaisUpdateTestModel>)])]
    public async Task InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage()
    {
        await AssertSellerInvoicePageOfOne(page: -1, expectedPage: 1);
    }

    // The first invoice's seller has two invoices, one per page. Newest first: every UpdateDetailsData
    // case leaves Invoice 2 created after Invoice 1. Which case ran last decides the dates and comments,
    // so those aren't checked; every other field still matches the saved invoice.
    private async Task AssertSellerInvoicePageOfOne(int page, int expectedPage)
    {
        InvoiceResponse expected = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().ToArray()[expectedPage == 1 ? 1 : 0]);
        Guid sellerId = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First()).SellerId;

        InvoiceListResponse response = await _invoiceClient.Get(new InvoiceGetRequest { SellerId = sellerId, Page = page, PageSize = PageSize.p1 });

        await Assert.That(response.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(1);
        await Assert.That(response.TotalCount).IsEqualTo(2);
        await Assert.That(response.Page).IsEqualTo(expectedPage);
        await Assert.That(response.PageSize).IsEqualTo(PageSize.p1);

        InvoiceResponse actual = response.Invoices[0];
        await Assert.That(actual.Id).IsEqualTo(expected.Id);
        await Assert.That(actual.UserId).IsEqualTo(expected.UserId);
        await Assert.That(actual.SeriesId).IsEqualTo(expected.SeriesId);
        await Assert.That(actual.SeriesName).IsEqualTo(expected.SeriesName);
        await Assert.That(actual.InvoiceNumber).IsEqualTo(expected.InvoiceNumber);
        await Assert.That(actual.Status).IsEqualTo(expected.Status);
        await Assert.That(actual.TotalPrice).IsEquivalentTo(expected.TotalPrice);
        await Assert.That(actual.SellerId).IsEqualTo(expected.SellerId);
        await Assert.That(actual.SellerName).IsEqualTo(expected.SellerName);
        await Assert.That(actual.CustomerId).IsEqualTo(expected.CustomerId);
        await Assert.That(actual.CustomerName).IsEqualTo(expected.CustomerName);
        await Assert.That(actual.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(expected.Items!.Count);
        for (int i = 0; i < actual.Items!.Count; i++)
        {
            await Assert.That(actual.Items[i].Id).IsEqualTo(expected.Items[i].Id);
            await Assert.That(actual.Items[i].Name).IsEqualTo(expected.Items[i].Name);
            await Assert.That(actual.Items[i].Price).IsEquivalentTo(expected.Items[i].Price);
            await Assert.That(actual.Items[i].Quantity).IsEquivalentTo(expected.Items[i].Quantity);
            await Assert.That(actual.Items[i].Version).IsEqualTo(expected.Items[i].Version);
        }
    }

    [Test]
    [DependsOn(nameof(InvoiceDelete_Valid_Success))]
    public async Task InvoiceGetAllForUser_Valid_Success()
    {
        var invoiceModel = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First());
        var request = new InvoiceGetRequest()
        {
            UserId = invoiceModel.UserId
        };

        InvoiceListResponse listResponse = await _invoiceClient.Get(request);

        await Assert.That(listResponse.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(2);
        await Assert.That(listResponse.TotalCount).IsEqualTo(2);
        await Assert.That(listResponse.Page).IsEqualTo(request.Page);
        await Assert.That(listResponse.PageSize).IsEqualTo(request.PageSize);

        foreach (var invoice in listResponse.Invoices)
        {
            await Assert.That(invoice.UserId).IsEquivalentTo(request.UserId!.Value);
            await AssertListedInvoiceSeries(invoice);
        }
    }

    [Test]
    [DependsOn(nameof(InvoiceDetailsUpdate_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceUpdateChangeItems_Valid_Success()
    {
        var invoiceFromBucket = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First());

        InvoiceResponse getResponse = await _invoiceClient.Get(invoiceFromBucket.Id);

        ItemResponse item1 = InvoiceTestDataSources.SavedItems[InvoiceTestDataSources.User0_Seller0_Customer0_Item0];
        ItemResponse item2 = InvoiceTestDataSources.SavedItems[InvoiceTestDataSources.User0_Seller0_Customer0_Item1];

        await Assert.That(getResponse!.Items![0].Id).IsEquivalentTo(item1.Id);
        await Assert.That(getResponse!.Items![1].Id).IsEquivalentTo(item2.Id);

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(invoiceFromBucket);
        updateRequest.Items = [new() { Id = item2.Id, Quantity = item2.Quantity, Version = item2.Version }];

        await _invoiceClient.Update(updateRequest);

        getResponse = await _invoiceClient.Get(updateRequest.Id);

        // The line shows the version it was saved with, and that version's name and price
        ItemResponse sent = await _itemClient.Get(item2.Id, item2.Version);
        await Assert.That(getResponse).IsNotNull();
        await AssertLines(getResponse!, [(sent, item2.Quantity, null)]);
    }

    [Test]
    [DependsOn(nameof(InvoiceUpdateChangeItems_Valid_Success))]
    public async Task InvoiceUpdateChangeCustomer_Invalid_Fail()
    {
        var invoiceFromBucket = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First());

        InvoiceResponse getResponse = await _invoiceClient.Get(invoiceFromBucket.Id);
        CustomerResponse customerFromTest = InvoiceTestDataSources.SavedCustomers[InvoiceTestDataSources.User0_Seller0_Customer0];

        await Assert.That(getResponse!.CustomerId).IsEquivalentTo(customerFromTest.Id);

        CustomerResponse customerNew = InvoiceTestDataSources.SavedCustomers[InvoiceTestDataSources.User0_Seller0_Customer1];
        ItemResponse itemNew = InvoiceTestDataSources.SavedItems[InvoiceTestDataSources.User0_Seller0_Customer1_Item0];

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(invoiceFromBucket);
        updateRequest.CustomerId = customerNew.Id;
        updateRequest.Items = [new() { Id = itemNew.Id, Quantity = itemNew.Quantity, Version = itemNew.Version }];

        // The invoice keeps its customer.
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;
        ErrorModel expectedError = new("Validation failure", $"Invoice id {updateRequest.Id} can't be moved to another customer", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);

        InvoiceResponse afterResponse = await _invoiceClient.Get(updateRequest.Id);

        await Assert.That(afterResponse).IsNotNull();
        await AssertInvoiceDataUnchanged(afterResponse, getResponse);
        await Assert.That(afterResponse.Comments).IsEqualTo(getResponse.Comments);
    }

    [Test]
    [DependsOn(nameof(InvoiceUpdateChangeCustomer_Invalid_Fail))]
    public async Task InvoiceUpdateChangeSeller_Invalid_Fail()
    {
        var invoiceFromBucket = GetInvoiceFromTest(InvoiceTestDataSources.InvoiceKeys().First());

        InvoiceResponse getResponse = await _invoiceClient.Get(invoiceFromBucket.Id);

        SellerResponse sellerFromTest = InvoiceTestDataSources.SavedSellers[InvoiceTestDataSources.User0_Seller0];

        await Assert.That(getResponse!.SellerId).IsEquivalentTo(sellerFromTest.Id);

        SellerResponse sellerNew = InvoiceTestDataSources.SavedSellers[InvoiceTestDataSources.User0_Seller1];
        CustomerResponse customerNew = InvoiceTestDataSources.SavedCustomers[InvoiceTestDataSources.User0_Seller1_Customer0];
        ItemResponse itemNew = InvoiceTestDataSources.SavedItems[InvoiceTestDataSources.User0_Seller1_Customer0_Item0];

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(invoiceFromBucket);
        updateRequest.SellerId = sellerNew.Id;
        updateRequest.CustomerId = customerNew.Id;
        updateRequest.Items = [new() { Id = itemNew.Id, Quantity = itemNew.Quantity, Version = itemNew.Version }];

        // A series belongs to one seller, and the invoice keeps its series and number.
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;
        ErrorModel expectedError = new("Validation failure", $"Invoice id {updateRequest.Id} can't be moved to another seller", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);

        InvoiceResponse afterResponse = await _invoiceClient.Get(updateRequest.Id);

        await Assert.That(afterResponse).IsNotNull();
        await AssertInvoiceDataUnchanged(afterResponse, getResponse);
        await Assert.That(afterResponse.Comments).IsEqualTo(getResponse.Comments);
    }
    [Test]
    [DependsOn(nameof(InvoiceAdd_Valid_Success))]
    public async Task CustomerWithInvoicesUpdate_OtherSeries_Fail()
    {
        CustomerResponse customer = InvoiceTestDataSources.SavedCustomers[InvoiceTestDataSources.User0_Seller0_Customer0];
        CustomerResponse otherCustomerOfSeller = InvoiceTestDataSources.SavedCustomers[InvoiceTestDataSources.User0_Seller0_Customer1];

        CustomerUpdateRequest updateRequest = new()
        {
            Id = customer.Id,
            Email = customer.Email,
            CompanyName = customer.CompanyName,
            CompanyNumber = customer.CompanyNumber,
            Street = customer.Street,
            City = customer.City,
            State = customer.State,
            Phone = customer.Phone,
            SeriesId = otherCustomerOfSeller.SeriesId
        };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _customerClient.Update(updateRequest)))!.Error!;
        ErrorModel expectedError = new("Validation failure", $"Customer id {customer.Id} has invoices, so its series can't be changed", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);

        CustomerResponse getResponse = await _customerClient.Get(customer.Id);

        await Assert.That(getResponse!.SeriesId).IsEqualTo(customer.SeriesId);
        await Assert.That(getResponse!.SeriesName).IsEqualTo(customer.SeriesName);
    }

    public static async Task Invoice_Delete_All()
    {
        await DeleteAll.Run("Invoice", async () => (await _invoiceClient.Get()).Invoices.Select(invoice => invoice.Id), _invoiceClient.Delete);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.UpdateStatusData))]
    [DisplayName("Invoice update status, valid data: $testCase")]
    public async Task InvoiceStatusUpdate_Valid_Success(TestCaseModel<InvoiceStatusChangeTestModel> testCase)
    {
        InvoiceStatusChangeTestModel statusChange = testCase.Data;

        InvoiceResponse added = await AddInvoiceForUser1Customer1("Status test");
        await Assert.That(added.Status).IsEqualTo(InvoiceStatus.Created);

        await UpdateInvoiceStatus(added.Id, statusChange.StartStatus);

        InvoiceResponse getResponse = await GetInvoice(added.Id);
        await Assert.That(getResponse.Status).IsEqualTo(statusChange.StartStatus);
        await Assert.That(getResponse.Comments).IsEqualTo(added.Comments);
        await AssertInvoiceDataUnchanged(getResponse, added);

        await UpdateInvoiceStatus(added.Id, statusChange.Status);

        getResponse = await GetInvoice(added.Id);
        await Assert.That(getResponse.Status).IsEqualTo(statusChange.Status);
        await Assert.That(getResponse.Comments).IsEqualTo(added.Comments);
        await AssertInvoiceDataUnchanged(getResponse, added);

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(getResponse);
        updateRequest.Comments = "Editing sets an unpaid invoice back to Created";

        await _invoiceClient.Update(updateRequest);

        getResponse = await GetInvoice(added.Id);
        await Assert.That(getResponse.Status).IsEqualTo(statusChange.StatusAfterEdit);
        await Assert.That(getResponse.Comments).IsEqualTo(updateRequest.Comments);
        await AssertInvoiceDataUnchanged(getResponse, added);

        await _invoiceClient.Delete(added.Id);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.UpdateStatusDataInvalid))]
    [DisplayName("Invoice update status, invalid data: $testCase")]
    public async Task InvoiceStatusUpdate_Invalid_Fail(TestCaseError<InvoiceStatus> testCase)
    {
        InvoiceResponse added = await AddInvoiceForUser1Customer1("Status test, invalid");
        await UpdateInvoiceStatus(added.Id, InvoiceStatus.Send);

        InvoiceUpdateStatusRequest statusRequest = new()
        {
            Id = added.Id,
            Status = testCase.Data
        };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.UpdateStatus(statusRequest)))!.Error!;

        await testCase.CheckErrors(error);

        InvoiceResponse getResponse = await GetInvoice(added.Id);
        await Assert.That(getResponse.Status).IsEqualTo(InvoiceStatus.Send);
        await Assert.That(getResponse.Comments).IsEqualTo(added.Comments);
        await AssertInvoiceDataUnchanged(getResponse, added);

        await _invoiceClient.Delete(added.Id);
    }

    [Test]
    [DependsOn(nameof(InvoiceAddMultipleToSameCustomer_Valid_Success))]
    public async Task InvoiceStatusUpdate_NotFound_Fail()
    {
        InvoiceUpdateStatusRequest statusRequest = new()
        {
            Id = Guid.NewGuid(),
            Status = InvoiceStatus.Send
        };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.UpdateStatus(statusRequest)))!.Error!;

        ErrorModel expectedError = new("Entity not found", $"Invoice:{statusRequest.Id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceShowsCurrentSellerAndCustomer_Valid_Success()
    {
        var (seller, customer, item, request, invoiceId) = await AddInvoiceWithOwnData("Jon");

        SellerUpdateRequest sellerUpdate = new()
        {
            Id = seller.Id,
            Email = "new_" + seller.Email,
            CompanyName = seller.CompanyName + "_new",
            CompanyNumber = seller.CompanyNumber + "_new",
            Street = seller.Street + "_new",
            City = seller.City + "_new",
            State = seller.State + "_new",
            Phone = seller.Phone + "_new",
            BankName = seller.BankName + "_new",
            BankNumber = seller.BankNumber + "_new"
        };
        await _sellerClient.Update(sellerUpdate);

        CustomerUpdateRequest customerUpdate = new()
        {
            Id = customer.Id,
            Email = "new_" + customer.Email,
            CompanyName = customer.CompanyName + "_new",
            CompanyNumber = customer.CompanyNumber + "_new",
            Street = customer.Street + "_new",
            City = customer.City + "_new",
            State = customer.State + "_new",
            Phone = customer.Phone + "_new",
            SeriesId = customer.SeriesId
        };
        await _customerClient.Update(customerUpdate);

        InvoiceResponse getResponse = await GetInvoice(invoiceId);

        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, item.Id, item.Name, item.Price, request.Items[0].Quantity, request.Items[0].Comments, 1);

        await Assert.That(getResponse.SellerId).IsEqualTo(sellerUpdate.Id);
        await Assert.That(getResponse.SellerName).IsEqualTo(sellerUpdate.CompanyName);
        await Assert.That(getResponse.CustomerId).IsEqualTo(customerUpdate.Id);
        await Assert.That(getResponse.CustomerName).IsEqualTo(customerUpdate.CompanyName);

        await _invoiceClient.Delete(invoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceKeepsItemVersionUntilChanged_Valid_Success()
    {
        var (_, customer, item, request, invoiceId) = await AddInvoiceWithOwnData("Arya");

        ItemUpdateRequest itemUpdate = new()
        {
            Id = item.Id,
            Name = item.Name + "_new",
            Price = item.Price + 5,
            Quantity = item.Quantity
        };
        await _itemClient.Update(itemUpdate);

        InvoiceResponse getResponse = await GetInvoice(invoiceId);

        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, item.Id, item.Name, item.Price, request.Items[0].Quantity, request.Items[0].Comments, 1);

        // The list loads its invoice items in a query of its own: it shows version 1 too
        InvoiceListResponse listResponse = await _invoiceClient.Get(new InvoiceGetRequest { CustomerId = customer.Id });
        await AssertSingleLine(listResponse.Invoices.Single(i => i.Id == invoiceId), item.Id, item.Name, item.Price, request.Items[0].Quantity, request.Items[0].Comments, 1);

        // Saved with the version it has: the item's edit doesn't re-price the line
        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(getResponse);
        updateRequest.Items[0].Quantity = 4;
        updateRequest.Items[0].Comments = "Needle";

        await _invoiceClient.Update(updateRequest);

        getResponse = await GetInvoice(invoiceId);

        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, item.Id, item.Name, item.Price, 4, "Needle", 1);

        // Refreshed to the item's new version: the line takes its name and price
        updateRequest.Items[0].Version = 2;
        await _invoiceClient.Update(updateRequest);

        getResponse = await GetInvoice(invoiceId);

        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, item.Id, itemUpdate.Name, itemUpdate.Price, 4, "Needle", 2);

        // Back to version 1: the old name and price again
        updateRequest.Items[0].Version = 1;
        await _invoiceClient.Update(updateRequest);

        getResponse = await GetInvoice(invoiceId);

        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, item.Id, item.Name, item.Price, 4, "Needle", 1);

        // One invoice was added in this series, and saving it again must not move the number on.
        await Assert.That((await _seriesClient.Get(customer.SeriesId)).NextNumber).IsEqualTo(2);

        await _invoiceClient.Delete(invoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceAddTakesItemVersion_Valid_Success()
    {
        var (_, customer, item, request, firstInvoiceId) = await AddInvoiceWithOwnData("Meera");

        ItemUpdateRequest itemUpdate = new()
        {
            Id = item.Id,
            Name = item.Name + "_new",
            Price = item.Price + 5,
            Quantity = item.Quantity
        };
        await _itemClient.Update(itemUpdate);

        // Without a version: the item's latest, version 2
        request.Items[0].Version = null;
        Guid latestId = (await _invoiceClient.Add(request)).Id;

        InvoiceResponse getResponse = await GetInvoice(latestId);

        await AssertOwnInvoice(getResponse, latestId, request, customer, 2);
        await AssertSingleLine(getResponse, item.Id, itemUpdate.Name, itemUpdate.Price, request.Items[0].Quantity, request.Items[0].Comments, 2);

        // With an older version: that version's name and price
        request.Items[0].Version = 1;
        Guid olderId = (await _invoiceClient.Add(request)).Id;

        getResponse = await GetInvoice(olderId);

        await AssertOwnInvoice(getResponse, olderId, request, customer, 3);
        await AssertSingleLine(getResponse, item.Id, item.Name, item.Price, request.Items[0].Quantity, request.Items[0].Comments, 1);

        // Three invoices in this series, numbered 1 to 3
        await Assert.That((await _seriesClient.Get(customer.SeriesId)).NextNumber).IsEqualTo(4);

        await _invoiceClient.Delete(olderId);
        await _invoiceClient.Delete(latestId);
        await _invoiceClient.Delete(firstInvoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceLinesKeepTheirOwnItemVersions_Valid_Success()
    {
        var (_, customer, first, request, firstInvoiceId) = await AddInvoiceWithOwnData("Hodor");
        ItemResponse second = await AddOwnItem(customer.SellerId,"Ice_Hodor", 20);

        await _itemClient.Update(new ItemUpdateRequest()
        {
            Id = first.Id,
            Name = first.Name + "_new",
            Price = first.Price + 5,
            Quantity = first.Quantity
        });
        ItemResponse firstAtVersion1 = await _itemClient.Get(first.Id, 1);
        ItemResponse firstAtVersion2 = await _itemClient.Get(first.Id);
        await Assert.That(firstAtVersion1.Version).IsEqualTo(1);
        await Assert.That(firstAtVersion2.Version).IsEqualTo(2);
        await Assert.That(firstAtVersion2.Price).IsEqualTo(first.Price + 5);

        // Without versions: each line takes its own item's latest, the first item 2 and the second 1
        InvoiceAddRequest addRequest = new()
        {
            UserId = request.UserId,
            SellerId = request.SellerId,
            CustomerId = customer.Id,
            Items =
            [
                new() { Id = first.Id, Quantity = 3, Comments = "Hold" },
                new() { Id = second.Id, Quantity = 1, Comments = "The door" }
            ],
            Comments = "Hodor's second",
            DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
            CreatedDate = DateOnly.FromDateTime(DateTime.Now)
        };
        Guid invoiceId = (await _invoiceClient.Add(addRequest)).Id;

        InvoiceResponse getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, addRequest, customer, 2);
        await AssertLines(getResponse, [(firstAtVersion2, 3, "Hold"), (second, 1, "The door")]);

        // Both at version 1
        List<(ItemResponse item, decimal quantity, string? comments)> bothAtVersion1 =
            [(firstAtVersion1, 3, "Hold"), (second, 1, "The door")];
        await UpdateLines(getResponse, bothAtVersion1);
        getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, addRequest, customer, 2);
        await AssertLines(getResponse, bothAtVersion1);

        // The first item at version 2 next to the second at version 1
        List<(ItemResponse item, decimal quantity, string? comments)> mixed =
            [(firstAtVersion2, 3, "Hold"), (second, 1, "The door")];
        await UpdateLines(getResponse, mixed);
        getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, addRequest, customer, 2);
        await AssertLines(getResponse, mixed);

        // The second item gets a version 2. One line asks for the first item's old version 1, the other
        // has none: only that one gets its own item's latest, 2
        await _itemClient.Update(new ItemUpdateRequest()
        {
            Id = second.Id,
            Name = second.Name,
            Price = second.Price + 5,
            Quantity = second.Quantity
        });
        ItemResponse secondAtVersion2 = await _itemClient.Get(second.Id);
        await Assert.That(second.Version).IsEqualTo(1);
        await Assert.That(secondAtVersion2.Version).IsEqualTo(2);
        await Assert.That(secondAtVersion2.Price).IsEqualTo(second.Price + 5);
        await Assert.That(secondAtVersion2.Name).IsEqualTo(second.Name);

        addRequest.Items[0].Version = 1;
        Guid mixedAddId = (await _invoiceClient.Add(addRequest)).Id;

        getResponse = await GetInvoice(mixedAddId);
        await AssertOwnInvoice(getResponse, mixedAddId, addRequest, customer, 3);
        await AssertLines(getResponse, [(firstAtVersion1, 3, "Hold"), (secondAtVersion2, 1, "The door")]);

        // The earlier invoice keeps the second item at version 1
        getResponse = await GetInvoice(invoiceId);
        await AssertLines(getResponse, mixed);

        // Three invoices in this series, numbered 1 to 3
        await Assert.That((await _seriesClient.Get(customer.SeriesId)).NextNumber).IsEqualTo(4);

        await _invoiceClient.Delete(mixedAddId);
        await _invoiceClient.Delete(invoiceId);
        await _invoiceClient.Delete(firstInvoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.LineVersionDataInvalid))]
    [DisplayName("Invoice line version invalid: $testCase")]
    public async Task InvoiceLineVersion_Invalid_Fail(TestCaseError<InvoiceLineVersionTestModel> testCase)
    {
        InvoiceLineVersionTestModel model = testCase.Data;
        var (_, customer, item, request, invoiceId) = await AddInvoiceWithOwnData(model.OwnName);

        ErrorModel error;
        if (model.Update)
        {
            // Other values change too, so a save that went through in part would show
            InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(await GetInvoice(invoiceId));
            updateRequest.Items[0].Version = model.Version;
            updateRequest.Items[0].Quantity += 1;
            updateRequest.Items[0].Comments = "Rejected";
            updateRequest.Comments = "Rejected";
            updateRequest.DueDate = updateRequest.DueDate.AddDays(1);
            error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;
        }
        else
        {
            request.Items[0].Version = model.Version;
            error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Add(request)))!.Error!;
        }

        testCase.Error.ExtendedMessage = string.Format(testCase.Error.ExtendedMessage!, item.Id);
        await testCase.CheckErrors(error);

        // The rejected save changed nothing: the invoice from AddInvoiceWithOwnData is the only one, as it was
        InvoiceListResponse invoices = await _invoiceClient.Get(new InvoiceGetRequest { CustomerId = customer.Id });
        await Assert.That(invoices.TotalCount).IsEqualTo(1);
        await Assert.That((await _seriesClient.Get(customer.SeriesId)).NextNumber).IsEqualTo(2);

        InvoiceResponse getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, item.Id, item.Name, item.Price, request.Items[0].Quantity, request.Items[0].Comments, 1);

        await _invoiceClient.Delete(invoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task ItemDelete_WhenUsedByInvoice_Fail()
    {
        var (_, customer, item, request, invoiceId) = await AddInvoiceWithOwnData("Sansa");

        // invoice_items.item_id references the item (BIL-113), so an item an invoice uses can't be deleted.
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Delete(item.Id)))!.Error!;
        await new ErrorModel("Validation failure", "Can not delete (please clear all dependants) or update (item not found): invoice_items_item_id", HttpStatusCode.BadRequest).CheckErrors(error);

        // The item, its versions and the invoice are all still there
        ItemResponse itemAfter = await _itemClient.Get(item.Id);
        await Assert.That(itemAfter.Version).IsEqualTo(1);
        await Assert.That((await _itemClient.GetVersions(item.Id)).Versions).Count().IsEqualTo(1);

        InvoiceResponse getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, item.Id, item.Name, item.Price, request.Items[0].Quantity, request.Items[0].Comments, 1);

        // Once no invoice uses it, it can be deleted
        await _invoiceClient.Delete(invoiceId);
        await _itemClient.Delete(item.Id);

        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Get(item.Id)))!.Error!;
        await new ErrorModel("Entity not found", $"Item:{item.Id} not found", HttpStatusCode.NotFound).CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task CustomerDelete_WhenHasInvoice_Fail()
    {
        var (_, customer, _, _, invoiceId) = await AddInvoiceWithOwnData("Bran");

        // Items belong to the seller (BIL-124), so only the invoice's foreign key refuses the delete
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _customerClient.Delete(customer.Id)))!.Error!;

        ErrorModel expectedError = new("Validation failure", "Can not delete (please clear all dependants) or update (item not found): invoices_customer_id", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);

        InvoiceResponse getResponse = await GetInvoice(invoiceId);
        await Assert.That(getResponse.CustomerId).IsEqualTo(customer.Id);

        await _invoiceClient.Delete(invoiceId);
    }

    // BIL-124: an item of a seller of its own, with customers Alfa and Beta; Alfa has its own price 45 (v2)
    private static async Task<(Guid userId, Guid sellerId, Guid alfaId, Guid betaId, Guid itemId)> AddItemWithAlfasPrice(string name)
    {
        var (sellerId, alfaId, betaId) = await AddOwnSellerWithCustomers(name);
        Guid userId = (await _sellerClient.Get(sellerId)).UserId;
        Guid itemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Hosting_" + name, Price = 50, Quantity = 9999 })).Id;
        await _itemClient.SetCustomer(itemId, alfaId, new ItemCustomerRequest { Price = 45 });

        return (userId, sellerId, alfaId, betaId, itemId);
    }

    private static InvoiceAddRequest NewCustomerInvoice(Guid userId, Guid sellerId, Guid customerId, List<(Guid itemId, int? version)> lines) => new()
    {
        UserId = userId,
        SellerId = sellerId,
        CustomerId = customerId,
        Items = lines.Select(l => new InvoiceItemRequest { Id = l.itemId, Quantity = 2, Version = l.version }).ToList(),
        Comments = "The customer's price",
        DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
        CreatedDate = DateOnly.FromDateTime(DateTime.Now)
    };

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceAdd_CustomerPrice_Success()
    {
        var (userId, sellerId, alfaId, betaId, itemId) = await AddItemWithAlfasPrice("Samwell");
        const string itemName = "Hosting_Samwell";

        // Without a version, both lines get v1: Alfa's at its own price, Beta's at the version's
        Guid alfaInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(itemId, null)]))).Id;
        Guid betaInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, betaId, [(itemId, null)]))).Id;

        await AssertSingleLine(await GetInvoice(alfaInvoiceId), itemId, itemName, 45m, 2, null, 1);
        await AssertSingleLine(await GetInvoice(betaInvoiceId), itemId, itemName, 50m, 2, null, 1);

        // A new default price (v2) carries no customer price: Alfa's new line is at 55, and its v1
        // invoice keeps 45. Alfa can still name v1, at its price there
        await _itemClient.Update(new ItemUpdateRequest { Id = itemId, Name = itemName, Price = 55, Quantity = 9999 });
        Guid alfaNewInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(itemId, null)]))).Id;
        Guid alfaOldVersionInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(itemId, 1)]))).Id;

        await AssertSingleLine(await GetInvoice(alfaNewInvoiceId), itemId, itemName, 55m, 2, null, 2);
        await AssertSingleLine(await GetInvoice(alfaOldVersionInvoiceId), itemId, itemName, 45m, 2, null, 1);
        await AssertSingleLine(await GetInvoice(alfaInvoiceId), itemId, itemName, 45m, 2, null, 1);
        await AssertSingleLine(await GetInvoice(betaInvoiceId), itemId, itemName, 50m, 2, null, 1);

        await _invoiceClient.Delete(alfaOldVersionInvoiceId);
        await _invoiceClient.Delete(alfaNewInvoiceId);
        await _invoiceClient.Delete(betaInvoiceId);
        await _invoiceClient.Delete(alfaInvoiceId);
    }

    // A customer price is set once, and set or deleted only while no invoice of that customer uses its
    // version: no saved invoice ever changes
    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task ItemCustomerPrice_InvoiceUses_Fail()
    {
        var (sellerId, alfaId, _) = await AddOwnSellerWithCustomers("Edd");
        Guid userId = (await _sellerClient.Get(sellerId)).UserId;
        Guid itemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Lantern", Price = 50, Quantity = 9999 })).Id;
        Guid firstInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(itemId, null)]))).Id;

        // Alfa's invoice uses v1 at 50: a price for Alfa at v1 would change it
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.SetCustomer(itemId, alfaId, new ItemCustomerRequest { Price = 45 })))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} invoices use item {itemId} version 1", HttpStatusCode.BadRequest).CheckErrors(error);
        await AssertSingleLine(await GetInvoice(firstInvoiceId), itemId, "Lantern", 50m, 2, null, 1);
        await AssertItemCustomers(itemId, 1, []);

        // After a default change (v2) the price can be set there
        await _itemClient.Update(new ItemUpdateRequest { Id = itemId, Name = "Lantern", Price = 55, Quantity = 9999 });
        await _itemClient.SetCustomer(itemId, alfaId, new ItemCustomerRequest { Price = 45 });
        Guid secondInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(itemId, null)]))).Id;
        await AssertSingleLine(await GetInvoice(secondInvoiceId), itemId, "Lantern", 45m, 2, null, 2);

        // Now an invoice uses Alfa's price at v2: back to the default and unlisting are both refused
        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.SetCustomer(itemId, alfaId, new ItemCustomerRequest())))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} invoices use item {itemId} version 2", HttpStatusCode.BadRequest).CheckErrors(error);
        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.RemoveCustomer(itemId, alfaId)))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} invoices use item {itemId}", HttpStatusCode.BadRequest).CheckErrors(error);

        await AssertItemCustomers(itemId, 2, [(alfaId, 45m)]);
        await AssertSingleLine(await GetInvoice(secondInvoiceId), itemId, "Lantern", 45m, 2, null, 2);
        await AssertSingleLine(await GetInvoice(firstInvoiceId), itemId, "Lantern", 50m, 2, null, 1);

        await _invoiceClient.Delete(secondInvoiceId);
        await _invoiceClient.Delete(firstInvoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceAdd_CustomersOnlyUnlisted_Fail()
    {
        var (sellerId, alfaId, betaId) = await AddOwnSellerWithCustomers("Benjen");
        Guid userId = (await _sellerClient.Get(sellerId)).UserId;
        Guid itemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Horn", Price = 9, Quantity = 9999, CustomersOnly = true })).Id;
        await _itemClient.SetCustomer(itemId, alfaId, new ItemCustomerRequest());

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, betaId, [(itemId, null)]))))!.Error!;

        await new ErrorModel("Validation failure", $"Items id {itemId} is invalid for customer id {betaId}", HttpStatusCode.BadRequest).CheckErrors(error);
        await Assert.That((await _invoiceClient.Get(new InvoiceGetRequest { CustomerId = betaId })).Invoices).IsEmpty();

        // The listed customer can use it
        Guid alfaInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(itemId, null)]))).Id;
        await AssertSingleLine(await GetInvoice(alfaInvoiceId), itemId, "Horn", 9m, 2, null, 1);

        // Alfa has an invoice with the item (at the default price), so Alfa stays listed and the
        // invoice stays editable
        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.RemoveCustomer(itemId, alfaId)))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} invoices use item {itemId}", HttpStatusCode.BadRequest).CheckErrors(error);
        await AssertItemCustomers(itemId, 1, [(alfaId, 9m)]);

        await _invoiceClient.Update(UpdateRequestFromInvoice(await GetInvoice(alfaInvoiceId)));
        await AssertSingleLine(await GetInvoice(alfaInvoiceId), itemId, "Horn", 9m, 2, null, 1);

        // Also once the item has a newer version, the invoice on the older one keeps Alfa listed
        await _itemClient.Update(new ItemUpdateRequest { Id = itemId, Name = "Horn", Price = 11, Quantity = 9999, CustomersOnly = true });
        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.RemoveCustomer(itemId, alfaId)))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} invoices use item {itemId}", HttpStatusCode.BadRequest).CheckErrors(error);

        await _invoiceClient.Delete(alfaInvoiceId);
        await _itemClient.RemoveCustomer(itemId, alfaId);
        await AssertItemCustomers(itemId, 2, []);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceUpdate_CustomersOnlyUnlisted_Fail()
    {
        var (sellerId, alfaId, betaId) = await AddOwnSellerWithCustomers("Ygritte");
        Guid userId = (await _sellerClient.Get(sellerId)).UserId;
        Guid openItemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Bow", Price = 6, Quantity = 9999 })).Id;
        Guid closedItemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Cave", Price = 9, Quantity = 9999, CustomersOnly = true })).Id;
        await _itemClient.SetCustomer(closedItemId, alfaId, new ItemCustomerRequest());
        Guid invoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, betaId, [(openItemId, null)]))).Id;

        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(await GetInvoice(invoiceId));
        updateRequest.Items.Add(new InvoiceItemRequest { Id = closedItemId, Quantity = 1, Version = 1 });

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;

        await new ErrorModel("Validation failure", $"Items id {closedItemId} is invalid for customer id {betaId}", HttpStatusCode.BadRequest).CheckErrors(error);
        await AssertSingleLine(await GetInvoice(invoiceId), openItemId, "Bow", 6m, 2, null, 1);

        await _invoiceClient.Delete(invoiceId);
    }

    // An item of another seller gets 400 even when it isn't customers-only: of another user's seller,
    // and of the same user's other seller
    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task Invoice_ItemOfAnotherSeller_Fail()
    {
        var (sellerId, alfaId, _) = await AddOwnSellerWithCustomers("Mance");
        var (otherUsersSellerId, _, _) = await AddOwnSellerWithCustomers("Tormund");
        Guid userId = (await _sellerClient.Get(sellerId)).UserId;
        Guid sameUsersSellerId = await AddOwnSeller("Mance_Second", userId);
        Guid ownItemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Horn", Price = 7, Quantity = 9999 })).Id;
        Guid otherItemId = (await _itemClient.Add(new ItemAddRequest { SellerId = otherUsersSellerId, Name = "Mammoth", Price = 900, Quantity = 9999 })).Id;
        Guid sameUsersItemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sameUsersSellerId, Name = "Raven", Price = 3, Quantity = 9999 })).Id;
        string expectedMessage = $"Items id {otherItemId} is invalid for customer id {alfaId}";

        // The same user's other seller's item
        ErrorModel sameUserError = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(sameUsersItemId, null)]))))!.Error!;
        await new ErrorModel("Validation failure", $"Items id {sameUsersItemId} is invalid for customer id {alfaId}", HttpStatusCode.BadRequest).CheckErrors(sameUserError);

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(otherItemId, null)]))))!.Error!;

        await new ErrorModel("Validation failure", expectedMessage, HttpStatusCode.BadRequest).CheckErrors(error);
        await Assert.That((await _invoiceClient.Get(new InvoiceGetRequest { CustomerId = alfaId })).Invoices).IsEmpty();

        Guid invoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(ownItemId, null)]))).Id;
        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(await GetInvoice(invoiceId));
        updateRequest.Items.Add(new InvoiceItemRequest { Id = otherItemId, Quantity = 1, Version = 1 });

        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.Update(updateRequest)))!.Error!;

        await new ErrorModel("Validation failure", expectedMessage, HttpStatusCode.BadRequest).CheckErrors(error);
        await AssertSingleLine(await GetInvoice(invoiceId), ownItemId, "Horn", 7m, 2, null, 1);

        await _invoiceClient.Delete(invoiceId);
    }

    // Turning "customers only" on lists the customers whose invoices use the item, so those invoices
    // stay editable, each with the item's price as its override (so no invoice changes)
    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task ItemCustomersOnly_ListsInvoiceCustomers_Success()
    {
        var (sellerId, alfaId, betaId) = await AddOwnSellerWithCustomers("Gilly");
        Guid userId = (await _sellerClient.Get(sellerId)).UserId;
        // Stored as 20.00; the update below sends 20, the same price, so no new version
        Guid itemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Cloak", Price = 20.00m, Quantity = 9999 })).Id;
        Guid invoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(itemId, null)]))).Id;
        string priceShown = (await GetInvoice(invoiceId)).Items![0].Price.ToString(System.Globalization.CultureInfo.InvariantCulture);

        await _itemClient.Update(new ItemUpdateRequest { Id = itemId, Name = "Cloak", Price = 20m, Quantity = 9999, CustomersOnly = true });

        // The override is the stored price, so the invoice (and its PDF) shows exactly what it did
        await Assert.That((await GetInvoice(invoiceId)).Items![0].Price.ToString(System.Globalization.CultureInfo.InvariantCulture)).IsEqualTo(priceShown);
        await AssertItemCustomers(itemId, 1, [(alfaId, 20m)]);
        await AssertCustomerPrices(itemId, alfaId, [(1, 20m)]);
        await Assert.That((await _itemClient.Get(new ItemGetRequest { CustomerId = betaId })).Items).IsEmpty();

        // Alfa's invoice can still be saved as it is, at the same price
        await _invoiceClient.Update(UpdateRequestFromInvoice(await GetInvoice(invoiceId)));
        await AssertSingleLine(await GetInvoice(invoiceId), itemId, "Cloak", 20m, 2, null, 1);

        // Alfa has an invoice with the item: Alfa can be removed only once it doesn't
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.RemoveCustomer(itemId, alfaId)))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} invoices use item {itemId}", HttpStatusCode.BadRequest).CheckErrors(error);

        await _invoiceClient.Delete(invoiceId);
        await _itemClient.RemoveCustomer(itemId, alfaId);
        await AssertItemCustomers(itemId, 1, []);

        // Turned on together with a new price: the override goes on the new version at that price,
        // and Alfa's invoice on the old version keeps its price
        Guid bootsId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Boots", Price = 30, Quantity = 9999 })).Id;
        Guid bootsInvoiceId = (await _invoiceClient.Add(NewCustomerInvoice(userId, sellerId, alfaId, [(bootsId, null)]))).Id;

        await _itemClient.Update(new ItemUpdateRequest { Id = bootsId, Name = "Boots", Price = 35, Quantity = 9999, CustomersOnly = true });

        await AssertItemCustomers(bootsId, 2, [(alfaId, 35m)]);
        await AssertCustomerPrices(bootsId, alfaId, [(2, 35m)]);
        await AssertSingleLine(await GetInvoice(bootsInvoiceId), bootsId, "Boots", 30m, 2, null, 1);

        await _invoiceClient.Delete(bootsInvoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    // BIL-113: PUT /invoices upserts lines 1..n and deletes the lines above n, so reordering, adding
    // a line at the end and removing lines all keep exactly the request's lines, in its order.
    public async Task InvoiceUpdateLines_OrderKept_Success()
    {
        var (_, customer, first, request, invoiceId) = await AddInvoiceWithOwnData("Rickon");
        ItemResponse second = await AddOwnItem(customer.SellerId,"Ice_Rickon", 20);
        ItemResponse third = await AddOwnItem(customer.SellerId,"Oathkeeper_Rickon", 30);

        InvoiceResponse getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertSingleLine(getResponse, first.Id, first.Name, first.Price, request.Items[0].Quantity, request.Items[0].Comments, 1);

        List<(ItemResponse item, decimal quantity, string? comments)> reordered =
            [(second, 2, "Ice"), (first, 1, "Longclaw")];
        await UpdateLines(getResponse, reordered);
        getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertLines(getResponse, reordered);

        List<(ItemResponse item, decimal quantity, string? comments)> addedLast =
            [(second, 2, "Ice"), (first, 1, "Longclaw"), (third, 5, "Oathkeeper")];
        await UpdateLines(getResponse, addedLast);
        getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertLines(getResponse, addedLast);

        List<(ItemResponse item, decimal quantity, string? comments)> oneLeft = [(third, 7, null)];
        await UpdateLines(getResponse, oneLeft);
        getResponse = await GetInvoice(invoiceId);
        await AssertOwnInvoice(getResponse, invoiceId, request, customer);
        await AssertLines(getResponse, oneLeft);

        await _invoiceClient.Delete(invoiceId);
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    // BIL-113: a list page loads the lines of all its invoices in one query and hands each invoice its
    // own, so two invoices on one page each show their own lines and total.
    public async Task InvoiceGetAllForCustomer_EachInvoiceItsOwnLines_Success()
    {
        var (_, customer, first, request, firstInvoiceId) = await AddInvoiceWithOwnData("Robb");
        ItemResponse second = await AddOwnItem(customer.SellerId,"Ice_Robb", 20);
        ItemResponse third = await AddOwnItem(customer.SellerId,"Oathkeeper_Robb", 30);

        // Without versions: each invoice item takes its item's latest, version 1
        AddResponse secondInvoice = await _invoiceClient.Add(new InvoiceAddRequest()
        {
            UserId = request.UserId,
            SellerId = request.SellerId,
            CustomerId = customer.Id,
            Items =
            [
                new() { Id = third.Id, Quantity = 2, Comments = "Oathkeeper" },
                new() { Id = second.Id, Quantity = 1, Comments = "Ice" }
            ],
            Comments = "Robb's second",
            DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
            CreatedDate = DateOnly.FromDateTime(DateTime.Now)
        });

        InvoiceListResponse listResponse = await _invoiceClient.Get(new InvoiceGetRequest { CustomerId = customer.Id });

        await Assert.That(listResponse.Invoices)
            .IsNotNull()
            .And.Count().IsEqualTo(2);
        await AssertLines(listResponse.Invoices.Single(i => i.Id == firstInvoiceId),
            [(first, request.Items[0].Quantity, request.Items[0].Comments)]);
        await AssertLines(listResponse.Invoices.Single(i => i.Id == secondInvoice.Id),
            [(third, 2, "Oathkeeper"), (second, 1, "Ice")]);

        await _invoiceClient.Delete(secondInvoice.Id);
        await _invoiceClient.Delete(firstInvoiceId);
    }

    private static async Task<ItemResponse> AddOwnItem(Guid sellerId, string name, decimal price)
    {
        AddResponse itemAdd = await _itemClient.Add(new ItemAddRequest()
        {
            SellerId = sellerId,
            Name = name,
            Quantity = 9999,
            Price = price
        });

        return await _itemClient.Get(itemAdd.Id);
    }

    // Each invoice item is saved with its item's version (PUT /invoices requires one).
    private static async Task UpdateLines(InvoiceResponse invoice, List<(ItemResponse item, decimal quantity, string? comments)> lines)
    {
        InvoiceUpdateRequest updateRequest = UpdateRequestFromInvoice(invoice);
        updateRequest.Items = lines.Select(l => new InvoiceItemRequest()
        {
            Id = l.item.Id,
            Version = l.item.Version,
            Quantity = l.quantity,
            Comments = l.comments
        }).ToList();

        await _invoiceClient.Update(updateRequest);
    }

    private static async Task AssertLines(InvoiceResponse actual, List<(ItemResponse item, decimal quantity, string? comments)> expected)
    {
        await Assert.That(actual.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(expected.Count);

        for (int i = 0; i < expected.Count; i++)
        {
            await Assert.That(actual.Items![i].Id).IsEqualTo(expected[i].item.Id);
            await Assert.That(actual.Items![i].Version).IsEqualTo(expected[i].item.Version);
            await Assert.That(actual.Items![i].Name).IsEqualTo(expected[i].item.Name);
            await Assert.That(actual.Items![i].Price).IsEquivalentTo(expected[i].item.Price);
            await Assert.That(actual.Items![i].Quantity).IsEquivalentTo(expected[i].quantity);
            await Assert.That(actual.Items![i].Comments).IsEqualTo(expected[i].comments);
        }

        await Assert.That(actual.TotalPrice).IsEquivalentTo(expected.Sum(l => l.item.Price * l.quantity));
    }

    private static InvoiceAddRequest NewNumberingInvoice(Guid userId, Guid sellerId, Guid customerId, Guid itemId)
    {
        return new InvoiceAddRequest
        {
            UserId = userId,
            SellerId = sellerId,
            CustomerId = customerId,
            Items = [new() { Id = itemId, Quantity = 1 }],
            DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
            CreatedDate = DateOnly.FromDateTime(DateTime.Now),
            Comments = "Numbering"
        };
    }

    // Runs every clean-up step even when one fails, and returns the failures.
    private static async Task<List<Exception>> CleanUp(IEnumerable<Func<Task>> steps)
    {
        List<Exception> failures = [];
        foreach (Func<Task> step in steps)
        {
            try
            {
                await step();
            }
            catch (Exception e)
            {
                failures.Add(e);
            }
        }

        return failures;
    }

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceNumbering_SeriesRules_Success()
    {
        List<Guid> invoiceIds = [];
        List<Guid> itemIds = [];
        List<Guid> customerIds = [];
        Guid? seriesId = null;
        Guid? sellerId = null;
        Guid? userId = null;
        bool succeeded = false;

        try
        {
            AddResponse user = await _userClient.Add(new UserAddRequest
            {
                Email = "numbering@citadel.com",
                Name = "Maester",
                LastName = "Aemon",
                Password = "StrongPassword"
            });
            userId = user.Id;
            AddResponse seller = await _sellerClient.Add(new SellerAddRequest
            {
                UserId = user.Id,
                Email = "ravens@citadel.com",
                CompanyName = "Citadel",
                CompanyNumber = "CIT-1",
                Street = "Archmaester road 1",
                City = "Oldtown",
                State = "The Reach",
                Phone = "+100000001",
                BankName = "Iron bank",
                BankNumber = "IB-1"
            });
            sellerId = seller.Id;
            AddResponse series = await _seriesClient.Add(new SeriesAddRequest { SellerId = seller.Id, Name = "NUM" });
            seriesId = series.Id;
            AddResponse customer = await _customerClient.Add(new CustomerAddRequest
            {
                SellerId = seller.Id,
                SeriesId = series.Id,
                Email = "novice@citadel.com",
                CompanyName = "Novices",
                CompanyNumber = "NOV-1",
                Street = "Library 2",
                City = "Oldtown",
                State = "The Reach",
                Phone = "+100000002"
            });
            customerIds.Add(customer.Id);
            AddResponse otherCustomer = await _customerClient.Add(new CustomerAddRequest
            {
                SellerId = seller.Id,
                SeriesId = series.Id,
                Email = "acolyte@citadel.com",
                CompanyName = "Acolytes",
                CompanyNumber = "ACO-1",
                Street = "Library 3",
                City = "Oldtown",
                State = "The Reach",
                Phone = "+100000003"
            });
            customerIds.Add(otherCustomer.Id);
            AddResponse item = await _itemClient.Add(new ItemAddRequest { SellerId = seller.Id, Name = "Chain link", Quantity = 9999, Price = 5 });
            itemIds.Add(item.Id);
            AddResponse otherItem = await _itemClient.Add(new ItemAddRequest { SellerId = seller.Id, Name = "Candle", Quantity = 9999, Price = 2 });
            itemIds.Add(otherItem.Id);

            async Task<InvoiceResponse> AddInvoice(bool forOtherCustomer = false)
            {
                AddResponse added = forOtherCustomer
                    ? await _invoiceClient.Add(NewNumberingInvoice(user.Id, seller.Id, otherCustomer.Id, otherItem.Id))
                    : await _invoiceClient.Add(NewNumberingInvoice(user.Id, seller.Id, customer.Id, item.Id));
                lock (invoiceIds)
                    invoiceIds.Add(added.Id);

                return await GetInvoice(added.Id);
            }

            async Task DeleteInvoice(Guid id)
            {
                await _invoiceClient.Delete(id);
                lock (invoiceIds)
                    invoiceIds.Remove(id);
            }

            // Two customers share the series, so their invoices 1, 2, 3 come from one sequence.
            List<InvoiceResponse> invoices = [];
            for (int i = 1; i <= 3; i++)
            {
                InvoiceResponse invoice = await AddInvoice(forOtherCustomer: i == 2);
                await Assert.That(invoice.InvoiceNumber).IsEqualTo(i);
                await Assert.That(invoice.SeriesId).IsEqualTo(series.Id);
                await Assert.That(invoice.SeriesName).IsEqualTo("NUM");
                invoices.Add(invoice);
            }
            await Assert.That(invoices[1].CustomerId).IsEqualTo(otherCustomer.Id);
            await Assert.That((await _seriesClient.Get(series.Id)).NextNumber).IsEqualTo(4);

            // Deleting the latest invoice gives its number back.
            await DeleteInvoice(invoices[2].Id);
            await Assert.That((await _seriesClient.Get(series.Id)).NextNumber).IsEqualTo(3);

            InvoiceResponse again = await AddInvoice();
            await Assert.That(again.InvoiceNumber).IsEqualTo(3);

            // Deleting an invoice that isn't the latest leaves a gap.
            await DeleteInvoice(invoices[1].Id);
            await Assert.That((await _seriesClient.Get(series.Id)).NextNumber).IsEqualTo(4);

            // The next number can't go back to or below an existing invoice number.
            SeriesUpdateRequest lowerNumber = new() { Id = series.Id, Name = "NUM", NextNumber = 3 };
            ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _seriesClient.Update(lowerNumber)))!.Error!;
            ErrorModel expectedError = new("Validation failure", "Next number must be greater than 3, the highest invoice number in series NUM", HttpStatusCode.BadRequest);
            await expectedError.CheckErrors(error);

            // A series with invoices can't be renamed, so its invoices keep their series name.
            SeriesUpdateRequest rename = new() { Id = series.Id, Name = "NUM2", NextNumber = 4 };
            error = (await Assert.ThrowsAsync<ClientAPIException>(() => _seriesClient.Update(rename)))!.Error!;
            expectedError = new("Validation failure", "Series NUM has invoices, so its name can't be changed", HttpStatusCode.BadRequest);
            await expectedError.CheckErrors(error);

            InvoiceResponse oldInvoice = await GetInvoice(invoices[0].Id);
            await Assert.That(oldInvoice.SeriesName).IsEqualTo("NUM");
            await Assert.That(oldInvoice.InvoiceNumber).IsEqualTo(1);

            InvoiceResponse afterRename = await AddInvoice();
            await Assert.That(afterRename.SeriesName).IsEqualTo("NUM");
            await Assert.That(afterRename.InvoiceNumber).IsEqualTo(4);

            // A series with invoices can get a higher next number when it keeps its name (trimmed), and the next
            // invoice uses it.
            await _seriesClient.Update(new SeriesUpdateRequest { Id = series.Id, Name = " NUM ", NextNumber = 10 });
            SeriesResponse raised = await _seriesClient.Get(series.Id);
            await Assert.That(raised.Id).IsEqualTo(series.Id);
            await Assert.That(raised.SellerId).IsEqualTo(seller.Id);
            await Assert.That(raised.Name).IsEqualTo("NUM");
            await Assert.That(raised.NextNumber).IsEqualTo(10);

            InvoiceResponse afterRaise = await AddInvoice(forOtherCustomer: true);
            await Assert.That(afterRaise.InvoiceNumber).IsEqualTo(10);

            // A raised next number can be lowered again, down to the highest invoice number + 1.
            await _seriesClient.Update(new SeriesUpdateRequest { Id = series.Id, Name = "NUM", NextNumber = 15 });
            await Assert.That((await _seriesClient.Get(series.Id)).NextNumber).IsEqualTo(15);
            await _seriesClient.Update(new SeriesUpdateRequest { Id = series.Id, Name = "NUM", NextNumber = 11 });
            await Assert.That((await _seriesClient.Get(series.Id)).NextNumber).IsEqualTo(11);

            // Editing an invoice keeps its series and number.
            InvoiceUpdateRequest edit = UpdateRequestFromInvoice(afterRaise);
            edit.Comments = "Edited";
            await _invoiceClient.Update(edit);
            InvoiceResponse afterEdit = await GetInvoice(afterRaise.Id);
            await AssertInvoiceDataUnchanged(afterEdit, afterRaise);
            await Assert.That(afterEdit.Comments).IsEqualTo("Edited");
            await Assert.That(afterEdit.Status).IsEqualTo(afterRaise.Status);

            // A customer with invoices can be edited while it keeps its series. Its old invoices show the edited
            // customer and keep their series, number and lines.
            CustomerUpdateRequest customerUpdate = new()
            {
                Id = customer.Id,
                SeriesId = series.Id,
                Email = "chained@citadel.com",
                CompanyName = "Novices of the Citadel",
                CompanyNumber = "NOV-2",
                Street = "Library 4",
                City = "Old Oldtown",
                State = "The Arbor",
                Phone = "+100000099"
            };
            await _customerClient.Update(customerUpdate);

            CustomerResponse updatedCustomer = await _customerClient.Get(customer.Id);
            await Assert.That(updatedCustomer.Id).IsEqualTo(customerUpdate.Id);
            await Assert.That(updatedCustomer.SellerId).IsEqualTo(seller.Id);
            await Assert.That(updatedCustomer.SeriesId).IsEqualTo(customerUpdate.SeriesId);
            await Assert.That(updatedCustomer.SeriesName).IsEqualTo("NUM");
            await Assert.That(updatedCustomer.Email).IsEqualTo(customerUpdate.Email);
            await Assert.That(updatedCustomer.CompanyName).IsEqualTo(customerUpdate.CompanyName);
            await Assert.That(updatedCustomer.CompanyNumber).IsEqualTo(customerUpdate.CompanyNumber);
            await Assert.That(updatedCustomer.Street).IsEqualTo(customerUpdate.Street);
            await Assert.That(updatedCustomer.City).IsEqualTo(customerUpdate.City);
            await Assert.That(updatedCustomer.State).IsEqualTo(customerUpdate.State);
            await Assert.That(updatedCustomer.Phone).IsEqualTo(customerUpdate.Phone);

            InvoiceResponse oldInvoiceAfterCustomerEdit = await GetInvoice(invoices[0].Id);
            invoices[0].CustomerName = updatedCustomer.CompanyName;
            await AssertInvoiceDataUnchanged(oldInvoiceAfterCustomerEdit, invoices[0]);
            await Assert.That(oldInvoiceAfterCustomerEdit.Comments).IsEqualTo(invoices[0].Comments);
            await Assert.That(oldInvoiceAfterCustomerEdit.Status).IsEqualTo(invoices[0].Status);

            // A series its customer and invoices use can't be deleted; the customer's foreign key answers.
            error = (await Assert.ThrowsAsync<ClientAPIException>(() => _seriesClient.Delete(series.Id)))!.Error!;
            expectedError = new("Validation failure", "Can not delete (please clear all dependants) or update (item not found): customers_series_id", HttpStatusCode.BadRequest);
            await expectedError.CheckErrors(error);

            // Invoices created at the same time get different, consecutive numbers.
            Task<InvoiceResponse>[] adds = Enumerable.Range(0, 10).Select(i => AddInvoice(forOtherCustomer: i % 2 == 1)).ToArray();
            await Task.WhenAll(adds);

            await Assert.That(adds.Select(a => a.Result.InvoiceNumber).OrderBy(n => n).ToList())
                .IsEquivalentTo(Enumerable.Range(11, 10).ToList());
            await Assert.That((await _seriesClient.Get(series.Id)).NextNumber).IsEqualTo(21);

            // When the next number can't be reserved any more, the series is full.
            await _seriesClient.Update(new SeriesUpdateRequest { Id = series.Id, Name = "NUM", NextNumber = int.MaxValue - 1 });
            InvoiceResponse lastInvoice = await AddInvoice();
            await Assert.That(lastInvoice.InvoiceNumber).IsEqualTo(int.MaxValue - 1);

            error = (await Assert.ThrowsAsync<ClientAPIException>(() => AddInvoice()))!.Error!;
            expectedError = new("Validation failure", $"Invoice was not created: customer id {customer.Id} is no longer in series id {series.Id}, or the series has no numbers left", HttpStatusCode.BadRequest);
            await expectedError.CheckErrors(error);
            await Assert.That((await _seriesClient.Get(series.Id)).NextNumber).IsEqualTo(int.MaxValue);

            succeeded = true;
        }
        finally
        {
            List<Func<Task>> steps = [
                .. invoiceIds.ToList().Select<Guid, Func<Task>>(id => () => _invoiceClient.Delete(id)),
                .. itemIds.Select<Guid, Func<Task>>(id => () => _itemClient.Delete(id)),
                .. customerIds.Select<Guid, Func<Task>>(id => () => _customerClient.Delete(id))
            ];
            if (seriesId is not null)
                steps.Add(() => _seriesClient.Delete(seriesId.Value));
            if (sellerId is not null)
                steps.Add(() => _sellerClient.Delete(sellerId.Value));
            if (userId is not null)
                steps.Add(() => _userClient.Delete(userId.Value));

            List<Exception> failures = await CleanUp(steps);
            if (succeeded && failures.Count > 0)
                throw new AggregateException("Clean-up failed", failures);
        }
    }

    private static Guid _generateInvoiceId;

    [Test]
    [DependsOn(nameof(InvoiceGetAll_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_Valid_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagesOfOne_Success))]
    [DependsOn(nameof(InvoiceGetAllForSeller_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(InvoiceGetAllForSeller_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(InvoiceGetAllForUser_Valid_Success))]
    public async Task InvoiceGenerate_Prepare_Data()
    {
        var (_, customer, _, request, invoiceId) = await AddInvoiceWithOwnData(InvoiceTestDataSources.GenerateName);
        _generateInvoiceId = invoiceId;

        await AssertOwnInvoice(await GetInvoice(invoiceId), invoiceId, request, customer);
    }

    [Test]
    [DependsOn(nameof(InvoiceGenerate_Prepare_Data))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.GenerateData))]
    public async Task InvoiceGenerate_Valid_Success(TestCaseModel<InvoiceGenerateTestModel> testCase)
    {
        FileDownloadResponse file = await _invoiceClient.GeneratePDF(new InvoiceGenerateRequest
        {
            Id = _generateInvoiceId,
            LanguageCode = testCase.Data.LanguageCode,
            DocumentType = testCase.Data.DocumentType
        });

        await Assert.That(file.ContentType).IsEqualTo("application/pdf");
        await Assert.That(file.FileName).IsEqualTo(InvoiceTestDataSources.GenerateFileName);

        using MemoryStream content = new();
        await file.Content.CopyToAsync(content);
        await Assert.That(content.ToArray().Take(5).ToArray()).IsEquivalentTo("%PDF-"u8.ToArray());
    }

    [Test]
    [DependsOn(nameof(InvoiceGenerate_Valid_Success), [typeof(TestCaseModel<InvoiceGenerateTestModel>)], ProceedOnFailure = true)]
    [DependsOn(nameof(InvoiceGenerate_Invalid_Fail), [typeof(TestCaseError<InvoiceGenerateTestModel>)], ProceedOnFailure = true)]
    [DependsOn(nameof(InvoiceGenerate_EmptyId_Fail), ProceedOnFailure = true)]
    [DependsOn(nameof(InvoiceGenerate_NotFound_Fail), ProceedOnFailure = true)]
    public async Task InvoiceGenerate_CleanUp()
    {
        List<Func<Task>> steps = [];
        if (_generateInvoiceId != Guid.Empty)
            steps.Add(() => _invoiceClient.Delete(_generateInvoiceId));

        List<Exception> failures = await CleanUp(steps);
        if (failures.Count > 0)
            throw new AggregateException("Clean-up failed", failures);
    }

    [Test]
    [DependsOn(nameof(InvoiceGenerate_Prepare_Data))]
    [MethodDataSource(typeof(InvoiceTestDataSources), nameof(InvoiceTestDataSources.GenerateDataInvalid))]
    public async Task InvoiceGenerate_Invalid_Fail(TestCaseError<InvoiceGenerateTestModel> testCase)
    {
        InvoiceGenerateRequest request = new()
        {
            Id = _generateInvoiceId,
            LanguageCode = testCase.Data.LanguageCode,
            DocumentType = testCase.Data.DocumentType
        };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.GeneratePDF(request)))!.Error!;

        await testCase.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceGenerate_Prepare_Data))]
    public async Task InvoiceGenerate_EmptyId_Fail()
    {
        InvoiceGenerateRequest request = new() { Id = Guid.Empty };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.GeneratePDF(request)))!.Error!;

        ErrorModel expectedError = new("Validation failure", "Please specify invoice Id", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(InvoiceGenerate_Prepare_Data))]
    public async Task InvoiceGenerate_NotFound_Fail()
    {
        InvoiceGenerateRequest request = new() { Id = Guid.NewGuid() };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _invoiceClient.GeneratePDF(request)))!.Error!;

        ErrorModel expectedError = new("Entity not found", $"Invoice:{request.Id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }
}
