// Validacao destrutiva somente de sessoes DEV criadas por este roteiro. Nao altera schema.
// O backend local deve estar configurado para localhost/erp_dev antes da execucao.

if (!process.argv.includes('--confirm-local-erp-dev')) {
  throw new Error('Confirme que a API usa localhost/erp_dev com --confirm-local-erp-dev.');
}
const base = 'http://localhost:5054';
// Credencial exclusivamente externa; nao ler segredos de fontes versionadas.
const password = process.env.ERP_DEV_TEST_PASSWORD ?? process.env.DevSeed__DemoPassword;
if (!password) throw new Error('Configure ERP_DEV_TEST_PASSWORD ou DevSeed__DemoPassword na sessao local.');
let checks = 0;
const sessions = [];
function assert(condition, label) {
  if (!condition) throw new Error('FAIL: ' + label);
  checks++;
  console.log('PASS: ' + label);
}
function claims(token) { return JSON.parse(Buffer.from(token.split('.')[1], 'base64url').toString('utf8')); }
async function request(session, path, { method = 'GET', body, bearer = session.token } = {}) {
  const response = await fetch(base + path, {
    method,
    headers: {
      Origin: 'http://localhost:5173',
      ...(body ? { 'Content-Type': 'application/json' } : {}),
      ...(bearer ? { Authorization: `Bearer ${bearer}` } : {}),
      ...(session.cookie ? { Cookie: session.cookie } : {})
    },
    ...(body ? { body: JSON.stringify(body) } : {})
  });
  const cookie = response.headers.getSetCookie().find(x => x.startsWith('erp_refresh='));
  if (cookie) session.cookie = cookie.split(';')[0];
  // Nunca imprimir o corpo de login/refresh: contem Access Token.
  const payload = await response.json().catch(() => null);
  return { status: response.status, payload };
}
async function login(label, username, multi) {
  const session = { label, cookie: null, token: null };
  sessions.push(session);
  let result = await request(session, '/api/auth/login', { method: 'POST', bearer: null, body: { usuarioOuEmail: username, senha: password } });
  assert(result.status === 200, label + ' login 200');
  assert(result.payload.requerSelecaoLoja === multi, label + ' fluxo de loja esperado');
  if (multi) {
    session.stores = result.payload.lojasDisponiveis;
    result = await request(session, '/api/auth/selecionar-loja', {
      method: 'POST', bearer: result.payload.tokenSelecaoLoja, body: { lojaId: session.stores[0].id }
    });
    assert(result.status === 200, label + ' selecao sem sid preservada');
  }
  session.token = result.payload.accessToken;
  return session;
}
async function access(session, expected, token = session.token) {
  const result = await request(session, '/api/FuncionarioLoja/minhasLojas', { bearer: token });
  assert(result.status === expected, session.label + ' request protegida HTTP ' + expected);
}
try {
  const a = await login('A', 'funcionario2', true);
  const b = await login('B', 'funcionario2', true);
  await access(a, 200); await access(b, 200);
  assert(claims(a.token).sid !== claims(b.token).sid, 'A e B possuem sessoes distintas');
  const originalB = b.token;
  const revoked = await request(b, '/api/auth/sessoes/' + claims(a.token).sid, { method: 'DELETE' });
  assert(revoked.status === 204, 'B revoga A com 204');
  await access(a, 401); await access(b, 200);
  const refreshA = await request(a, '/api/auth/refresh', { method: 'POST', bearer: null });
  assert(refreshA.status === 401 && refreshA.payload.codigo === 'SESSAO_INVALIDA', 'refresh A retorna 401 SESSAO_INVALIDA');

  const before = claims(b.token);
  const other = b.stores.find(x => String(x.id) !== String(before.lojaId));
  const switched = await request(b, '/api/auth/trocar-loja', { method: 'POST', body: { lojaId: other.id } });
  assert(switched.status === 200, 'troca de loja B retorna 200');
  b.token = switched.payload.accessToken;
  assert(b.token !== originalB && claims(b.token).sid === before.sid && String(claims(b.token).lojaId) === String(other.id), 'troca emite novo JWT com mesmo sid e loja atualizada');
  await access(b, 200);
  const refreshB = await request(b, '/api/auth/refresh', { method: 'POST', bearer: null });
  assert(refreshB.status === 200, 'refresh B ativo preservado');
  b.token = refreshB.payload.accessToken;
  assert(claims(b.token).sid === before.sid && String(claims(b.token).lojaId) === String(other.id), 'refresh preserva sessao e loja');

  // Inclui uma terceira sessao ainda ativa para provar logout-todas alem da sessao chamadora.
  const c = await login('C', 'funcionario2', true);
  await access(c, 200);
  const all = await request(b, '/api/auth/logout-todas', { method: 'POST' });
  assert(all.status === 204, 'logout-todas retorna 204');
  await access(a, 401); await access(b, 401); await access(b, 401, originalB); await access(c, 401);
  const refreshC = await request(c, '/api/auth/refresh', { method: 'POST', bearer: null });
  assert(refreshC.status === 401 && refreshC.payload.codigo === 'SESSAO_INVALIDA', 'refresh C apos logout-todas retorna 401');

  const d = await login('D', 'funcionario1', false);
  await access(d, 200);
  const out = await request(d, '/api/auth/logout', { method: 'POST', bearer: null });
  assert(out.status === 204, 'logout individual retorna 204');
  await access(d, 401);
  console.log(checks + ' verificacoes DEV passaram. Nenhum token ou segredo impresso.');
} finally {
  // Encerra apenas sessoes criadas neste roteiro, inclusive em caso de falha intermediaria.
  for (const session of sessions) {
    await request(session, '/api/auth/logout', { method: 'POST', bearer: null }).catch(() => {});
  }
}
