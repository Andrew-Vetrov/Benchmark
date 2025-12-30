# Приложение BenchmarkRunner

Это консольное приложение запускает тесты производительности, реализованные в библиотеке ReflectionBenchmark.

## Использование

Чтобы запустить бенчмарки:

```bash
dotnet run -c Release
```

Или:

```bash
dotnet run --project BenchmarkRunner/BenchmarkRunner.csproj -c Release
```

Приложение выполнит следующие действия:

1. Выполнит все тесты производительности в классе `MethodInvocationBenchmark`
2. Отобразит результаты в консоли
3. Сгенерирует подробные отчеты в форматах CSV и HTML в каталоге `BenchmarkDotNet.Artifacts/results`
