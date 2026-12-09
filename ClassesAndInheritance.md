## Classes and Inheritance in C#

This tutorial covers how C# handles objects and inheritance. Runnable code is in [Classes.cs](https://github.com/HadearR/PLP-Csharp/blob/main/ConsoleApp1/Classes.cs).

### 1. Does C# support objects?
C# is an object-oriented language. Everything in C# is associated with classes and objects, along with its attributes and methods. Think of class as the blueprint for creating objects.


```csharp
class Dog 
{
  string breed = "Golden Retriever";

  static void Main(string[] args)
  {
    Dog myPet = new Dog();
    Console.WriteLine(myPet.breed);
  }
}
```
### 2. Are there naming conventions?
There are naming conventions, but the compiler doesn't enforce them. Following these helps your code be consistent with the rest of .NET.

| Element | Convention |
|---|---|
| Classes| `PascalCase` |
| Methods | `PascalCase`|
| Parameters | `camelCase`|
| Local variables | `camelCase` | 
| Private and internal non-constant fields | `_camelCase` |
| Static fields | prefix `s_` |
| Constants | `PascalCase` |
| Interfaces | start with a capital `I`|
| Attribute types |  ends with `Attribute` |

### 3. Does C# have standard methods for functions that serve a similar purpose across all objects?
The `Object` class is the base class of all .NET classes, so every class inherits from it.

| Method | What it does |
|---|---|
| `ToString()` | Returns a string that describes the object. |
| `Equals()` | Checks whether two objects are equal. |
| `GetHashCode()` | Returns a number for the object, used by hash tables. |
| `GetType()` | Gets the type of the object. |
| `ReferenceEquals()` | Checks whether two variables refer to the same object. |
| `MemberwiseClone()` | Makes a shallow copy of the object. |
| `Finalize()` | Lets an object clean up before it is removed by garbage collection. |

Classes often override some of these, such as `ToString()`, `Equals()`, `GetHashCode()`, and `Finalize()`. 

### 4. How does inheritance work? Does C# support multiple inheritance?
In C# you can inherit fields and methods from one class to another. Inheritance involves a child class and a parent class. To inherit from a class, use the `:` symbol.

- **Derived class (child):** the class that inherits from another class.
- **Base class (parent):** the class being inherited from.

It is useful for code reusability: you can reuse the fields and methods of an existing class when you create a new class.

```csharp
class Feline // base class (parent)
{
    public string Name;
}

class Cat : Feline // derived class (child): "Cat inherits from Feline"
{
    public bool IsIndoor;
}
```
C# does **not** support multiple inheritance of classes. A class can have only one base class.

### 5. How does C# deal with overloading method names and resolving those calls?
**Overloading** means several methods have the same name but different parameters. The compiler picks the right one based on the arguments you pass. You can overload by changing:

* the **number** of parameters
  
Syntax:
```csharp
int Add(int a, int b)
int Add(int a, int b, int c)
```
* the **data types** of the parameters

Syntax:
```csharp
int Multiply(int a, int b)
double Multiply(double a, double b)
```

* the **order** of the parameters
  
Syntax:
```csharp
void Display(string name, int id)
void Display(int id, string name)
```
Changing only the return type or parameter names does not create method overloading.

**How a call is resolved:** If the arguments don't exactly match any method, the compiler tries implicit type conversions to find "the most suitable overloaded method." If two methods fit equally well, the compiler reports an ambiguous method call error.

### 6. Is there anything else that's important to know about objects and inheritance?

| Method Overloading | Method Overriding |
|---|---|
| Uses the same method name with different parameter signatures. | Uses the same method signature with a new implementation. |
| Represents compile-time polymorphism. | Represents runtime polymorphism. |
| Can involve methods declared in the same class or inherited methods. | Requires inheritance. |
| Does not require `virtual` or `override` keywords. | Uses `override` to override an inherited `virtual` or `abstract` method. |
| Return type alone cannot distinguish overloads. | Return type must be compatible with the overridden method. |

A class or an overridden method can be marked `sealed` to stop further inheriting or overriding.

Syntax:
```csharp
sealed class Vehicle { }
class Car : Vehicle { }   // error: a sealed class can't be inherited
```

### References
[C# Classes and Objects](https://www.w3schools.com/cs/cs_classes.php)

[C# identifier naming rules and conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/identifier-names)

[Object Class](https://learn.microsoft.com/en-us/dotnet/api/system.object?view=net-11.0)

[C# Inheritance](https://www.w3schools.com/cs/cs_inheritance.php)

[Method OVerloading in C#](https://www.geeksforgeeks.org/c-sharp/method-overloading-in-c-sharp/)
