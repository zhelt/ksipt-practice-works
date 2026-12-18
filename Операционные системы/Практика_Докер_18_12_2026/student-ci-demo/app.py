def add(a: float, b: float) -> float:
    return a + b

def divide(a: float, b: float) -> float:
    if b == 0:
        raise ValueError("Деление на ноль запрещено!")
    return a / b

def is_even(number: int) -> bool:
    return number % 2 == 0

if __name__ == "__main__":
    print("=== Приложение student-ci-demo запущено внутри контейнера ===")
    print(f"Проверка сложения: 10 + 5 = {add(10, 5)}")
    print(f"Проверка деления: 10 / 2 = {divide(10, 2)}")