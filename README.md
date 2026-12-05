# TestForge.Reqnroll.TableAssist

[![.NET](https://img.shields.io/badge/.NET-10.0-blue)](https://dotnet.microsoft.com/download)
[![C#](https://img.shields.io/badge/C%23-14.0-blue)](https://learn.microsoft.com/dotnet/csharp/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

Reqnroll DataTable mapping helpers for objects that Reqnroll cannot construct directly.

## Why this library exists

Reqnroll's built-in `CreateInstance<T>()` and `CreateSet<T>()` require Reqnroll to create every target type. They are not a good fit when a type uses constructor parameters, private construction, `init`-only state, generated identifiers, or custom initialization invariants.

For example:

```csharp
public sealed class Order
{
	public Order(string customerId)
	{
		CustomerId = customerId;
		OrderId = Guid.NewGuid().ToString("N");
	}

	public string OrderId { get; }
	public string CustomerId { get; }
	public decimal TotalAmount { get; set; }
}
```

Reqnroll cannot supply `customerId` to this constructor. TestForge.Reqnroll.TableAssist lets the test provide a factory for every row:

```csharp
[Given("I have orders for customer {string}")]
public void CreateOrders(string customerId, DataTable table)
{
	var orders = table.CreateSet(() => new Order(customerId));

	foreach (var order in orders)
	{
		Assert.That(order.CustomerId, Is.EqualTo(customerId));
		Assert.That(order.OrderId, Is.Not.Empty);
	}
}
```

Each row receives a newly constructed `Order`, so constructor logic and generated state are preserved.

## Installation

```shell
dotnet add package TestForge.Reqnroll.TableAssist
```

```csharp
using TestForge.Reqnroll.TableAssist;
```

## Create a set from a horizontal table

```gherkin
| FirstName | LastName | Age |
| John      | Doe      | 30  |
| Jane      | Smith    | 25  |
```

```csharp
public sealed class Person
{
	public string FirstName { get; init; } = string.Empty;
	public string LastName { get; init; } = string.Empty;
	public int Age { get; init; }
}

var persons = table.CreateSet<Person>();
```

## Create one instance

### Horizontal table

```gherkin
| Name | Age |
| John | 30  |
```

```csharp
var person = table.CreateInstance<Person>();
```

### Vertical table

```gherkin
| Property | Value |
| Name     | Alice |
| Age      | 28    |
```

```csharp
var person = table.CreateInstance<Person>();
```

## Read-only and required state

Types can use `init` properties, read-only backing fields, and `required` members:

```csharp
public sealed class Product
{
	public required string Name { get; init; }
	public decimal Price { get; init; }
}

var product = table.CreateInstance<Product>();
```

CreateSet and CreateInstance invoke usable parameterless constructors normally. They do not bypass constructors or property initializers.

Use the factory overload when no usable parameterless constructor exists:

```csharp
var product = table.CreateInstance(
	() => new Product("Default catalog name"));
```

## Computed properties

A get-only property is not assigned from a table column. This makes DataTables convenient for Reqnroll assertion scenarios:

```csharp
public sealed class Person
{
	public string FirstName { get; init; } = string.Empty;
	public string LastName { get; init; } = string.Empty;
	public int Age { get; init; }

	public string FullName => $"{FirstName} {LastName}";
	public bool IsAdult => Age >= 18;
}
```

```gherkin
| FirstName | LastName | Age | FullName | IsAdult |
| John      | Doe      | 25  | John Doe | true    |
```

The `FullName` and `IsAdult` table values are ignored; the object calculates them from `FirstName`, `LastName`, and `Age`.

## Strict mapping

Unknown member names throw by default:

```csharp
var persons = table.CreateSet<Person>();
```

To preserve backward-compatible lenient behavior explicitly:

```csharp
var options = new TableMappingOptions
{
	ThrowOnUnknownMembers = false
};

var persons = table.CreateSet<Person>(options);
```

`ThrowOnUnreadableMembers` also exists for stricter control over members that cannot be assigned.

## API reference

```csharp
CreateSet<T>(DataTable table)
CreateSet<T>(DataTable table, TableMappingOptions options)
CreateSet<T>(DataTable table, Func<T> factory)
CreateSet<T>(DataTable table, Func<T> factory, TableMappingOptions options)

CreateInstance<T>(DataTable table)
CreateInstance<T>(DataTable table, TableMappingOptions options)
CreateInstance<T>(DataTable table, Func<T> factory)
CreateInstance<T>(DataTable table, Func<T> factory, TableMappingOptions options)
```

## Supported values

- `string`
- primitives and nullable primitives
- `decimal`, `double`, `float`
- `bool`
- `DateTime`, `DateTimeOffset`
- `Guid`
- types supported by Reqnroll value retrievers

## Table formats

### Horizontal

Each header is a property or field name, and each row creates one object.

### Vertical

The table has exactly two columns. The first identifies a property or field, and the second contains its value.

## Validation rules

- `CreateInstance` requires at least one table row.
- Horizontal `CreateInstance` tables require exactly one data row.
- Vertical `CreateInstance` tables require exactly two columns.
- A null table or factory throws `ArgumentNullException`.
- A factory returning null throws `InvalidOperationException`.
- Constructor failures are reported with a clear `InvalidOperationException` and factory guidance.

## Repository

[https://github.com/taja01/TestForge.Reqnroll.TableAssist](https://github.com/taja01/TestForge.Reqnroll.TableAssist)

## License

MIT. See [LICENSE](LICENSE).
