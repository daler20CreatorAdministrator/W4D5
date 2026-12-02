### Task 5 — Zoo Management System

**Идея:** одни животные умеют только летать, другие — только плавать, третьи — и то и другое, а некоторые — ни то ни другое. Программа должна на лету (через `is`/`as`, паттерн-матчинг) определять, какие интерфейсы реализует конкретный объект, и в зависимости от этого выполнять разное поведение — без `switch` по типу и без `if (animal is Duck)`.

Create a small Zoo management system that combines an abstract base class with **multiple interfaces implemented independently by different classes**.

- Abstract class `Animal`
  - Properties: `Name` (string), `Age` (int)
  - Abstract method: `MakeSound()` — returns/prints the animal's sound
  - Virtual method: `Describe()` — prints name + age, can be overridden

- Interfaces
  - `IFlyable` → method `Fly()`
  - `ISwimmable` → method `Swim()`

- Concrete classes (each inherits `Animal`, and implements 0, 1, or 2 interfaces):
  - `Sparrow : Animal, IFlyable`
  - `Fish : Animal, ISwimmable`
  - `Duck : Animal, IFlyable, ISwimmable`
  - `Dog : Animal` (implements neither)

- `Zoo` class
  - Holds `List<Animal> Animals`
  - `AddAnimal(Animal a)`
  - `PerformActivities()` — for every animal: call `MakeSound()`, then **check at runtime** whether it implements `IFlyable` and/or `ISwimmable` and call the relevant method(s); if neither, print `"{Name} just walks around."`
  - `PrintCapabilityReport()` — the actually tricky part: classify all animals into four groups — **Flyers only**, **Swimmers only**, **Both**, **Neither** — and print how many animals fall into each group and their names. This requires combining interface checks with grouping/counting logic, not just calling a method.

**Expected output (example):**
```
Sparrow makes a sound: Tweet!
Sparrow flies gracefully.

Duck makes a sound: Quack!
Duck flies gracefully.
Duck swims smoothly.

Dog makes a sound: Woof!
Dog just walks around.

--- Capability Report ---
Flyers only: Sparrow
Swimmers only: Fish
Both: Duck
Neither: Dog
```

---

### Task 5  — Система управления зоопарком

Создайте небольшую систему управления зоопарком, которая объединяет абстрактный базовый класс с **несколькими интерфейсами, реализуемыми разными классами независимо друг от друга**.

- Абстрактный класс `Animal`
  - Свойства: `Name` (string), `Age` (int)
  - Абстрактный метод: `MakeSound()` — возвращает/печатает звук животного
  - Виртуальный метод: `Describe()` — печатает имя и возраст, может быть переопределён

- Интерфейсы
  - `IFlyable` → метод `Fly()`
  - `ISwimmable` → метод `Swim()`

- Конкретные классы (каждый наследует `Animal` и реализует 0, 1 или 2 интерфейса):
  - `Sparrow : Animal, IFlyable`
  - `Fish : Animal, ISwimmable`
  - `Duck : Animal, IFlyable, ISwimmable`
  - `Dog : Animal` (не реализует ни одного интерфейса)

- Класс `Zoo`
  - Хранит `List<Animal> Animals`
  - `AddAnimal(Animal a)`
  - `PerformActivities()` — для каждого животного: вызвать `MakeSound()`, затем **проверить во время выполнения**, реализует ли объект `IFlyable` и/или `ISwimmable`, и вызвать соответствующий метод(ы); если ни один — напечатать `"{Name} просто гуляет."`
  - `PrintCapabilityReport()` — самая интересная часть: разбить всех животных на четыре группы — **только летающие**, **только плавающие**, **и то и другое**, **ни то ни другое** — и вывести список имён по каждой группе. Здесь нужно совместить проверку интерфейсов с группировкой/подсчётом, а не просто вызвать метод.

```mermaid
classDiagram
    Animal <|-- Sparrow
    Animal <|-- Fish
    Animal <|-- Duck
    Animal <|-- Dog
    IFlyable <|.. Sparrow
    IFlyable <|.. Duck
    ISwimmable <|.. Fish
    ISwimmable <|.. Duck
    <<Abstract>> Animal
    <<Interface>> IFlyable
    <<Interface>> ISwimmable
    class Animal {
        +Name : string
        +Age : int
        +abstract MakeSound() string
        +virtual Describe() void
    }
    class IFlyable {
        +Fly() void
    }
    class ISwimmable {
        +Swim() void
    }
    class Zoo {
        -Animals : List~Animal~
        +AddAnimal(Animal a) void
        +PerformActivities() void
        +PrintCapabilityReport() void
    }
```

**Почему это хорошо как бонус:** реализация каждого класса тривиальна (пара строк), но чтобы правильно написать `PerformActivities()` и особенно `PrintCapabilityReport()`, студенту нужно реально понять разницу между наследованием и реализацией интерфейса, научиться безопасно проверять `is IFlyable` / `as ISwimmable` и сообразить, как без хардкода типов сгруппировать объекты по комбинации возможностей — то есть логическая, а не техническая сложность.