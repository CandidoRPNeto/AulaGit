# 📋 Lista de Exercícios — Git Workshop

> **Projeto base:** `git-workshop-api` (clone via fork do repositório do professor)
> **Objetivo:** Praticar todos os comandos vistos em aula com um projeto C# real.

---

## 🧩 Nível 1 — Fundamentos (faça esses primeiro!)

### Exercício 1 — Primeiro clone e configuração
1. Faça o **fork** do repositório no GitHub
2. Clone **o seu fork** localmente
3. Configure seu nome e e-mail no Git local:
   ```bash
   git config user.name "Seu Nome"
   git config user.email "seu@email.com"
   ```
4. Verifique se a configuração foi salva:
   ```bash
   git config --list
   ```

---

### Exercício 2 — Explorando o histórico
1. Veja o histórico de commits do projeto:
   ```bash
   git log
   ```
2. Agora veja de forma resumida:
   ```bash
   git log --oneline
   ```
3. Veja o histórico como grafo visual:
   ```bash
   git log --oneline --graph --all
   ```
4. **Desafio:** Descubra quem fez o primeiro commit e qual era a mensagem.

---

### Exercício 3 — Status e diff
1. Abra o arquivo `Models/TaskItem.cs` e adicione um novo campo:
   ```csharp
   public string? AssignedTo { get; set; }
   ```
2. Verifique o status do repositório:
   ```bash
   git status
   ```
3. Veja exatamente o que mudou:
   ```bash
   git diff
   ```
4. **Não commite ainda** — apenas observe a saída do diff e entenda cada linha.

---

### Exercício 4 — Stage seletivo (o mais importante!)
1. Com a mudança do Exercício 3 ainda pendente, adicione **outra mudança** em `Services/TaskService.cs`:
   - Adicione um comentário qualquer no topo do arquivo: `// Alterado no workshop`
2. Agora você tem 2 arquivos modificados. Use o stage interativo:
   ```bash
   git add -i
   ```
3. Adicione **apenas** o `TaskItem.cs` ao stage e deixe o `TaskService.cs` fora.
4. Confira o que está no stage e o que não está:
   ```bash
   git diff          # mostra o que NÃO está no stage
   git diff --staged # mostra o que ESTÁ no stage (pronto pra commitar)
   ```

---

### Exercício 5 — Commit semântico
1. Com apenas o `TaskItem.cs` no stage (do exercício anterior), faça o commit:
   ```bash
   git commit -m "feat(task): adiciona campo AssignedTo ao modelo TaskItem"
   ```
2. Agora adicione o `TaskService.cs` e commite separadamente:
   ```bash
   git add Services/TaskService.cs
   git commit -m "chore(service): adiciona comentário de workshop no TaskService"
   ```
3. Veja os dois commits no log:
   ```bash
   git log --oneline -5
   ```

---

### Exercício 6 — Corrigindo a mensagem do último commit
1. Percebeu que a mensagem do commit anterior ficou ruim? Corrija **antes de dar push**:
   ```bash
   git commit --amend -m "chore(workshop): marca arquivo como revisado no workshop"
   ```
2. Verifique no log que a mensagem foi alterada.
3. ⚠️ **Lembre-se:** `--amend` reescreve o histórico. **Nunca use em commits já publicados!**

---

### Exercício 7 — Reset (desfazendo antes do push)
1. Crie 3 commits "ruins" de uma vez:
   ```bash
   echo "// lixo 1" >> Controllers/TasksController.cs && git add . && git commit -m "wip"
   echo "// lixo 2" >> Controllers/TasksController.cs && git add . && git commit -m "wip2"
   echo "// lixo 3" >> Controllers/TasksController.cs && git add . && git commit -m "wip3"
   ```
2. Veja os commits no log:
   ```bash
   git log --oneline -5
   ```
3. Agora elimine os 3 commits mas **mantendo as mudanças nos arquivos** (soft reset):
   ```bash
   git reset --soft HEAD~3
   ```
4. Confirme que os arquivos ainda estão modificados mas os commits sumiram:
   ```bash
   git status
   git log --oneline -5
   ```
5. Agora faça um **hard reset** pra descartar tudo de vez:
   ```bash
   git reset --hard HEAD
   ```
6. ⚠️ **Atenção:** hard reset descarta mudanças permanentemente (a menos que use o reflog!).

---

## 🌿 Nível 2 — Branches e Fluxo

### Exercício 8 — Criando sua feature branch
1. Certifique-se de estar na branch `dev`:
   ```bash
   git checkout dev
   git pull --rebase origin dev
   ```
2. Crie uma feature branch seguindo o padrão da aula:
   ```bash
   git checkout -b feature/adicionar-campo-due-date
   ```
3. Confirme que você está na branch correta:
   ```bash
   git branch
   ```

---

### Exercício 9 — Desenvolvendo na feature branch
1. Na sua feature branch, adicione o campo `DueDate` ao modelo:
   ```csharp
   // Em Models/TaskItem.cs
   public DateTime? DueDate { get; set; }
   ```
2. Faça o commit semântico:
   ```bash
   git add Models/TaskItem.cs
   git commit -m "feat(task): adiciona campo DueDate para prazo das tarefas"
   ```
3. Adicione também um método no serviço para buscar tarefas atrasadas:
   ```csharp
   // Em Services/ITaskService.cs — adicione na interface:
   IEnumerable<TaskItem> GetOverdueTasks();

   // Em Services/TaskService.cs — adicione a implementação:
   public IEnumerable<TaskItem> GetOverdueTasks() =>
       _repository.GetAll()
           .Where(t => !t.IsCompleted && t.DueDate.HasValue && t.DueDate < DateTime.UtcNow);
   ```
4. Commite essa segunda parte:
   ```bash
   git add Services/
   git commit -m "feat(service): implementa busca de tarefas com prazo vencido"
   ```
5. Veja seu histórico de feature:
   ```bash
   git log --oneline --graph
   ```

---

### Exercício 10 — Merge da feature para dev
1. Volte para a branch `dev`:
   ```bash
   git checkout dev
   ```
2. Faça o merge da sua feature:
   ```bash
   git merge feature/adicionar-campo-due-date
   ```
3. Veja como ficou o grafo:
   ```bash
   git log --oneline --graph --all
   ```
4. Delete a branch de feature (ela já cumpriu seu papel):
   ```bash
   git branch -d feature/adicionar-campo-due-date
   ```

---

### Exercício 11 — Simulando um conflito e resolvendo
> **Este exercício é feito em dupla ou o professor simula.**

1. Certifique-se de ter o remote atualizado:
   ```bash
   git fetch origin
   ```
2. Crie uma branch para simular o conflito:
   ```bash
   git checkout -b feature/conflito-teste
   ```
3. Edite a **mesma linha** do arquivo `Models/TaskItem.cs` que seu colega vai editar.
4. Commite sua versão.
5. Na `dev`, integre a mudança do colega (o professor vai explicar como simular).
6. Tente fazer o merge da sua branch:
   ```bash
   git merge feature/conflito-teste
   ```
7. O Git vai reclamar de conflito. Abra o arquivo, veja os marcadores:
   ```
   <<<<<<< HEAD
   // sua versão
   =======
   // versão do colega
   >>>>>>> feature/conflito-teste
   ```
8. Resolva o conflito manualmente (escolha uma versão ou combine as duas).
9. Finalize o merge:
   ```bash
   git add Models/TaskItem.cs
   git commit -m "fix(merge): resolve conflito no modelo TaskItem"
   ```

---

## 🔄 Nível 3 — Rebase e Histórico Limpo

### Exercício 12 — Rebase interativo
1. Crie uma nova feature branch e faça 3 commits pequenos:
   ```bash
   git checkout -b feature/rebase-pratica
   echo "// step 1" >> Utils/.gitkeep && git add . && git commit -m "wip: passo 1"
   echo "// step 2" >> Utils/.gitkeep && git add . && git commit -m "wip: passo 2"
   echo "// step 3" >> Utils/.gitkeep && git add . && git commit -m "wip: passo 3"
   ```
2. Agora use o rebase interativo para **unir os 3 em 1** (squash):
   ```bash
   git rebase -i HEAD~3
   ```
3. No editor que abrir, mude `pick` para `squash` (ou `s`) nos 2 últimos commits.
4. Salve e feche. O Git vai pedir uma nova mensagem — escreva:
   ```
   feat(utils): adiciona marcações de progresso no workshop
   ```
5. Veja o resultado:
   ```bash
   git log --oneline -5
   ```

---

### Exercício 13 — git pull --rebase
1. Simule que alguém atualizou o remote enquanto você trabalhava:
   ```bash
   git checkout dev
   git pull --rebase origin dev
   ```
2. Entenda a diferença entre `git pull` (merge) e `git pull --rebase`:
   - `git pull` → cria um commit de merge extra (histórico sujo)
   - `git pull --rebase` → reaplica seus commits no topo (histórico linear e limpo)
3. **Boas práticas:** Configure para sempre usar rebase no pull:
   ```bash
   git config --global pull.rebase true
   ```

---

### Exercício 14 — Reflog (recuperando o que parecia perdido)
1. Faça um commit com uma mudança importante:
   ```bash
   echo "// Mudança importante" >> Controllers/TasksController.cs
   git add .
   git commit -m "feat: mudança muito importante"
   ```
2. Agora "acidentalmente" faça um hard reset:
   ```bash
   git reset --hard HEAD~1
   ```
3. O commit sumiu do log! Mas não está perdido. Use o reflog:
   ```bash
   git reflog
   ```
4. Encontre o hash do commit perdido e recupere:
   ```bash
   git checkout <hash-do-commit-perdido>
   # ou para voltar permanentemente:
   git reset --hard <hash-do-commit-perdido>
   ```
5. ✅ **Lição:** O Git quase nunca apaga dados de verdade. O garbage collector só roda depois de ~90 dias.

---

## 🚀 Nível 4 — Remote e Colaboração

### Exercício 15 — Push e force push
1. Faça push da sua branch de feature para o remote:
   ```bash
   git push origin feature/minha-feature
   ```
2. Agora simule que você fez um rebase local **após** o push (histórico divergiu):
   ```bash
   git rebase -i HEAD~2  # squash alguma coisa
   git push origin feature/minha-feature  # vai falhar!
   ```
3. O Git reclamará que o remote está à frente. Use force push **com segurança**:
   ```bash
   git push --force-with-lease origin feature/minha-feature
   ```
4. ⚠️ **Nunca** use `--force` em `main` ou `dev`. Use `--force-with-lease` em branches de feature pessoal.

---

### Exercício 16 — Fetch vs Pull
1. Busque as atualizações do remote **sem integrar**:
   ```bash
   git fetch origin
   ```
2. Veja o que tem de novo no remote:
   ```bash
   git log HEAD..origin/dev --oneline
   ```
3. Agora integre conscientemente:
   ```bash
   git pull --rebase origin dev
   ```
4. **Dica:** `fetch` primeiro, olha o que vem, depois `pull`. Nunca cegamente.

---

### Exercício 17 — Abrindo um Merge Request / Pull Request
1. Faça push de uma branch com alguma mudança completa.
2. Acesse o GitHub/GitLab.
3. Abra um **Merge Request / Pull Request** com:
   - Título com emoji do Gitmoji: ex. `✨ feat(task): adiciona suporte a due dates`
   - Descrição explicando o que foi feito e **por quê**
   - Link para a issue (se houver)
4. Peça review para um colega.

---

## 🏆 Desafio Final

### Exercício 18 — Simulação de Git Flow completo
Simule um ciclo completo de desenvolvimento:

1. `main` ← tem o código de produção
2. Crie `dev` a partir de `main`
3. Crie `feature/sistema-de-tags` a partir de `dev`
4. Desenvolva: adicione um campo `Tags` ao `TaskItem` (tipo `List<string>`)
5. Commite semanticamente em 2+ commits
6. Faça merge da feature para `dev`
7. Crie `release/1.1.0` a partir de `dev`
8. Simule um bug fix direto na release (adicione um comentário de versão)
9. Faça merge da release para `main` E para `dev`
10. Crie uma tag:
    ```bash
    git tag -a v1.1.0 -m "release: versão 1.1.0 com sistema de tags"
    git push origin v1.1.0
    ```
11. Simule um hotfix:
    - Crie `hotfix/corrige-nullref` a partir de `main`
    - Faça uma correção
    - Merge para `main` E para `dev`

---

## 📌 Referências Rápidas

| Situação | Comando |
|----------|---------|
| "Quero voltar no tempo sem perder nada" | `git reset --soft HEAD~N` |
| "Quero apagar N commits e as mudanças" | `git reset --hard HEAD~N` |
| "Quero limpar commits antes do merge" | `git rebase -i HEAD~N` |
| "Perdi um commit com hard reset" | `git reflog` |
| "Preciso sincronizar sem criar merge commit" | `git pull --rebase` |
| "Preciso forçar push na minha feature branch" | `git push --force-with-lease` |
