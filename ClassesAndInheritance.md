## Classes and Inheritance in C#

This tutorial covers how C# handles objects and inheritance. Runnable code is in [Classes.cs](https://github.com/HadearR/PLP-Csharp/blob/main/ConsoleApp1/Classes.cs).

### 1. Does C# support objects?
Yes. C# is an object-oriented language. Everything in C# is associated with classes and objects, along with its attributes and methods. Think of class as the blueprint for creating objects.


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
| What you're naming | Convention |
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

### 4. How does inheritance work? Does C# support multiple inheritance?

### 5. How does C# handle overloading and resolving method calls?

### 6. Is there anything else that's important to know about objects and inheritance?

### References
[C# Classes and Objects](https://www.w3schools.com/cs/cs_classes.php)
