public class ClientService : IClientService
{
    public string FormatClient(Client client)
    {
        return $"Клиент: {client.Name} | Курс: {client.Course} | Тел: {client.Phone}";
    }
}