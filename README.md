# 📘 Git Workshop API — Colinha de Comandos

> Projeto didático em C# .NET 8 para aprender Git na prática.
> Esta colinha é o seu guia de referência rápida — guarde, imprima, tatue.

---

## 🧠 Conceitos Fundamentais

### Git é um banco de dados de grafos
Cada **commit** é um nó no grafo. Cada nó aponta para seu(s) pai(s).
Uma **branch** é apenas um ponteiro nomeado para um commit. O `HEAD` é onde você está agora.

```
A ← B ← C ← D  (main)
              ↑
              E ← F  (feature/nova-rota)
```

### Hunk
Um **hunk** é um trecho contíguo de mudanças dentro de um arquivo.
O Git trabalha com patches de texto — é por isso que é tão bom com código e péssimo com binários.

```diff
@@ -10,6 +10,8 @@ public class TaskItem
     public bool IsCompleted { get; set; } = false;
+    // HUNK: estas linhas foram adicionadas
+    public string? AssignedTo { get; set; }
     public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
```

### Stage (Índice)
O **stage** (também chamado de index) é uma área intermediária entre o seu working directory e o repositório.
Você escolhe **exatamente o que vai pro próximo commit** usando `git add`.

```
Working Directory  →  Stage (Index)  →  Repositório (.git)
    git add                git commit
```

### Por que diretórios vazios não vão pro Git?
O Git rastreia **arquivos**, não pastas. Se uma pasta está vazia, o Git a ignora.
**Solução:** adicione um arquivo `.gitkeep` dentro da pasta.

---

## 📟 Comandos — Do Dia a Dia

### `git status`
Mostra o estado atual do repositório: arquivos modificados, no stage ou não rastreados.
```bash
git status
# Exemplo: você editou TaskItem.cs mas ainda não deu add
```

---

### `git add .`
Adiciona **tudo** que está modificado ao stage.
```bash
git add .
# Use quando você quer commitar todas as mudanças de uma vez
```

---

### `git add <arquivo>`
Adiciona um arquivo específico ao stage.
```bash
git add Models/TaskItem.cs
git add Controllers/TasksController.cs
```

---

### `git add -i`
Modo **interativo** — você escolhe arquivo por arquivo o que entra no stage.
```bash
git add -i
# Use quando tem muitos arquivos e quer selecionar com cuidado
```

---

### `git add -p`
Adiciona **por hunk** — você revisa cada trecho de mudança e decide se vai ou não.
O mais poderoso para commits atômicos e bem organizados.
```bash
git add -p
# Para cada hunk: y = sim, n = não, s = dividir, e = editar
```

---

### `git stash`

Guarda temporariamente alterações locais não commitadas, limpando o diretório de trabalho para trocar de contexto rapidamente.

```bash
git stash
# Salva mudanças atuais (tracked) e restaura o estado limpo da branch
```

---

### `git stash pop`

Restaura as alterações salvas mais recentes e remove elas da pilha de stash, aplicando de volta no working directory.

```bash
git stash pop
# Aplica o último stash e o remove da lista
```

---

### `git diff`
Mostra o que foi **modificado mas ainda não está no stage**.
```bash
git diff
git diff Models/TaskItem.cs   # diff de um arquivo específico
```

---

### `git diff --staged`
Mostra o que está **no stage** — o que vai entrar no próximo commit.
```bash
git diff --staged
# Use antes do commit para revisar o que você vai publicar
```

---

### `git reset .`  /  `git reset --staged`
Remove arquivos do stage (não desfaz as mudanças no arquivo, só tira do stage).
```bash
git reset .                      # tira tudo do stage
git reset Models/TaskItem.cs     # tira um arquivo específico do stage
```

---

### `git commit -m "mensagem"`
Cria um commit com os arquivos que estão no stage.
```bash
git commit -m "feat(task): adiciona campo DueDate ao modelo"
```

---

### Commit Semântico (padrão da indústria)
```
<tipo>(<escopo>): <descrição curta>

Tipos comuns:
  feat     → nova funcionalidade
  fix      → correção de bug
  chore    → tarefa de manutenção (sem impacto no código de negócio)
  docs     → documentação
  refactor → refatoração sem mudar comportamento
  test     → adição/alteração de testes
  style    → formatação, espaços (sem lógica)
  perf     → melhoria de performance
  ci       → mudanças no pipeline de CI/CD
```

**Exemplos reais:**
```bash
git commit -m "feat(auth): implementa autenticação JWT"
git commit -m "fix(task): corrige NullReferenceException ao completar tarefa sem DueDate"
git commit -m "chore(deps): atualiza pacote Microsoft.AspNetCore para 8.0.3"
```

---

### `git commit --amend`
Corrige a mensagem **ou o conteúdo** do último commit (antes de publicar!).
```bash
git commit --amend -m "feat(task): adiciona campo DueDate com validação de prazo"
# ⚠️ NUNCA use em commits já publicados (pushed)!
```

---

### `git log`
Mostra o histórico de commits.
```bash
git log                          # histórico completo
git log --oneline                # uma linha por commit
git log --oneline --graph --all  # grafo visual de todas as branches
git log --oneline -10            # últimos 10 commits
git log --author="João"          # commits de um autor específico
```

---

### `git reset --soft HEAD~N`
Desfaz N commits mas **mantém as mudanças no stage**.
Use para reformular commits antes de publicar.
```bash
git reset --soft HEAD~3
# Os 3 commits sumiram, mas as mudanças ainda estão nos arquivos e no stage
```

---

### `git reset --hard HEAD~N`
Desfaz N commits e **descarta todas as mudanças**. Operação destrutiva!
```bash
git reset --hard HEAD~3
# ⚠️ As mudanças dos 3 commits foram apagadas do working directory
# 💡 Mas podem ser recuperadas com git reflog nos próximos ~90 dias
```

---

### `git rebase -i HEAD~N`
Rebase interativo — reescreve os últimos N commits. O jeito "oficial" de limpar histórico.
```bash
git rebase -i HEAD~3

# No editor, para cada commit você pode:
# pick   = mantém o commit como está
# squash = une ao commit anterior (combina)
# reword = muda apenas a mensagem
# drop   = apaga o commit
# edit   = para e permite alterar o commit
```

---

### `git branch`
Lista, cria ou deleta branches.
```bash
git branch                          # lista branches locais
git branch -a                       # lista locais e remotas
git branch -d feature/minha-feature # deleta branch já mergeada
git branch -D feature/minha-feature # força deleção (mesmo sem merge)
```

---

### `git checkout`
Navega entre branches ou restaura arquivos.
```bash
git checkout dev                    # vai para a branch dev
git checkout Models/TaskItem.cs     # descarta mudanças de um arquivo específico
```

---

### `git checkout -b`
Cria e já entra na nova branch.
```bash
git checkout -b feature/sistema-de-tags
git checkout -b hotfix/corrige-null-ref
git checkout -b release/2.0.0
```

---

### `git merge`
Integra uma branch na branch atual.
```bash
git checkout dev
git merge feature/sistema-de-tags
# Se houver conflito, resolva os marcadores e então: git add . && git commit
```

---

### `git fetch origin`
Busca as atualizações do remote **sem integrar** no seu código local.
```bash
git fetch origin
# Depois você pode comparar: git log HEAD..origin/dev --oneline
```

---

### `git pull --rebase`
Busca e integra as atualizações do remote usando rebase (histórico linear, sem merge commits).
```bash
git pull --rebase origin dev
# Melhor prática para manter o histórico limpo
```

---

### `git push`
Publica a branch local no remote.
```bash
git push origin feature/minha-feature
git push origin dev
```

---

### `git push --force-with-lease`
Force push **seguro** — só funciona se o remote não mudou desde o seu último fetch.
Use após rebase em branches de feature pessoal.
```bash
git push --force-with-lease origin feature/minha-feature
# ⚠️ NUNCA force push em main, dev, homo
```

---

### `git reflog`
Mostra o histórico de movimentos do HEAD — seu "histórico de emergência".
O Git quase nunca apaga dados; o garbage collector roda após ~90 dias.
```bash
git reflog
# Saída:
# a1b2c3d HEAD@{0}: reset: moving to HEAD~3
# e4f5g6h HEAD@{1}: commit: feat: mudança importante  ← recupere com este hash!

git reset --hard e4f5g6h  # recupera o commit "perdido"
```

---

## 🌿 Estrutura de Branches — Git Flow

```
main        ← código de PRODUÇÃO — sempre estável
  │
  └── dev   ← integração de features — "staging code"
        │
        ├── feature/nome-da-feature    ← desenvolvimento de novas funcionalidades
        ├── feature/outra-feature
        │
        └── release/x.y.z             ← preparação para produção (só bugfixes)

hotfix/nome  ← criada a partir de main, merge em main E dev
```

**Regras de ouro:**
- Nunca commite direto na `main`
- Nunca commite direto na `dev` (use merge requests)
- Feature branches partem de `dev` e voltam para `dev`
- Hotfixes partem de `main` e fazem merge em `main` E `dev`
- Release branches partem de `dev` e fazem merge em `main` E `dev`

---

## 🎯 Commits Semânticos com Gitmoji

> Site: https://gitmoji.dev/

```
✨ :sparkles:   → feat: nova funcionalidade
🐛 :bug:        → fix: correção de bug
♻️ :recycle:    → refactor: refatoração
📝 :memo:       → docs: documentação
🚀 :rocket:     → perf: melhoria de performance
✅ :white_check_mark: → test: testes
🔧 :wrench:     → chore: configuração/manutenção
🚑 :ambulance:  → fix: hotfix crítico
🔒 :lock:       → fix: segurança
💄 :lipstick:   → style: UI/estilo
🌱 :seedling:   → feat: feature inicial
🗑️ :wastebasket: → chore: remoção de código
```

**Exemplo de commit com gitmoji:**
```bash
git commit -m "✨ feat(task): adiciona sistema de tags para categorização"
git commit -m "🐛 fix(service): corrige NullRef ao buscar tarefas sem prazo"
git commit -m "🚑 hotfix(auth): corrige bypass de autenticação em /api/tasks"
```

---

## ⚠️ Large File Storage (LFS)

**Regra de ouro:** Nunca commite arquivos grandes binários no Git comum!

O Git é excelente com texto (trabalha com hunks e patches).
Binários não têm "diff" real — o Git armazena a versão inteira a cada mudança.

**Problema:** Um repositório com imagens, PDFs, executáveis fica enorme rapidinho.

**Solução — Git LFS (Large File Storage):**
```bash
git lfs install
git lfs track "*.png"
git lfs track "*.pdf"
git lfs track "*.zip"
git add .gitattributes
```

**Arquivos que NÃO devem ir pro Git sem LFS:**
- Imagens (PNG, JPG, GIF, SVG grande)
- PDFs, documentos Word
- Executáveis (.exe, .dll compilados)
- Arquivos de banco de dados (.bak, .mdf)
- Zips e tarballs
- Vídeos e áudios

---

## 🔐 Variáveis de Ambiente e Segredos

**NUNCA** suba para o Git:
- Senhas e connection strings
- API keys e tokens
- Certificados e chaves privadas
- Arquivos `.env`

```bash
# Correto: use variáveis de ambiente
# No appsettings.json coloque apenas o placeholder:
{
  "ConnectionStrings": {
    "Default": ""  # vazio no repositório!
  }
}

# Em produção, configure via:
# - GitHub Secrets (para Actions)
# - Azure Key Vault
# - AWS Secrets Manager
# - Variáveis de ambiente do servidor
```

---

## 🔄 GitHub Actions — CI/CD em Resumo

O arquivo `.github/workflows/ci-cd.yml` deste projeto define:

1. **Trigger:** em push para `main`, `dev`, `feature/**`
2. **Build & Test:** compila e roda testes automaticamente
3. **Deploy Homo:** automático quando merge em `dev`
4. **Deploy Prod:** automático quando merge em `main` (com aprovação manual)

**Por que isso importa?**
- Ninguém sobe código quebrado para produção acidentalmente
- Testes rodam automaticamente em todo PR
- Histórico de deploys registrado no GitHub

---

## 🏢 GitHub vs GitLab

| Feature | GitHub | GitLab |
|---------|--------|--------|
| CI/CD nativo | GitHub Actions | GitLab CI (mais poderoso) |
| Foco | Open source / comunidade | DevOps completo (self-hosted) |
| Empresas | Preferem para OSS | Preferem para on-premise |
| Merge Request | Pull Request | Merge Request |
| Gratuito | Repositórios públicos e privados | Self-hosted gratuito |
| Integração | Ecossistema Microsoft/Azure | Integração completa DevSecOps |

**O diferencial do MR/PR:**
Antes, revisão de código era manual e difícil de rastrear.
O Pull Request/Merge Request transformou a colaboração: diff visual, comentários inline, aprovações, CI integrado, histórico de discussões — tudo em um lugar.

---

## 💡 Dicas de Ouro

```bash
# Configure esses globalmente uma vez:
git config --global pull.rebase true           # sempre rebase no pull
git config --global push.autoSetupRemote true  # push sem precisar de -u origin
git config --global core.editor "code --wait"  # VS Code como editor padrão
git config --global init.defaultBranch main    # branch inicial como main

# Alias úteis:
git config --global alias.lg "log --oneline --graph --all"
git config --global alias.st "status -s"
git config --global alias.unstage "reset HEAD --"
```

---

*Projeto criado para o Git Workshop — Turma .NET*
*Acesse https://gitmoji.dev para referência de emojis semânticos*
