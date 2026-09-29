##### [[001 - Visão Geral | Voltar]]
--------
## Visão Geral  

O módulo de Autenticação é responsável pelo acesso dos usuários ao DriveHub.
O módulo contempla o registro da empresa, o login dos usuários e o logout dos usuários autenticados.
O sistema deverá permitir que usuários acessem a aplicação de acordo com seu perfil, sendo previstos os perfis de administrador e funcionário.

-----
## Requisitos Funcionais

## RF AUTH-01 - Registrar Empresa

- O registro da empresa deve ser composto através de um cadastro simples, via formulário composto por:

	- Usuário:  [ XXXXXX ]
	- E-mail:    [ XXXXXX ]
	- Senha:    [ XXXXXX ]


--------
## RF AUTH-02 - Fazer Login

- O login do usuário (independente de cargo) será realizado através de formulário composto por:  

	- Usuário:  [ XXXXXX ]
	- Senha:    [ XXXXXX ]
	

------------
## RF AUTH-03 Fazer Logout

- O usuário logado no sistema, poderá fazer o Logout (sair) do sistema
- Isso poderá ser realizado através de um botão conforme pratica atual do mercado.

--------
## Regras de Negócio

#### RN AUTH-01
- Para fazer o logout da aplicação, o usuário precisa estar logado no sistema
#### RN AUTH-02
- Somente o usuário administrador da empresa terá autorização de cadastrar e gerenciar seus funcionários, incluindo a ativação e desativação de contas de usuário.
----
## Pendências e Dúvidas

- PD 01 - O sistema deverá gerar autenticação para validação de dados: Usuário, E-mail e senha para evitar duplicidade?
- PD 02 - O sistema deverá usar Validação para E-mail, senha via Regex ou outro padrão usado no mercado atual?
  
- PD 03 - Como será definido o primeiro usuário da empresa?
  ###### (Resolução) O usuário criado durante o cadastro da empresa será automaticamente o administrador inicial daquela empresa.
----
## Observações Técnicas

- A autenticação da aplicação será baseada em **JWT (JSON Web Token)**.
- O usuário deverá fornecer suas credenciais para autenticação. Após a validação, a API fornecerá um token que será utilizado para autenticar as requisições posteriores.
#### Segurança de Senhas

- As senhas dos usuários **não deverão ser armazenadas em texto puro** no banco de dados.
- Deverá ser utilizado um mecanismo apropriado de hash de senha.
#### Autorização

- O sistema deverá possuir controle de acesso baseado no perfil do usuário.
Inicialmente estão previstos os perfis:

- Administrador
    
- Funcionário
    
As permissões de cada perfil serão definidas durante o planejamento dos módulos.
#### Multi-Tenancy

- O DriveHub será projetado como uma aplicação **Multi-Tenant**, permitindo que diferentes empresas utilizem o mesmo sistema de forma isolada.
- Os dados pertencentes a uma empresa não poderão ser acessados ou manipulados por usuários de outra empresa.
- A estratégia específica de isolamento dos dados será definida durante o planejamento da arquitetura e do banco de dados.
#### Validação

- As regras de validação relacionadas a usuário, e-mail, senha e demais dados serão definidas durante o detalhamento dos requisitos e da modelagem.
- Não serão definidas regras adicionais que não estejam especificadas no escopo sem antes registrá-las como decisão do projeto.