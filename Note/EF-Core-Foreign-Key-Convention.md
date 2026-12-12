# EF Core Foreign Key Naming Convention

When you define a foreign key property, EF Core looks for a name following this pattern:

```
NavigationPropertyName + PrimaryKeyPropertyName
```

## Example 1: User relationship

Your `User` model has:

```csharp
public int Id { get; set; }
```

Your navigation property in `QueueTicket` is:

```csharp
public User User { get; set; } = null!;
```

Therefore, the foreign key is:

```csharp
public int UserId { get; set; }
```

## Example 2: Service relationship

Your `Service` model has:

```csharp
public int Id { get; set; }
```

Your navigation property is:

```csharp
public Service Service { get; set; } = null!;
```

Therefore:

```csharp
public int ServiceId { get; set; }
```

## What if the primary key has a different name?

Imagine your model looks like this:

```csharp
public class Department
{
    public int DepartmentCode { get; set; }
}
```

And your navigation property is:

```csharp
public Department Department { get; set; } = null!;
```

Then the conventional foreign key name would be:

```csharp
public int DepartmentDepartmentCode { get; set; }
```

However, EF Core also recognizes the shorter `DepartmentId` convention in many cases when the property is the primary key, even if its actual name is different.

## Is this mandatory?

No! You can choose a different foreign key property name and explicitly configure the relationship using `[ForeignKey]` or Fluent API.

For example:

```csharp
public int CustomerReference { get; set; }

public User User { get; set; } = null!;
```

Configure it:

```csharp
modelBuilder.Entity<QueueTicket>()
    .HasOne(t => t.User)
    .WithMany()
    .HasForeignKey(t => t.CustomerReference);
```

## Recommendation

For QueueLess, follow the standard naming convention (`UserId`, `ServiceId`). It makes your code easier to understand and reduces unnecessary configuration.

---

# What does `null!` mean?

The `null!` syntax is part of C# nullable reference types (introduced in C# 8.0).

### The `!` (null-forgiving operator)

The `!` postfix operator tells the compiler: "I know better than you, this reference is not null." It suppresses nullable reference type warnings for that expression.

### The `null` part

Assigning `null` initializes the property to `null` at runtime.

### Combined: `= null!`

This means: "Initialize this property to `null` at runtime, but tell the compiler to treat it as non-null." It satisfies the compiler's requirement that non-nullable reference types be initialized, while deferring the actual assignment to later (e.g., via EF Core materialization, dependency injection, or constructor injection).

### Why use it?

In entity models, EF Core populates navigation properties when it loads entities from the database. At the point of object construction, the navigation property hasn't been loaded yet, so it would be `null`. Marking it `public User User { get; set; } = null!;` tells the compiler the property is non-nullable (so callers don't need to null-check it) while acknowledging it starts as `null` until EF Core assigns it.

### Equivalent without `null!`

If you did not use nullable reference types, you would simply write:

```csharp
public User User { get; set; }
```

But with nullable reference types enabled (default in modern .NET projects), a non-nullable reference type property must be initialized, hence the `= null!` pattern is commonly used in EF Core entity classes.
