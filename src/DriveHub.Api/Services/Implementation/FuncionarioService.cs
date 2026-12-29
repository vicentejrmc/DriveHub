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

        public async Task<FuncionarioRegistradoResponseDto> RegistrarAsync(RegistrarFuncionarioDto dto, Guid empresaId)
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

            return new FuncionarioRegistradoResponseDto
            {
                Nome = funcionario.Nome,
                Email = email.Endereco,
                NomeUsuario = usuario.NomeUsuario,
                SenhaTemporaria = senhaTemporaria,
                DataAdmissao = funcionario.DataAdmissao,
                Salario = funcionario.Salario
            };
        }

        public async Task<List<FuncionarioResponseDto>> ListarAsync(Guid empresaId, Guid usuarioLogadoId, PerfilUsuario perfil)
        {
            var funcionarios = await _funcionarioRepository.ObterTodosPorEmpresaAsync(empresaId);
            
            //REGRA: Funcionário só vê a si mesmo.
            if(perfil == PerfilUsuario.Funcionario)
                funcionarios = funcionarios.Where(f => f.UsuarioId == usuarioLogadoId).ToList();


            return funcionarios.Select(f => new FuncionarioResponseDto
            {
                Id = f.Id,
                Nome = f.Nome,
                Email = f.Usuario.Email.Endereco,
                DataAdmissao = f.DataAdmissao,
                Salario = f.Salario,
                Ativo = f.Ativo
            }).ToList();
        }

        public async Task<FuncionarioResponseDto> ObterPorIdAsync(Guid id, Guid empresaId, Guid usuarioLogadoId, PerfilUsuario perfil)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(id);

            if (funcionario == null || funcionario.EmpresaId != empresaId)
            {
                throw new ArgumentException("Funcionário não encontrado ou não pertence à sua empresa.");
            }

            // REGRA DE SEGURANÇA: Funcionário não pode ver dados de outro funcionário
            if (perfil == PerfilUsuario.Funcionario && funcionario.UsuarioId != usuarioLogadoId)
            {
                throw new UnauthorizedAccessException("Você não tem permissão para ver este funcionário.");
            }

            return new FuncionarioResponseDto
            {
                Id = funcionario.Id,
                Nome = funcionario.Nome,
                Email = funcionario.Usuario.Email.Endereco,
                DataAdmissao = funcionario.DataAdmissao,
                Salario = funcionario.Salario,
                Ativo = funcionario.Ativo
            };
        }

        public async Task EditarAsync(Guid id, EditarFuncionarioDto dto, Guid empresaId, Guid usuarioLogadoId, PerfilUsuario perfil)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(id);

            if (funcionario == null || funcionario.EmpresaId != empresaId)
            {
                throw new ArgumentException("Funcionário não encontrado ou não pertence à sua empresa.");
            }

            // REGRA DE SEGURANÇA: Funcionário só pode editar a si mesmo
            if (perfil == PerfilUsuario.Funcionario && funcionario.UsuarioId != usuarioLogadoId)
            {
                throw new UnauthorizedAccessException("Você não tem permissão para editar este funcionário.");
            }

            // APLICAÇÃO DA LÓGICA DE DOMÍNIO
            if (perfil == PerfilUsuario.Funcionario)
            {
                // Funcionário só pode mudar o nome
                funcionario.AtualizarNome(dto.Nome);
            }
            else
            {
                // Admin pode mudar tudo (validamos se os campos nullable foram preenchidos)
                if (!dto.Salario.HasValue)
                {
                    throw new ArgumentException("Admin deve preencher o Salário.");
                }
                funcionario.AtualizarDados(dto.Nome, dto.Salario.Value);
            }

            await _funcionarioRepository.SaveChangesAsync();
        }

        public async Task DesativarAsync(Guid id, Guid empresaId, PerfilUsuario perfil)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(id);

            if (funcionario == null || funcionario.EmpresaId != empresaId)
                throw new ArgumentException("Funcionario não encontrado ou não pertence à sua empresa.");

            if (perfil != PerfilUsuario.Administrador)
                throw new UnauthorizedAccessException("O usuario logado não possui permissão.");

            funcionario.Desativar();

            await _funcionarioRepository.SaveChangesAsync();

        }

        public async Task AtivarAsync(Guid id, Guid empresaId, PerfilUsuario perfil)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(id);

            if (funcionario == null || funcionario.EmpresaId != empresaId)
                throw new ArgumentException("Funcionario não encontrado ou não pertence à sua empresa.");

            if (perfil != PerfilUsuario.Administrador)
                throw new UnauthorizedAccessException("O usuario logado não possui permissão.");

            funcionario.Ativar();

            await _funcionarioRepository.SaveChangesAsync();
        }

        public async Task ExcluirAsync(Guid id, Guid empresaId, PerfilUsuario perfil)
        {
            var funcionario = await _funcionarioRepository.GetByIdAsync(id);

            if (funcionario == null || funcionario.EmpresaId != empresaId)
                throw new ArgumentException("Funcionario não encontrado ou não pertence à sua empresa.");

            if (perfil != PerfilUsuario.Administrador)
                throw new UnauthorizedAccessException("O usuario logado não possui permissão.");

            var temAluguel = await _funcionarioRepository.PossuiAluguelEmAberto(funcionario.Id);

            if (temAluguel)
                throw new InvalidOperationException("Funcionario possui aluguel em aberto.");

            _funcionarioRepository.Remove(funcionario);

            await _funcionarioRepository.SaveChangesAsync();
        }
    }
}