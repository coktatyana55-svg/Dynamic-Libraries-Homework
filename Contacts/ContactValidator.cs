using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Contacts;

// Завдання 3. Створіть DLL зі статичними методами перевірки ПІБ, віку,
// телефону й email. Підключіть її до іншого проєкту й перевірте методи.
public static class ContactValidator
{
    public static bool IsName(string value) => Regex.IsMatch(value, @"\A\p{L}+(?: +\p{L}+)*\z");

    public static bool IsAge(string value) => Regex.IsMatch(value, @"\A[0-9]+\z");

    public static bool IsPhone(string value) => Regex.IsMatch(value, @"\A\+380[0-9]{9}\z");

    public static bool IsEmail(string value)
    {
        return Regex.IsMatch(value, @"\A[^\s@]+@[^\s@.]+(?:\.[^\s@.]+)+\z") &&
            MailAddress.TryCreate(value, out var address) && address.Address == value;
    }
}
