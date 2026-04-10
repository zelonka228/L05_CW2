// Task 2: Coupling
// Що зробити:
// 1) Прибрати жорсткі залежності (new ...) з UserService.
// 2) Ввести IUserRepository, IEmailSender.
// 3) Зібрати метрики зв'язаності до/після + quality gate.

// AFTER: dependency injection
var repository = new UserRepository();
var sender = new EmailSender();
var service = new UserService(repository, sender);
service.Register("user@example.com");

// BEFORE версія (закоментована для порівняння)
/*
public class UserServiceBefore
{
    public void Register(string email)
    {
        // BEFORE: високий coupling (прямі створення)
        // Direct instantiations: 2
        // Fan-out: 2
        // Abstraction ratio: 0/2 = 0
        var repository = new UserRepository();
        var sender = new EmailSender();

        repository.Save(email);
        sender.Send(email, "Welcome!");
    }
}
*/

// AFTER: низький coupling через інтерфейси
public interface IUserRepository
{
    void Save(string email);
}

public interface IEmailSender
{
    void Send(string email, string message);
}

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly IEmailSender _sender;

    public UserService(IUserRepository repository, IEmailSender sender)
    {
        _repository = repository;
        _sender = sender;
    }

    public void Register(string email)
    {
        // AFTER: нуль прямих створень
        // Direct instantiations: 0
        // Fan-out: 2 (але через абстракції)
        // Abstraction ratio: 2/2 = 1.0
        _repository.Save(email);
        _sender.Send(email, "Welcome!");
    }
}

public class UserRepository : IUserRepository
{
    public void Save(string email) => Console.WriteLine($"Saved: {email}");
}

public class EmailSender : IEmailSender
{
    public void Send(string email, string message) => Console.WriteLine($"Sent to {email}: {message}");
}
