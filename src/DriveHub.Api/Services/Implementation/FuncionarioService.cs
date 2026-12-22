using DriveHub.Api.Common;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Domain.Enums;
using DriveHub.Api.Domain.ValueObjects;
using DriveHub.Api.DTOs.Funcionario;
using DriveHub.Api.Repositories.Cammon;
using DriveHub.Api.Repositories.Interfaces;
using DriveHub.Api.Services.Interfaces;

namespace DriveHub.Api.Services.Implementation
{
    public class FuncionarioService : IFuncionarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly IEmpresaRepository _empresaRepository;

        public FuncionarioService(
            IUsuarioRepository usuarioRepository,
            IFuncionarioRepository funcionarioRepository,
            IEmpresaRepository empresaRepository)
        {
            _usuarioRepository = usuarioRepository;
            _funcionarioRepository = funcionarioRepository;
            _empresaRepository = empresaRepository;
        }

        public async Task<FuncionarioCadastradoResponseDto> RegistrarAsync(RegistrarFuncionarioDto dto, Guid empresaId)
        {
            var empresa = await _empresaRepository.GetByIdAsync(empresaId);
            if (empresa == null)
            {
                throw new ArgumentException("Empresa não encontrada.");
            }

            var nomeUsuarioGerado = GeradorNomeUsuario.Gerar(dto.Email);

            var usuarioExistente = await _usuarioRepository.ObterPorLoginAsync(nomeUsuarioGerado);
            if (usuarioExistente != null)
            {
                throw new InvalidOperationException($"O nome de usuário '{nomeUsuarioGerado}' já está em uso. Tente um e-mail diferente ou contate o suporte.");
            }

            var senhaTemporaria = GeradorSenhaTemporaria.Gerar();

            var email = new Email(dto.Email);
            var senha = new Senha(senhaTemporaria);

            var usuario = new Usuario(
                empresaId,
                nomeUsuarioGerado,
                email,
                senha,
                PerfilUsuario.Funcionario,
                primeiroAcesso: true // Explicito, embora já seja true por padrão no registro de novo usuario.
            );

            var funcionario = new Funcionario(
                dto.Nome,
                dto.DataAdmissao,
                dto.Salario,
                empresaId,
                usuario.Id
            );

            usuario.VincularFuncionario(funcionario.Id);

            await _usuarioRepository.AddAsync(usuario);
            await _funcionarioRepository.AddAsync(funcionario);

            await _usuarioRepository.SaveChangesAsync();

            return new FuncionarioCadastradoResponseDto
            {
                Nome = funcionario.Nome,
                Email = email.Endereco,
                NomeUsuario = usuario.NomeUsuario,
                SenhaTemporaria = senhaTemporaria,
                DataAdmissao = funcionario.DataAdmissao,
                Salario = funcionario.Salario
            };
        }
    }
}