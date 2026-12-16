namespace Geometry;

// Завдання 1. Створіть DLL зі статичними методами підрахунку площ квадрата,
// прямокутника й трикутника. Підключіть її до іншого проєкту й перевірте методи.
public static class Areas
{
    public static double Square(double side) => Rectangle(side, side);

    public static double Rectangle(double width, double height)
    {
        ValidateLength(width, nameof(width));
        ValidateLength(height, nameof(height));
        return width * height;
    }

    public static double Triangle(double baseLength, double height)
    {
        ValidateLength(baseLength, nameof(baseLength));
        ValidateLength(height, nameof(height));
        return baseLength * (height / 2);
    }

    private static void ValidateLength(double length, string name)
    {
        if (!double.IsFinite(length) || length <= 0)
            throw new ArgumentOutOfRangeException(name, "Розмір має бути додатним скінченним числом.");
    }
}
