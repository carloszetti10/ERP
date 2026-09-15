# Seeds: desenvolvimento e producao

Execute os comandos a partir do backend novo, na pasta backend/ERP.

## Configuracao

Credenciais sao obtidas pelo IConfiguration, sem valores padrao. Use variaveis de ambiente locais ou um provedor seguro; nunca arquivos versionados:

- DevSeed__AdminUser, DevSeed__AdminEmail e DevSeed__AdminPassword: criacao inicial do usuario administrador DEV.
- DevSeed__DemoPassword: criacao dos usuarios demonstrativos funcionario1 e funcionario2.

As senhas passam pelo CreateAsync do Identity, sem alterar sua politica. Usuario existente conserva senha, hash e SecurityStamp mesmo quando a configuracao muda. Credencial ausente ignora a criacao com log seguro. Email tambem e exigido para criar o administrador. Sem DemoPassword, todo o seed demonstrativo e ignorado.

## Ambientes

Development verifica migrations existentes, inicializa RoleSeed e PermissaoSeed (estruturais) e depois tenta AdminUserSeed e EmpresaLojaSeed (DEV). Configure a conexao exclusivamente para PostgreSQL local, erp_dev, ao validar.

Production e outros ambientes nao executam migrations nem seeds automaticamente por padrao. Migrations precisam ser aplicadas explicitamente pelo processo de deploy. Depois disso, DatabaseInitialization__StructuralSeedsEnabled=true permite somente roles e permissoes. Essa opcao nunca habilita contas, empresas ou lojas DEV.

Nao existe bootstrap automatico de administrador de producao. O provisionamento inicial deve ser um procedimento separado, explicito e seguro. A mudanca nao remove registros existentes nem rotaciona suas credenciais, e nao reescreve o historico Git.

## Verificacoes

Modo isolado, com Identity real e stores controlados:

    dotnet run --project tests/ERP.SeedChecks

Modo PostgreSQL, no PowerShell que ja possui ConnectionStrings__DefaultConnection:

    dotnet run --project tests/ERP.SeedChecks -- --postgres-dev

O modo PostgreSQL recusa host diferente de localhost/127.0.0.1/::1 ou banco diferente de erp_dev antes de conectar. Exige schema ja existente, nao executa migrations e reverte a transacao ao final. As senhas de teste sao aleatorias e ficam somente em memoria.

Verifica criacao, repeticao sem duplicatas, preservacao de hash e SecurityStamp, ausencia de senha, politica real do Identity, bloqueio DEV em Production, roles/permissoes e logs sem credenciais. Os testes chamam os seeds diretamente; nao iniciam duas instancias da API nem validam migrations de startup.

Regressao HTTP isolada:

    dotnet run --project tests/ERP.AuthChecks

Regressao real de login, multiloja, refresh e revogacao, com API DEV recompilada em localhost:5054 e senha atual das fixtures em ERP_DEV_TEST_PASSWORD ou DevSeed__DemoPassword:

    node scripts/validate-session-revocation.mjs --confirm-local-erp-dev

Esse roteiro encerra sessoes das fixtures, inclusive pelo logout-todas. Consulte tests/ERP.AuthChecks/README.md.
