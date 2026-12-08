# StudentGrades – „Лов на бъгове“

**Учебна практика по Софтуерно инженерство:** .NET 8, C#, NUnit, Visual Studio 2022.

## Как се стартира

1. Разархивирайте ZIP файла.
2. Отворете `StudentGrades.sln` във Visual Studio 2022 с инсталиран **.NET 8 SDK**.
3. Изчакайте **Restore NuGet Packages**. За първото възстановяване на пакетите е необходим интернет.
4. Изберете **Build → Build Solution**.
5. Отворете **Test → Test Explorer** и стартирайте началния примерен тест. Той трябва да е успешен.
6. Дописвайте NUnit тестовете във файла `StudentGrades.Tests/GradeServiceTests.cs`.
7. След откриване на дефектите коригирайте **само** реализацията в `StudentGrades/GradeService.cs`; не променяйте очакваните резултати в тестовете.

Алтернатива от терминала (ако .NET 8 SDK е инсталиран):

```bash
dotnet restore StudentGrades.sln
dotnet test StudentGrades.sln
```

## Изисквания към правилното поведение

- `CalculateAverage(int[] grades)` – аритметично средно като `double`, без закръгляване до цяло число.
- `IsPassing(double average)` – `true`, ако средният успех е **поне 3.00**, иначе `false`.
- `GetHighestGrade(int[] grades)` – най-високата оценка, независимо от позицията ѝ в масива.
- `CountExcellent(int[] grades)` – брой на оценките **точно 6** (оценка 5 не се брои).
- За методите, приемащи масив: при `null` трябва да се хвърля `ArgumentNullException`, а при празен масив – `ArgumentException`, **с изключение на `CountExcellent`**, при който празен масив връща 0. `CountExcellent(null)` трябва да хвърля `ArgumentNullException`.
- Приемаме, че числата в непразния масив са валидни оценки от 2 до 6. **Не се изисква** валидиране на числата извън този диапазон.

**Важно:** Приложението умишлено съдържа дефекти. Целта е чрез тестовете да ги откриете и поправите; не очаквайте всички ваши нови тестове да преминават от първия път.

## Структура

```
StudentGrades.sln
StudentGrades/
    StudentGrades.csproj
    GradeService.cs          # начален код с дефекти
StudentGrades.Tests/
    StudentGrades.Tests.csproj
    GradeServiceTests.cs     # 1 демонстрационен тест + място за вашите
```

## Ако не виждате тестовете

- Проверете, че проектът е построен без грешки (Build Solution).
- Проверете `StudentGrades.Tests` и дали е възстановил пакетите **NUnit**, **NUnit3TestAdapter** и **Microsoft.NET.Test.Sdk**.
- Отворете отново Test Explorer (Test → Test Explorer).

**Не е необходима база данни, акаунт за GitHub или работещ интернет след първия NuGet restore.**
