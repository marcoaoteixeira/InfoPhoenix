# 5. Backup e restauração

Anterior: [Logs](04-logs.md) · [Índice](README.md) · Próximo: [Atualizar e fechar](06-atualizar-e-fechar.md)

O banco de dados do InfoPhoenix guarda as suas coleções e uma cópia dos documentos indexados. O backup é um único arquivo
`.bkp` com tudo isso.

| Está no backup | Não está no backup |
|---|---|
| As coleções: nome, pasta e ordem | O índice da pesquisa, que é refeito ao indexar |
| Uma cópia dos documentos, como estavam na última indexação | As configurações: tema, modo, zoom e pesquisas recentes |
| | Os logs |

## Fazer backup

Antes, **indexe as coleções**. O que ainda não foi indexado não entra no backup.

1. Clique com o botão direito no ícone do InfoPhoenix e escolha **Fazer backup do banco de dados**.

   ![Menu com "Fazer backup do banco de dados" selecionado](imagens/menu-backup.png)

2. Escolha a pasta. O InfoPhoenix sugere `%LOCALAPPDATA%\InfoPhoenix\backups`.
3. Espere a mensagem que mostra onde o arquivo foi salvo. Com muitos documentos, pode demorar.

   ![Mensagem "Backup concluído", com o caminho do arquivo](imagens/backup-concluido.png)

O que saber:

- **As páginas abertas param de funcionar**, porque o Web é parado durante o backup. Ao fechar a mensagem, uma página nova abre;
  feche as antigas.
- Uma indexação em andamento é interrompida. Depois, clique em **Indexar** para continuar.
- O nome do arquivo tem a data e a hora: `infophoenix_20261227_111045.bkp` é de 27/12/2026, às 11:10:45. Um backup nunca
  substitui outro.
- O tamanho acompanha o dos seus documentos, porque eles vão junto.
- Se o backup falhar, os seus dados não mudam.

> [!WARNING]
> O arquivo `.bkp` **não tem senha**: quem tiver acesso a ele pode ler todos os seus documentos. Guarde-o em um lugar seguro.

> [!TIP]
> A pasta sugerida fica no mesmo disco dos seus dados. Para se proteger de um defeito no computador, salve o backup também em
> outro lugar, como um disco externo.

## Restaurar um backup

Restaurar **substitui** as coleções e os documentos do InfoPhoenix pelos do backup. Serve para voltar a um estado anterior ou para
levar os dados para outro computador.

1. Conecte as unidades onde ficam as pastas das coleções, como um disco externo ou de rede.
2. Clique com o botão direito no ícone do InfoPhoenix e escolha **Restaurar banco de dados**.

   ![Menu com "Restaurar banco de dados" selecionado](imagens/menu-restaurar.png)

3. Escolha o arquivo `.bkp`.
4. Leia a confirmação e clique em **OK**. **Cancelar** não muda nada.

   ![Confirmação da restauração](imagens/restaurar-confirmar.png)

5. Espere a mensagem do fim. Pode levar alguns minutos.

   ![Mensagem "Restauração concluída"](imagens/restaurar-concluido.png)

6. Se a mensagem não citar nenhuma coleção com problema, abra **Coleções** e clique em **Indexar todas**. **Até lá, a pesquisa não
   encontra os documentos.**

O que saber:

- **Os dados atuais são salvos antes**, em um novo `.bkp` na pasta `backups`. Se você se arrepender, restaure esse arquivo.
- **Os documentos que faltam nas pastas são criados** a partir do backup. Os arquivos que já existem não mudam, mesmo
  que sejam diferentes dos do backup.
- O arquivo é verificado antes. Se estiver danificado ou não for do InfoPhoenix, nada é alterado.
- Se a restauração falhar ou for interrompida, o InfoPhoenix volta ao estado de antes dela.
- Um backup de uma versão mais nova do InfoPhoenix não é aceito. [Atualize](06-atualizar-e-fechar.md) e tente de novo.
- As páginas que estavam abertas param de funcionar, como no backup.

> [!CAUTION]
> Se a mensagem disser que **não foi possível criar todos os documentos** de uma coleção, não indexe essa coleção ainda: indexar
> apagaria do banco de dados os documentos que faltam na pasta. Corrija a pasta (por exemplo, conecte a unidade) e restaure o
> mesmo backup outra vez. A própria mensagem explica o que fazer nos outros casos.

---

Anterior: [Logs](04-logs.md) · [Índice](README.md) · Próximo: [Atualizar e fechar](06-atualizar-e-fechar.md)
