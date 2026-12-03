using BillerContracts;
using BillerContracts.Clients;
using BillerContracts.Clients.Interfaces;
using BillerContracts.Enums;
using BillerContracts.Requests.Customer;
using BillerContracts.Requests.Item;
using BillerContracts.Requests.Seller;
using BillerContracts.Requests.Series;
using BillerContracts.Requests.User;
using BillerContracts.Responses;
using BillerContracts.Responses.Item;
using IntegrationTests.ApiClients;
using IntegrationTests.Models;
using System.Collections.Concurrent;
using System.Net;

namespace BillioIntegrationTest.Tests;

public static class ItemTestDataSources
{

    public static ConcurrentDictionary<string, ItemModel> SavedItems = new();
    public static IEnumerable<Func<TestCaseModel<ItemModel>>> AddData()
    {
        yield return () => new()
        {
            TestName = Names().First(),
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().First(),
                Name = Names().First(),
                Price = 123.1M,
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = Names().ToArray()[1],
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().ToArray()[1],
                Name = Names().ToArray()[1],
                Price = 666M,
                Quantity = 1234,
                CustomersOnly = true
            }
        };
    }
    public static IEnumerable<Func<TestCaseError<ItemModel>>> AddDataInvalid()
    {
        yield return () => new()
        {
            TestName = "Name with a character the PDF can't show",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please use only characters the invoice PDF can show in Name. Can't show: 🐉 (U+1F409)"
            },
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().First(),
                Name = "Dragon 🐉",
                Price = 111,
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = "No name",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify name"
            },
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().First(),
                Price = 111,
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = "No price",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please provide price that must be > 0"
            },
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().First(),
                Name = Names().First(),
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = "Price is 0",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please provide price that must be > 0"
            },
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().First(),
                Name = Names().First(),
                Quantity = 9999,
                Price = 0
            }
        };
        yield return () => new()
        {
            TestName = "No quantity",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify quantity"
            },
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().First(),
                Name = Names().First(),
                Price = 123.1M
            }
        };
        yield return () => new()
        {
            TestName = "Quantity -2",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Quantity can not be negative, except -1 quantity not used"
            },
            Data = new()
            {
                SellerEmail = SellerTestDataSources.Emails().First(),
                Name = Names().First(),
                Price = 123.1M,
                Quantity = -2,
            }
        };
        yield return () => new()
        {
            TestName = "No seller",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Key does not exist: items_seller_id"
            },
            Data = new()
            {
                Name = Names().First(),
                Price = 123.1M,
                Quantity = 9999
            }
        };
    }

    public static IEnumerable<Func<TestCaseError<ItemModel>>> UpdateDataInvalid()
    {
        yield return () => new()
        {
            TestName = "Name with a character the PDF can't show",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please use only characters the invoice PDF can show in Name. Can't show: 🐉 (U+1F409)"
            },
            Data = new()
            {
                Id = default,
                Name = "Dragon 🐉",
                Price = 123.1M,
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = "Random Id",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = "Entity not found",
                ExtendedMessage = "Change me"
            },
            Data = new()
            {
                Id = Guid.NewGuid(),
                Name = Names().First(),
                Price = 123.1M,
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = "No name",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify name"
            },
            Data = new()
            {
                Id = default,
                Price = 123.1M,
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = "No price",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please provide price that must be > 0"
            },
            Data = new()
            {
                Id = default,
                Name = Names().First(),
                Quantity = 9999
            }
        };
        yield return () => new()
        {
            TestName = "Price = 0",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please provide price that must be > 0"
            },
            Data = new()
            {
                Id = default,
                Name = Names().First(),
                Quantity = 9999,
                Price = 0
            }
        };
        yield return () => new()
        {
            TestName = "No quantity",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Please specify quantity"
            },
            Data = new()
            {
                Id = default,
                Name = Names().First(),
                Price = 123.1M
            }
        };
        yield return () => new()
        {
            TestName = "Quantity = -2",
            Error = new ErrorModel()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Validation failure",
                ExtendedMessage = "Quantity can not be negative, except -1 quantity not used"
            },
            Data = new()
            {
                Id = default,
                Name = Names().First(),
                Price = 123.1M,
                Quantity = -2
            }
        };
    }

    public static IEnumerable<string> Names()
    {
        yield return "Back stab";
        yield return "Remove identity";
    }

}

public partial class Tests
{
    private static readonly IItemClient _itemClient = TestClients.Item;
    public static ItemModel GetItemFromTest(string name)
    {
        return ItemTestDataSources.SavedItems[name];
    }

    [Test]
    [DependsOn(nameof(CustomerDelete_Valid_Success))]
    public async Task Item_BeforeTests_DBEmpty()
    {
        ItemListResponse response = await _itemClient.Get();

        await Assert.That(response.Items)
            .IsNotNull()
            .And.IsEmpty();
        await Assert.That(response.TotalCount).IsEqualTo(0);
    }


    [Test]
    [DependsOn(nameof(Item_BeforeTests_DBEmpty))]
    public async Task ItemGet_UndefinedPageSize_Fail()
    {
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Get(new ItemGetRequest { PageSize = UndefinedPageSize })))!.Error!;

        ErrorModel expectedError = new("Validation failure", UndefinedPageSizeMessage, HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Item_BeforeTests_DBEmpty))]
    public async Task ItemGet_EmptyCustomerId_Fail()
    {
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Get(new ItemGetRequest { CustomerId = Guid.Empty })))!.Error!;

        ErrorModel expectedError = new("Validation failure", "Please specify valid customer Id", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Item_BeforeTests_DBEmpty))]
    public async Task ItemGet_EmptySellerId_Fail()
    {
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Get(new ItemGetRequest { SellerId = Guid.Empty })))!.Error!;

        ErrorModel expectedError = new("Validation failure", "Please specify valid seller Id", HttpStatusCode.BadRequest);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Item_BeforeTests_DBEmpty))]
    [MethodDataSource(typeof(ItemTestDataSources), nameof(ItemTestDataSources.AddData))]
    [DisplayName("Item add, valid data: $testCase")]
    public async Task ItemAdd_Valid_Success(TestCaseModel<ItemModel> testCase)
    {
        ItemModel itemModel = testCase.Data;
        ItemAddRequest addRequest = new()
        {
            SellerId = SellerTestDataSources.SavedSellers[itemModel.SellerEmail].Id,
            Name = itemModel.Name,
            Quantity = itemModel.Quantity,
            Price = itemModel.Price,
            CustomersOnly = itemModel.CustomersOnly
        };

        AddResponse addResponse = await _itemClient.Add(addRequest);

        await Assert.That(addResponse.Id).IsNotDefault();

        ItemResponse getResponse = await _itemClient.Get(addResponse.Id);

        await Assert.That(getResponse).IsNotNull();
        await Assert.That(getResponse!.Id).IsEqualTo(addResponse.Id);
        await Assert.That(getResponse!.SellerId).IsEqualTo(addRequest.SellerId);
        await Assert.That(getResponse!.Name).IsEqualTo(addRequest.Name);
        await Assert.That(getResponse!.Price).IsEquivalentTo(addRequest.Price);
        await Assert.That(getResponse!.Quantity).IsEquivalentTo(addRequest.Quantity);
        await Assert.That(getResponse!.Version).IsEqualTo(1);
        await Assert.That(getResponse!.CustomersOnly).IsEqualTo(addRequest.CustomersOnly);
        await Assert.That(getResponse!.Customers).IsEmpty();

        ItemModel item = new()
        {
            SellerEmail = itemModel.SellerEmail,
            Id = getResponse.Id,
            Name = getResponse.Name,
            Price = getResponse.Price,
            Quantity = getResponse.Quantity,
            CustomersOnly = getResponse.CustomersOnly
        };

        if (!ItemTestDataSources.SavedItems.TryAdd(addRequest.Name, item))
            throw new Exception($"Item with name:{addRequest.Name} can not add to test data");
    }

    [Test]
    [MethodDataSource(typeof(ItemTestDataSources), nameof(ItemTestDataSources.AddDataInvalid))]
    [DependsOn(nameof(ItemAdd_Valid_Success), [typeof(TestCaseModel<ItemModel>)])]
    [DisplayName("Item add, invalid data: $testCase")]
    public async Task ItemAdd_InValid_Fail(TestCaseError<ItemModel> testCase)
    {
        ItemModel itemModel = testCase.Data;
        ItemAddRequest addRequest = new()
        {
            SellerId = string.IsNullOrEmpty(itemModel.SellerEmail)
                ? Guid.NewGuid()
                : SellerTestDataSources.SavedSellers[itemModel.SellerEmail].Id,
            Name = itemModel.Name,
            Price = itemModel.Price,
            Quantity = itemModel.Quantity
        };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Add(addRequest)))!.Error!;

        await testCase.Error!.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(ItemAdd_Valid_Success), [typeof(TestCaseModel<ItemModel>)])]
    public async Task ItemDelete_Valid_Success()
    {
        ItemAddRequest addRequest = new()
        {
            SellerId = SellerTestDataSources.SavedSellers[SellerTestDataSources.Emails().First()].Id,
            Name = "delete@me.com",
            Price = 999999999999999,
            Quantity = 1
        };

        AddResponse addResponse = await _itemClient.Add(addRequest);

        await _itemClient.Delete(addResponse.Id);

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Get(addResponse.Id)))!.Error!;
        ErrorModel expectedError = new("Entity not found", $"Item:{addResponse.Id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);

        // Its versions go with it
        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.GetVersions(addResponse.Id)))!.Error!;
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(ItemDelete_Valid_Success))]
    public async Task ItemDelete_InValid_Fail()
    {
        Guid id = Guid.NewGuid();

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Delete(id)))!.Error!;

        ErrorModel expectedError = new("Entity not found", $"Item:{id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(ItemDelete_Valid_Success))]
    public async Task ItemGetAll_Valid_Success()
    {
        ItemListResponse listResponse = await _itemClient.Get();

        await Assert.That(listResponse.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(2);
        await Assert.That(listResponse.TotalCount).IsEqualTo(2);
        await Assert.That(listResponse.Page).IsEqualTo(1);
        await Assert.That(listResponse.PageSize).IsEqualTo(PageSize.p25);
    }

    [Test]
    [DependsOn(nameof(ItemDelete_Valid_Success))]
    [DependsOn(nameof(ItemUpdate_Valid_Success), [typeof(string)])]
    public async Task ItemGetAll_SecondPage_Success()
    {
        ItemListResponse listResponse = await _itemClient.Get(new ItemGetRequest { Page = 2, PageSize = PageSize.p1 });

        await AssertItemPageOfOne(listResponse, 2);
    }

    [Test]
    [DependsOn(nameof(ItemDelete_Valid_Success))]
    [DependsOn(nameof(ItemUpdate_Valid_Success), [typeof(string)])]
    public async Task ItemGetAll_PagePastTheLast_ReturnsLastPage()
    {
        ItemListResponse listResponse = await _itemClient.Get(new ItemGetRequest { Page = int.MaxValue, PageSize = PageSize.p1 });

        await AssertItemPageOfOne(listResponse, 2);
    }

    [Test]
    [DependsOn(nameof(ItemDelete_Valid_Success))]
    [DependsOn(nameof(ItemUpdate_Valid_Success), [typeof(string)])]
    public async Task ItemGetAll_NegativePage_ReturnsFirstPage()
    {
        ItemListResponse listResponse = await _itemClient.Get(new ItemGetRequest { Page = -1, PageSize = PageSize.p1 });

        await AssertItemPageOfOne(listResponse, 1);
    }

    // The two saved items, one per page, after ItemUpdate_Valid_Success added "_new" to the name,
    // 666 to the price and 999 to the quantity, and turned CustomersOnly over
    private static async Task AssertItemPageOfOne(ItemListResponse listResponse, int expectedPage)
    {
        // Items are ordered by name: Back stab, then Remove identity
        string name = expectedPage == 1 ? ItemTestDataSources.Names().First() : ItemTestDataSources.Names().ToArray()[1];
        ItemModel expected = ItemTestDataSources.SavedItems[name];

        await Assert.That(listResponse.Items)
            .IsNotNull()
            .And.Count().IsEqualTo(1);
        await AssertUpdatedItem(listResponse.Items[0], expected);
        await Assert.That(listResponse.TotalCount).IsEqualTo(2);
        await Assert.That(listResponse.Page).IsEqualTo(expectedPage);
        await Assert.That(listResponse.PageSize).IsEqualTo(PageSize.p1);
    }

    // A saved item as listed after ItemUpdate_Valid_Success: "_new" on the name, 666 on the price,
    // 999 on the quantity, CustomersOnly turned over, version 2, and no customers in a list
    private static async Task AssertUpdatedItem(ItemResponse listed, ItemModel expected)
    {
        await Assert.That(listed.Id).IsEqualTo(expected.Id);
        await Assert.That(listed.SellerId).IsEqualTo(SellerTestDataSources.SavedSellers[expected.SellerEmail].Id);
        await Assert.That(listed.Name).IsEqualTo(expected.Name + "_new");
        await Assert.That(listed.Price).IsEquivalentTo(expected.Price + 666);
        await Assert.That(listed.Quantity).IsEquivalentTo(expected.Quantity + 999);
        await Assert.That(listed.Version).IsEqualTo(2);
        await Assert.That(listed.CustomersOnly).IsEqualTo(!expected.CustomersOnly);
        await Assert.That(listed.Customers).IsEmpty();
    }

    // Each seller has one saved item. After ItemUpdate_Valid_Success the first one is customers-only
    // and the second one isn't: a seller's list shows its items either way.
    [Test]
    [DependsOn(nameof(ItemDelete_Valid_Success))]
    [DependsOn(nameof(ItemUpdate_Valid_Success), [typeof(string)])]
    public async Task ItemGetAllForSeller_Valid_Success()
    {
        for (int i = 0; i < 2; i++)
        {
            SellerModel seller = SellerTestDataSources.SavedSellers[SellerTestDataSources.Emails().ToArray()[i]];
            ItemModel expected = GetItemFromTest(ItemTestDataSources.Names().ToArray()[i]);

            ItemListResponse listResponse = await _itemClient.Get(new ItemGetRequest() { SellerId = seller.Id });

            await Assert.That(listResponse.Items)
                .IsNotNull()
                .And.Count().IsEqualTo(1);
            await Assert.That(listResponse.TotalCount).IsEqualTo(1);
            await Assert.That(listResponse.Page).IsEqualTo(1);
            await Assert.That(listResponse.PageSize).IsEqualTo(PageSize.p25);
            await AssertUpdatedItem(listResponse.Items[0], expected);
        }
    }

    // After ItemUpdate_Valid_Success: the first seller's item is customers-only with nobody listed, so
    // its customer sees nothing; the second seller's item is open to every customer of that seller
    [Test]
    [DependsOn(nameof(ItemDelete_Valid_Success))]
    [DependsOn(nameof(ItemUpdate_Valid_Success), [typeof(string)])]
    public async Task ItemGetAllForCustomer_Valid_Success()
    {
        Guid firstCustomerId = CustomerTestDataSources.SavedCustomers[CustomerTestDataSources.Emails().First()].Id;
        Guid secondCustomerId = CustomerTestDataSources.SavedCustomers[CustomerTestDataSources.Emails().ToArray()[1]].Id;
        ItemModel open = GetItemFromTest(ItemTestDataSources.Names().ToArray()[1]);

        ItemListResponse firstList = await _itemClient.Get(new ItemGetRequest() { CustomerId = firstCustomerId });

        await Assert.That(firstList.Items).IsEmpty();
        await Assert.That(firstList.TotalCount).IsEqualTo(0);

        ItemListResponse secondList = await _itemClient.Get(new ItemGetRequest() { CustomerId = secondCustomerId });

        await Assert.That(secondList.Items).Count().IsEqualTo(1);
        await Assert.That(secondList.TotalCount).IsEqualTo(1);
        await Assert.That(secondList.Page).IsEqualTo(1);
        await Assert.That(secondList.PageSize).IsEqualTo(PageSize.p25);
        await AssertUpdatedItem(secondList.Items[0], open);
    }

    [Test]
    [MethodDataSource(typeof(ItemTestDataSources), nameof(ItemTestDataSources.Names))]
    [DependsOn(nameof(ItemAdd_Valid_Success), [typeof(TestCaseModel<ItemModel>)])]
    [DisplayName("Item update, valid data: $name")]
    public async Task ItemUpdate_Valid_Success(string name)
    {
        ItemModel itemModel = GetItemFromTest(name);

        ItemUpdateRequest updateRequest = new()
        {
            Id = itemModel.Id,
            Name = itemModel.Name + "_new",
            Quantity = itemModel.Quantity + 999,
            Price = itemModel.Price + 666,
            CustomersOnly = !itemModel.CustomersOnly
        };

        await _itemClient.Update(updateRequest);

        ItemResponse getResponse = await _itemClient.Get(updateRequest.Id);

        await Assert.That(getResponse).IsNotNull();
        await Assert.That(getResponse!.Id).IsEqualTo(updateRequest.Id);
        await Assert.That(getResponse!.SellerId).IsEqualTo(SellerTestDataSources.SavedSellers[itemModel.SellerEmail].Id);
        await Assert.That(getResponse!.Name).IsEqualTo(updateRequest.Name);
        await Assert.That(getResponse!.Quantity).IsEquivalentTo(updateRequest.Quantity);
        await Assert.That(getResponse!.Price).IsEquivalentTo(updateRequest.Price);
        await Assert.That(getResponse!.Version).IsEqualTo(2);
        await Assert.That(getResponse!.CustomersOnly).IsEqualTo(updateRequest.CustomersOnly);
        await Assert.That(getResponse!.Customers).IsEmpty();
    }

    // Runs after the tests that count every item, because it adds one of its own
    [Test]
    [DependsOn(nameof(ItemGetAll_Valid_Success))]
    [DependsOn(nameof(ItemGetAll_SecondPage_Success))]
    [DependsOn(nameof(ItemGetAll_PagePastTheLast_ReturnsLastPage))]
    [DependsOn(nameof(ItemGetAll_NegativePage_ReturnsFirstPage))]
    [DependsOn(nameof(ItemGetAllForCustomer_Valid_Success))]
    [DependsOn(nameof(ItemGetAllForSeller_Valid_Success))]
    public async Task ItemVersions_Valid_Success()
    {
        ItemAddRequest addRequest = new()
        {
            SellerId = SellerTestDataSources.SavedSellers[SellerTestDataSources.Emails().First()].Id,
            Name = "Needle",
            Price = 10,
            Quantity = 1
        };
        // The API's clock may differ a little from this machine's
        DateTime before = DateTime.UtcNow.AddMinutes(-5);
        Guid id = (await _itemClient.Add(addRequest)).Id;

        // A price-only change and a name-only change each make a version; saving the same name and
        // price again, with only another quantity, makes none
        await _itemClient.Update(new ItemUpdateRequest { Id = id, Name = "Needle", Price = 15, Quantity = 1 });
        await _itemClient.Update(new ItemUpdateRequest { Id = id, Name = "Needle, sharpened", Price = 15, Quantity = 1 });
        await _itemClient.Update(new ItemUpdateRequest { Id = id, Name = "Needle, sharpened", Price = 15, Quantity = 4 });
        DateTime after = DateTime.UtcNow.AddMinutes(5);

        ItemVersionListResponse versions = await _itemClient.GetVersions(id);

        (string Name, decimal Price)[] expected = [("Needle", 10m), ("Needle", 15m), ("Needle, sharpened", 15m)];

        await Assert.That(versions.ItemId).IsEqualTo(id);
        await Assert.That(versions.Versions).Count().IsEqualTo(expected.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            // Oldest first
            await Assert.That(versions.Versions[i].Version).IsEqualTo(i + 1);
            await Assert.That(versions.Versions[i].Name).IsEqualTo(expected[i].Name);
            await Assert.That(versions.Versions[i].Price).IsEquivalentTo(expected[i].Price);
            await Assert.That(versions.Versions[i].ChangedDate.ToUniversalTime()).IsGreaterThanOrEqualTo(before)
                .And.IsLessThanOrEqualTo(after);
            if (i > 0)
                // Each update is its own call, so each version has its own, later time
                await Assert.That(versions.Versions[i].ChangedDate).IsGreaterThan(versions.Versions[i - 1].ChangedDate);
        }

        ItemResponse latest = await _itemClient.Get(id);

        await Assert.That(latest.Id).IsEqualTo(id);
        await Assert.That(latest.SellerId).IsEqualTo(addRequest.SellerId);
        await Assert.That(latest.CustomersOnly).IsFalse();
        await Assert.That(latest.Customers).IsEmpty();
        await Assert.That(latest.Name).IsEqualTo("Needle, sharpened");
        await Assert.That(latest.Price).IsEquivalentTo(15m);
        await Assert.That(latest.Quantity).IsEquivalentTo(4m);
        await Assert.That(latest.Version).IsEqualTo(3);

        // An old version has that version's name and price, and the item's current quantity
        ItemResponse first = await _itemClient.Get(id, 1);

        await Assert.That(first.Id).IsEqualTo(id);
        await Assert.That(first.SellerId).IsEqualTo(addRequest.SellerId);
        await Assert.That(first.CustomersOnly).IsFalse();
        await Assert.That(first.Customers).IsEmpty();
        await Assert.That(first.Name).IsEqualTo("Needle");
        await Assert.That(first.Price).IsEquivalentTo(10m);
        await Assert.That(first.Quantity).IsEquivalentTo(4m);
        await Assert.That(first.Version).IsEqualTo(1);

        await _itemClient.Delete(id);
    }

    [Test]
    [DependsOn(nameof(ItemAdd_Valid_Success), [typeof(TestCaseModel<ItemModel>)])]
    public async Task ItemGetVersion_NotFound_Fail()
    {
        Guid id = GetItemFromTest(ItemTestDataSources.Names().First()).Id;

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Get(id, 99)))!.Error!;

        ErrorModel expectedError = new("Entity not found", $"Item:{id} version 99 not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Item_BeforeTests_DBEmpty))]
    public async Task ItemGetVersions_NotFound_Fail()
    {
        Guid id = Guid.NewGuid();

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.GetVersions(id)))!.Error!;

        ErrorModel expectedError = new("Entity not found", $"Item:{id} not found", HttpStatusCode.NotFound);
        await expectedError.CheckErrors(error);
    }

    [Test]
    [MethodDataSource(typeof(ItemTestDataSources), nameof(ItemTestDataSources.UpdateDataInvalid))]
    [DependsOn(nameof(ItemAdd_Valid_Success), [typeof(TestCaseModel<ItemModel>)])]
    [DisplayName("Item update, invalid data: $testCase")]
    public async Task ItemUpdate_InValid_Fail(TestCaseError<ItemModel> testCase)
    {
        ItemModel item = testCase.Data;
        ItemUpdateRequest updateRequest = new()
        {
            Id = item.Id == default ? GetItemFromTest(ItemTestDataSources.Names().First()).Id : item.Id,
            Name = item.Name,
            Quantity = item.Quantity,
            Price = item.Price
        };

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.Update(updateRequest)))!.Error!;

        if (item.Id != default)
            testCase.Error!.ExtendedMessage = $"Item:{updateRequest.Id} not found";

        await testCase.CheckErrors(error);
    }

    // A user and seller that no other test reads (BIL-124 tests), or another seller of the given
    // user. Tests that use it add users, sellers and items, so they wait for
    // Invoice_BeforeTests_DBEmpty, which waits for every test that counts them.
    private static async Task<Guid> AddOwnSeller(string name, Guid? userId = null)
    {
        userId ??= (await _userClient.Add(new UserAddRequest()
        {
            Email = "user_" + name + "@nightswatch.com",
            Name = "Name_" + name,
            LastName = "LastName_" + name,
            Password = "StrongPassword"
        })).Id;

        AddResponse sellerAdd = await _sellerClient.Add(new SellerAddRequest()
        {
            UserId = userId.Value,
            Email = "seller_" + name + "@nightswatch.com",
            CompanyName = "Sel_" + name,
            CompanyNumber = "Sel-12122",
            Street = "Sel_Street",
            City = "Sel_City",
            State = "Sel_State",
            Phone = "Sel_Phone",
            BankName = "Sel_BankName",
            BankNumber = "Sel_BankNumber"
        });

        return sellerAdd.Id;
    }

    // That seller with two customers, Alfa and Beta (in company name order)
    internal static async Task<(Guid sellerId, Guid alfaId, Guid betaId)> AddOwnSellerWithCustomers(string name)
    {
        Guid sellerId = await AddOwnSeller(name);
        AddResponse seriesAdd = await _seriesClient.Add(new SeriesAddRequest() { SellerId = sellerId, Name = name.ToUpper() });

        async Task<Guid> AddCustomer(string customerName) => (await _customerClient.Add(new CustomerAddRequest()
        {
            SellerId = sellerId,
            Email = customerName + "_" + name + "@nightswatch.com",
            CompanyName = customerName + "_" + name,
            CompanyNumber = "CUS-12122",
            Street = "CUS_Street",
            City = "CUS_City",
            State = "CUS_State",
            Phone = "CUS_Phone",
            SeriesId = seriesAdd.Id
        })).Id;

        Guid alfaId = await AddCustomer("Alfa");
        Guid betaId = await AddCustomer("Beta");

        return (sellerId, alfaId, betaId);
    }

    // GET /items/{id}: the default version and the listed customers, each with the price it gets
    private static async Task AssertItemCustomers(Guid id, int defaultVersion, (Guid CustomerId, decimal Price)[] expected)
    {
        ItemResponse item = await _itemClient.Get(id);

        await Assert.That(item.Version).IsEqualTo(defaultVersion);
        await Assert.That(item.Customers).Count().IsEqualTo(expected.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            await Assert.That(item.Customers[i].CustomerId).IsEqualTo(expected[i].CustomerId);
            await Assert.That(item.Customers[i].Price).IsEquivalentTo(expected[i].Price);
        }
    }

    // GET /items with a seller or customer filter: the seller has only this item (quantity 1, as the
    // callers add it), at the version that filter sees
    private static async Task AssertListed(ItemGetRequest query, Guid sellerId, bool customersOnly, Guid itemId, int version, string name, decimal price)
    {
        ItemListResponse list = await _itemClient.Get(query);

        await Assert.That(list.Items).Count().IsEqualTo(1);
        await Assert.That(list.TotalCount).IsEqualTo(1);
        await Assert.That(list.Items[0].Id).IsEqualTo(itemId);
        await Assert.That(list.Items[0].SellerId).IsEqualTo(sellerId);
        await Assert.That(list.Items[0].Version).IsEqualTo(version);
        await Assert.That(list.Items[0].Name).IsEqualTo(name);
        await Assert.That(list.Items[0].Price).IsEquivalentTo(price);
        await Assert.That(list.Items[0].Quantity).IsEquivalentTo(1m);
        await Assert.That(list.Items[0].CustomersOnly).IsEqualTo(customersOnly);
        await Assert.That(list.Items[0].Customers).IsEmpty();
    }

    // GET /items/{id}: one listed customer's overrides, with their versions, oldest first
    private static async Task AssertCustomerPrices(Guid id, Guid customerId, (int Version, decimal Price)[] expected)
    {
        ItemCustomerResponse customer = (await _itemClient.Get(id)).Customers.Single(c => c.CustomerId == customerId);

        await Assert.That(customer.Prices).Count().IsEqualTo(expected.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            await Assert.That(customer.Prices[i].Version).IsEqualTo(expected[i].Version);
            await Assert.That(customer.Prices[i].Price).IsEquivalentTo(expected[i].Price);
        }
    }

    private static async Task AssertVersions(ItemVersionListResponse versions, Guid itemId, (int Version, string Name, decimal Price)[] expected)
    {
        await Assert.That(versions.ItemId).IsEqualTo(itemId);
        await Assert.That(versions.Versions).Count().IsEqualTo(expected.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            await Assert.That(versions.Versions[i].Version).IsEqualTo(expected[i].Version);
            await Assert.That(versions.Versions[i].Name).IsEqualTo(expected[i].Name);
            await Assert.That(versions.Versions[i].Price).IsEquivalentTo(expected[i].Price);
        }
    }

    // The plan's "How it works" steps: an item of one seller with customers Alfa and Beta, no invoices.
    // Version numbers come from the item; a customer's price sits on the version it was set at.
    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task ItemCustomerPrice_Success()
    {
        var (sellerId, alfaId, betaId) = await AddOwnSellerWithCustomers("Pyp");
        Guid id = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Web hosting", Price = 50, Quantity = 1 })).Id;

        await AssertItemCustomers(id, 1, []);
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 1, "Web hosting", 50);
        await AssertListed(new() { CustomerId = betaId }, sellerId, false, id, 1, "Web hosting", 50);

        // Alfa's own price, on the same version; a second price there is refused
        await _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest { Price = 45 });
        await AssertItemCustomers(id, 1, [(alfaId, 45m)]);
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 1, "Web hosting", 45);
        await AssertListed(new() { CustomerId = betaId }, sellerId, false, id, 1, "Web hosting", 50);
        await AssertListed(new() { SellerId = sellerId }, sellerId, false, id, 1, "Web hosting", 50);

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest { Price = 45 })))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} already has a price for item {id} version 1", HttpStatusCode.BadRequest).CheckErrors(error);

        // A new default price carries no customer price: Alfa is on the default there
        await _itemClient.Update(new ItemUpdateRequest { Id = id, Name = "Web hosting", Price = 55, Quantity = 1 });
        await AssertItemCustomers(id, 2, [(alfaId, 55m)]);
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 2, "Web hosting", 55);
        await AssertListed(new() { CustomerId = betaId }, sellerId, false, id, 2, "Web hosting", 55);

        // A rename too
        await _itemClient.Update(new ItemUpdateRequest { Id = id, Name = "Hosting", Price = 55, Quantity = 1 });
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 3, "Hosting", 55);
        await AssertListed(new() { CustomerId = betaId }, sellerId, false, id, 3, "Hosting", 55);

        // Alfa's own price at v3, set once; the item lists Alfa's overrides with their versions
        await _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest { Price = 90 });
        await AssertItemCustomers(id, 3, [(alfaId, 90m)]);
        await AssertCustomerPrices(id, alfaId, [(1, 45m), (3, 90m)]);
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 3, "Hosting", 90);
        await AssertListed(new() { CustomerId = betaId }, sellerId, false, id, 3, "Hosting", 55);

        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest { Price = 80 })))!.Error!;
        await new ErrorModel("Validation failure", $"Customer id {alfaId} already has a price for item {id} version 3", HttpStatusCode.BadRequest).CheckErrors(error);

        (int Version, string Name, decimal Price)[] itemOwn = [(1, "Web hosting", 50m), (2, "Web hosting", 55m), (3, "Hosting", 55m)];
        await AssertVersions(await _itemClient.GetVersions(id), id, itemOwn);
        // Beta never sees Alfa's prices
        await AssertVersions(await _itemClient.GetVersions(id, betaId), id, itemOwn);
        await AssertVersions(await _itemClient.GetVersions(id, alfaId), id, [(1, "Web hosting", 45m), (2, "Web hosting", 55m), (3, "Hosting", 90m)]);

        // Back to the default: no invoice uses v3, so Alfa's price there goes; v1 keeps 45
        await _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest());
        await AssertItemCustomers(id, 3, [(alfaId, 55m)]);
        await AssertCustomerPrices(id, alfaId, [(1, 45m)]);
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 3, "Hosting", 55);
        await AssertVersions(await _itemClient.GetVersions(id, alfaId), id, [(1, "Web hosting", 45m), (2, "Web hosting", 55m), (3, "Hosting", 55m)]);

        // An override equal to the default price is an override too
        await _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest { Price = 55 });
        await AssertCustomerPrices(id, alfaId, [(1, 45m), (3, 55m)]);
        await _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest());
        await AssertCustomerPrices(id, alfaId, [(1, 45m)]);

        // Unlisting: the price at v3 (70, unlike the default) goes with the listing
        await _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest { Price = 70 });
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 3, "Hosting", 70);
        await _itemClient.RemoveCustomer(id, alfaId);
        await AssertItemCustomers(id, 3, []);
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 3, "Hosting", 55);
        await AssertVersions(await _itemClient.GetVersions(id, alfaId), id, [(1, "Web hosting", 45m), (2, "Web hosting", 55m), (3, "Hosting", 55m)]);

        await _itemClient.Delete(id);
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task ItemCustomersOnly_Success()
    {
        var (sellerId, alfaId, betaId) = await AddOwnSellerWithCustomers("Grenn");
        Guid id = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Ravens", Price = 7, Quantity = 1, CustomersOnly = true })).Id;

        await Assert.That((await _itemClient.Get(new ItemGetRequest { CustomerId = betaId })).Items).IsEmpty();

        // Listed without a price: Beta sees it at the default price, Alfa still doesn't
        await _itemClient.SetCustomer(id, betaId, new ItemCustomerRequest());

        await AssertItemCustomers(id, 1, [(betaId, 7m)]);
        await AssertListed(new() { CustomerId = betaId }, sellerId, true, id, 1, "Ravens", 7);
        await Assert.That((await _itemClient.Get(new ItemGetRequest { CustomerId = alfaId })).Items).IsEmpty();

        await _itemClient.Delete(id);
    }

    [Test]
    [DependsOn(nameof(Item_BeforeTests_DBEmpty))]
    public async Task ItemSetCustomer_UnknownItem_Fail()
    {
        Guid id = Guid.NewGuid();
        Guid customerId = CustomerTestDataSources.SavedCustomers[CustomerTestDataSources.Emails().First()].Id;

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.SetCustomer(id, customerId, new ItemCustomerRequest { Price = 45 })))!.Error!;

        await new ErrorModel("Entity not found", $"Item:{id} not found", HttpStatusCode.NotFound).CheckErrors(error);
    }

    // On data of its own, so a broken rule can't change the items other tests read
    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task ItemSetCustomer_CustomerOfAnotherSeller_Fail()
    {
        var (sellerId, _, _) = await AddOwnSellerWithCustomers("Rast");
        var (_, otherAlfaId, _) = await AddOwnSellerWithCustomers("Karl");
        Guid id = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Rope", Price = 4, Quantity = 1 })).Id;

        // Another seller's customer, and so another user's
        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.SetCustomer(id, otherAlfaId, new ItemCustomerRequest { Price = 45 })))!.Error!;

        await new ErrorModel("Validation failure", $"Customer id {otherAlfaId} is invalid for seller id {sellerId}", HttpStatusCode.BadRequest).CheckErrors(error);
        await AssertItemCustomers(id, 1, []);

        await _itemClient.Delete(id);
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task ItemSetCustomer_PriceZero_Fail()
    {
        var (sellerId, alfaId, _) = await AddOwnSellerWithCustomers("Orell");
        Guid id = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Eagle", Price = 4, Quantity = 1 })).Id;

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.SetCustomer(id, alfaId, new ItemCustomerRequest { Price = 0 })))!.Error!;

        await new ErrorModel("Validation failure", "Please provide price that must be > 0", HttpStatusCode.BadRequest).CheckErrors(error);
        await AssertItemCustomers(id, 1, []);

        await _itemClient.Delete(id);
    }

    [Test]
    [DependsOn(nameof(Item_BeforeTests_DBEmpty))]
    public async Task ItemRemoveCustomer_UnknownItem_Fail()
    {
        Guid id = Guid.NewGuid();
        Guid customerId = CustomerTestDataSources.SavedCustomers[CustomerTestDataSources.Emails().First()].Id;

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _itemClient.RemoveCustomer(id, customerId)))!.Error!;

        await new ErrorModel("Entity not found", $"Item:{id} not found", HttpStatusCode.NotFound).CheckErrors(error);
    }

    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task SellerDelete_WhenHasItems_Fail()
    {
        Guid sellerId = await AddOwnSeller("Craster");
        Guid itemId = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Axe", Price = 3, Quantity = 1 })).Id;

        ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => _sellerClient.Delete(sellerId)))!.Error!;

        await new ErrorModel("Validation failure", "Can not delete (please clear all dependants) or update (item not found): items_seller_id", HttpStatusCode.BadRequest).CheckErrors(error);
        await Assert.That((await _itemClient.Get(itemId)).SellerId).IsEqualTo(sellerId);

        // Without the item the seller can be deleted
        await _itemClient.Delete(itemId);
        await _sellerClient.Delete(sellerId);

        error = (await Assert.ThrowsAsync<ClientAPIException>(() => _sellerClient.Get(sellerId)))!.Error!;
        await new ErrorModel("Entity not found", $"Invoice seller:{sellerId} not found", HttpStatusCode.NotFound).CheckErrors(error);
    }

    // A customer without invoices can be deleted while it is listed on an item with its own price
    [Test]
    [DependsOn(nameof(Invoice_BeforeTests_DBEmpty))]
    public async Task CustomerDelete_WhenListedOnItem_Success()
    {
        var (sellerId, alfaId, betaId) = await AddOwnSellerWithCustomers("Dolorous");
        Guid id = (await _itemClient.Add(new ItemAddRequest { SellerId = sellerId, Name = "Shovel", Price = 50, Quantity = 1 })).Id;
        await _itemClient.SetCustomer(id, betaId, new ItemCustomerRequest { Price = 45 });

        await _customerClient.Delete(betaId);

        await AssertItemCustomers(id, 1, []);
        // Beta's price went with Beta; no other customer ever saw it
        await AssertVersions(await _itemClient.GetVersions(id, alfaId), id, [(1, "Shovel", 50m)]);
        await AssertListed(new() { CustomerId = alfaId }, sellerId, false, id, 1, "Shovel", 50);

        await _itemClient.Delete(id);
    }

    public static async Task Item_Delete_All()
    {
        await DeleteAll.Run("Item", async () => (await _itemClient.Get()).Items.Select(item => item.Id), _itemClient.Delete);
    }
}
