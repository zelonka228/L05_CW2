// Task 2: Coupling
// Що зробити:
// 1) Прибрати жорсткі залежності (new ...) з UserService.
// 2) Ввести IUserRepository, IEmailSender.
// 3) Зібрати метрики зв'язаності до/після + quality gate.

var service = new UserService();
service.Register("user@example.com");

public class UserService
{
    public void Register(string email)
    {
        // BEFORE: високий coupling (прямі створення)
        var repository = new UserRepository();
        var sender = new EmailSender();

        repository.Save(email);
        sender.Send(email, "Welcome!");
    }
}

public class UserRepository
{
    public void Save(string email) => Console.WriteLine($"Saved: {email}");
}

public class EmailSender
{
    public void Send(string email, string message) => Console.WriteLine($"Sent to {email}: {message}");
}
