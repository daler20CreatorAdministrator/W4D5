### Task 1
Create an abstract class called `Employee` with the following properties and methods:

- Abstract method: `CalculateSalary()` - Calculate and return the salary of the employee.
- Virtual method: `PrintDetails()` - Print details about the employee.

Implement two child classes, `Manager` and `Developer`, which inherit from the `Employee` class.
Override the `CalculateSalary()` and `PrintDetails()` methods in each child class to provide their specific implementations.

---

Создайте абстрактный класс под названием `Employee` со следующими свойствами и методами:

- Абстрактный метод: `CalculateSalary()` — вычисляет и возвращает зарплату сотрудника.
- Виртуальный метод: `PrintDetails()` — распечатывает информацию о сотруднике.

Реализуйте два дочерних класса: `Manager` и `Developer`, которые наследуются от класса `Employee`.
Переопределите методы `CalculateSalary()` и `PrintDetails()` в каждом дочернем классе, чтобы обеспечить их конкретную реализацию.

```mermaid
classDiagram
    Employee <|-- Manager
    Employee <|-- Developer
    <<Abstract>> Employee
    class Employee {
        -name: string
        +abstract CalculateSalary() double
        +virtual PrintDetails() string
    }
class Manager {
        -baseSalary : double
        -bonus : double
        +CalculateSalary() double
        +PrintDetails() string
    }
class Developer {
        -monthlyRate : double
        +CalculateSalary() double
        +PrintDetails() string
    }
```

##
### Task 2
Create an interface called `IPlayable` with the following methods:

- `Play()` - Prints a message indicating that the media has started playing.
- `Pause()` - Prints a message indicating that the media has been paused.

Implement the `IPlayable` interface in a class called `Song` and provide the necessary implementations for the methods to print appropriate messages about playback.

---

Создайте интерфейс под названием `IPlayable` со следующими методами:

- `Play()` — печатает сообщение о том, что воспроизведение началось.
- `Pause()` — печатает сообщение о том, что воспроизведение приостановлено.

Реализуйте интерфейс `IPlayable` в классе `Song` и предоставьте необходимые реализации методов для вывода соответствующих сообщений о воспроизведении.

```mermaid
classDiagram
    IPlayable <|-- Song
    IPlayable <|-- VideoClip
    <<Interface>> IPlayable
    class IPlayable {
        +Play() string
        +Pause() string
    }
class Song {
        -title : string
        -artist : string
        -duration : double
        +Song(string:title, string:artist, double:duration)
        +Play():string
        +Pause():string
    }
class VideoClip {
        -title : string
        -duration : double
        -resolution : string
        +VideoClip(string:title, double:duration, string:resolution)
        +Play():string
        +Pause():string
    }
```

##
### Task 3

Create a class called `Wallet` with the following properties, fields and methods:

Properties:
- `WalletId` (int) - Represents the wallet's identification number.
- `Owner` (string) - Represents the wallet owner's name.
- `balance` (decimal) - Represents the current balance.

Methods:
- `AddFunds(decimal amount)` - Adds the specified amount to the wallet.
- `Spend(decimal amount)` - Subtracts the specified amount from the wallet.
- `PrintStatement()` - Prints a statement with the wallet details and current balance.

---

Создайте класс `Wallet` со следующими свойствами и методами:

Характеристики:
- `WalletId` (int) — представляет идентификационный номер кошелька.
- `balance` (decimal) — представляет текущий баланс.
- `Owner` (string) — представляет имя владельца кошелька.

Методы:
- `AddFunds(decimal amount)` — пополняет кошелёк на указанную сумму.
- `Spend(decimal amount)` — списывает указанную сумму с кошелька.
- `PrintStatement()` — печатает выписку с данными кошелька и текущим балансом.

```mermaid
classDiagram
    class Wallet {
        +WalletId : int
        -balance : decimal
        +Owner : string
        +AddFunds(decimal amount) void
        +Spend(decimal amount) void
        +PrintStatement() void
    }
```
##
### Task 4
Create a class called `Store` that represents a simple store management system.
The `Store` class should have the following properties and methods:

Properties:
- `Name` (string) - Represents the name of the store.
- `Products` - Represents a collection (e.g., list, array) of product objects.

Methods:
- `AddProduct(Product product)` - Adds a product to the store.
- `RemoveProduct(Product product)` - Removes a product from the store.
- `SearchProduct(string name)` - Searches for a product by name and returns the product object.

Create a separate class called `Product` with the following properties:

Properties:
- `Name` (string) - Represents the name of the product.
- `Category` (string) - Represents the category of the product.
- `Price` (double) - Represents the price of the product.

---

Создайте класс под названием `Store`, который представляет простую систему управления магазином.
Класс `Store` должен иметь следующие свойства и методы:

Характеристики:
- `Name` (строка) — представляет название магазина.
- `Products` — представляет коллекцию (например, список, массив) объектов товара.

Методы:
- `AddProduct(Product product)` — добавляет товар в магазин.
- `RemoveProduct(Product product)` — удаляет товар из магазина.
- `SearchProduct(string name)` — ищет товар по названию и возвращает объект товара.

Создайте отдельный класс под названием `Product` со следующими свойствами:

Характеристики:
- `Name` (string) — представляет название товара.
- `Category` (string) — представляет категорию товара.
- `Price` (double) — представляет цену товара.

```mermaid
classDiagram
    class Store {
        +Name : string
        +Products : List<Product>
        +Store()
        +Store(string name)
        +AddProduct(Product product) void
        +RemoveProduct(Product product) void
        +SearchProduct(string name) Product
    }
class Product {
        +Name : string
        +Category : string
        +Price : double
        +Product()
        +Product(string name, string category, double price)
    }
```
