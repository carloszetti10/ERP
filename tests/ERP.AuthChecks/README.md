# Verificações de revogação por sessão

Execute a partir do backend novo: `C:\Users\RENSOFTWARE\Documents\Projeto ERP\backend\ERP`.

## Verificações HTTP isoladas

```powershell
dotnet run --project tests/ERP.AuthChecks
```

O executável usa somente dependências já existentes na API, sobe Kestrel em uma porta loopback temporária e executa 17 verificações HTTP com o middleware JwtBearer e o evento SessionTokenValidation reais. Usa uma chave aleatória efêmera e um repositório controlado por cenário; não inicia a API principal, migrations ou seeds e não acessa banco. Não é substituto para o roteiro PostgreSQL abaixo.

Casos: sessão ativa; sub ausente/branco; sid ausente/inválido/inexistente/Guid vazio; sessão de outro usuário; sessão revogada; expiração absoluta; JWT expirado ou com assinatura inválida; reutilização do mesmo JWT após revogação; outra sessão ainda ativa; sessão removida; token de seleção rejeitado como Access Token e aceito no fluxo de seleção sem sid.

Além do status HTTP, confere que claims malformadas e tokens rejeitados criptograficamente não consultam o repositório, e que autenticações com sid válido fazem uma única consulta. O double lança erro se o caminho pesado BuscarPorId for utilizado.

Para compilar sem interferir nos binários de uma API já em execução, pode-se fornecer `--artifacts-path` apontando para uma pasta temporária local ao comando acima.

## Roteiro real PostgreSQL DEV

Pré-condição: a API recompilada deve estar em `http://localhost:5054`, em Development, conectada exclusivamente a PostgreSQL local, banco `erp_dev`, com as fixtures existentes de EmpresaLojaSeed. Não executar se a API estiver configurada para banco remoto ou produção.

```powershell
node scripts/validate-session-revocation.mjs --confirm-local-erp-dev
```

Requer Node.js 22 ou superior. O script exige a senha atual das fixtures pela variavel de ambiente `ERP_DEV_TEST_PASSWORD` ou `DevSeed__DemoPassword`, somente na sessao local. Nao le credenciais do codigo. Nunca imprime corpo de login/refresh, JWT ou Authorization. Não copie senhas para o script nem para arquivos versionados.

O roteiro cria sessões de funcionario2 (multiloja), verifica acesso 200 de A e B, revoga A com B, exige 401 imediato de A e 200 de B, verifica refresh inválido de A, troca de loja e refresh de B mantendo sid, cria C e exige que logout-todas invalide os tokens de todas as sessões, inclusive o token anterior à troca de loja. Também valida login de funcionario1 (uma loja) e invalidação imediata após logout individual.

O logout-todas afeta todas as sessões da conta de fixture funcionario2, inclusive sessões abertas manualmente para essa conta. Use apenas fixtures DEV. O finally tenta encerrar as sessões criadas pelo roteiro mesmo em caso de falha intermediária.

O roteiro não altera schema nem migrations. Casos de sid inexistente, sessão absolutamente expirada e proprietário diferente são cobertos pelo executável isolado, sem modificar registros DEV arbitrários.

## Seeds DEV

O hardening dos seeds removeu o reset automatico e a senha demonstrativa do codigo. Consulte `tests/ERP.SeedChecks/README.md`. Configurar outra senha de seed nao altera contas existentes; para este roteiro informe a senha atual das fixtures.
