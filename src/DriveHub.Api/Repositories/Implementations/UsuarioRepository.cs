using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Cammon;
using DriveHub.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Repositories.Implementations
{
    public class UsuarioRepository : RepositoryBase<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(AppDbContext context) : base(context) { }

        //Método específico deste repositório
        public async Task<Usuario?> ObterPorLoginAsync(string login)
        {
            var inputNormalizado = login.Trim().ToLower();
            return await _context.Usuarios
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(u => u.Ativo)
                .FirstOrDefaultAsync(u =>
                u.NomeUsuario.Equals(inputNormalizado, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Endereco.Equals(inputNormalizado, StringComparison.OrdinalIgnoreCase));
        }
    }
}