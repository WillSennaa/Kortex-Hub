using KortexHub.Domain.Entities;

namespace KortexHub.Application.Interfaces.Services;

public interface IPasswordHasher
{
    string GerarHash(string senha);
    bool Verificar(string senha, string senhaHash);
}