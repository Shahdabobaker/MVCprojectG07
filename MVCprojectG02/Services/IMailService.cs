using MVCprojectG02.Models;

namespace MVCprojectG02.Services;

public interface IMailService
{
    void SendEmail(Email email);
}