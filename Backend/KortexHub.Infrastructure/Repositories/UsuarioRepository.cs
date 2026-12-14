using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly KortexDbContext _context;

    public UsuarioRepository(KortexDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var emailNormalizado = Usuario.NormalizarEmail(email);

        // lower(email) usa o índice único ux_usuarios_email.
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado, cancellationToken);
    }

    public async Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var emailNormalizado = Usuario.NormalizarEmail(email);

        return await _context.Usuarios
            .AnyAsync(u => u.Email.ToLower() == emailNormalizado, cancellationToken);
    }

    public async Task<IReadOnlyList<Usuario>> ListarAdminsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.TipoUsuario == TipoUsuario.Admin)
            .OrderBy(u => u.Nome)
            .ThenBy(u => u.Sobrenome)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> ContarAdminsAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Usuarios
            .CountAsync(u => u.TipoUsuario == TipoUsuario.Admin && u.Status == StatusUsuario.Ativo, cancellationToken);
    }

    public async Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        await _context.Usuarios.AddAsync(usuario, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
