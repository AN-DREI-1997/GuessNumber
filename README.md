Отчёт: что сделано по каждому принципу

1. Принцип единственной ответственности (SRP) — 2 балла
Ответственность разнесена по классам, каждый меняется по одной причине:
Класс	Единственная причина изменения
GameSettings	Правила валидности настроек
ISettingsProvider / AppSettingsProvider	Откуда берутся настройки
ISecretProvider / RandomSecretProvider / FixedSecretProvider	Как генерируется число
IComparator / ClassicComparator / HotColdComparator	Как сравниваются догадка и секрет
IReader / IWriter / ConsoleIO	Как вводится/выводится текст
Game	Только оркестрация игрового цикла
Game не знает, откуда число, как оно сравнивается и куда выводится — он лишь управляет циклом попыток. Наивный вариант «всё в Main» менялся бы сразу по пяти причинам; здесь каждая причина изолирована.

2. Принцип инверсии зависимостей (DIP) — 1 балл
Game зависит только от абстракций: ISecretProvider, IReader, IWriter, IComparator, ISettingsProvider. Ни одного new Random(), Console.ReadLine() или Console.WriteLine() внутри Game.
Все зависимости внедряются через конструктор (Program.cs собирает граф). Следствие — в тестах Game собирается с FixedSecretProvider и ScriptedReader без моков Random/Console.

3. Принцип разделения интерфейса (ISP) — 2 балла
«Толстый» интерфейс IIO разбит на два узких:

IReader — только ReadGuess();

IWriter — только Show(string).

ConsoleIO реализует оба, а тестовые ScriptedReader и CollectingWriter — только нужный. Логгер или файловый вывод реализует только 
IWriter
 и не обязан тащить 
ReadGuess
. Клиенты не зависят от методов, которые не используют.

4. Принцип открытости/закрытости (OCP) — 2 балла
Game закрыт для модификации, но открыт для расширения. Демонстрация:

добавлено правило «горячо/холодно» — новый класс HotColdComparator, Game не изменён;
добавлен детерминированный источник — новый класс FixedSecretProvider, Game не изменён;
добавление файлового вывода или веб-UI — новый IWriter, Game не изменён.

Тест HotCold_Comparator_Can_Be_Substituted показывает расширение без правки игрового цикла.

5. Принцип подстановки Барбары Лисков (LSP) — 2 балла
Все реализации соблюдают контракты базовых интерфейсов и взаимозаменяемы в Game:

ISecretProvider.GetSecret(low, high) — «вернуть int в диапазоне [low, high]». RandomSecretProvider возвращает случайное в диапазоне; FixedSecretProvider возвращает заранее заданное (валидное) число. Обе реализации корректно подставляются.

IComparator.Compare(guess, secret) — «вернуть "EQUAL" при совпадении, иначе строку-подсказку». ClassicComparator и HotColdComparator соблюдают контракт; Game проверяет только result == "EQUAL", поэтому любая реализация работает одинаково.

Тесты Player_Wins_When_Guesses_Secret и HotCold_Comparator_Can_Be_Substituted подтверждают: подстановка FixedSecretProvider вместо RandomSecretProvider и HotColdComparator вместо ClassicComparator не ломает Game.


