# 4. Logs

Anterior: [Configurações](03-configuracoes.md) · [Índice](README.md) · Próximo: [Backup e restauração](05-backup-e-restauracao.md)

O log é um arquivo de texto em que o InfoPhoenix anota o que fez e o que deu errado. Você só precisa dele quando algo não
funciona ou quando uma mensagem manda consultá-lo.

## Abrir o log

Clique com o botão direito no ícone do InfoPhoenix, perto do relógio, escolha **Ver logs da aplicação** e depois:

- **Web**, para problemas nas páginas: indexação, pesquisa, leitura de documentos.
- **Tray**, para problemas nas ações do ícone: abrir, backup, restauração, atualização.

![Menu "Ver logs da aplicação" aberto, com "Web" e "Tray"](imagens/menu-logs.png)

O arquivo mais recente abre no programa que o Windows usa para arquivos `.log`, normalmente o Bloco de Notas. **O que aconteceu
por último está no fim.** Para ver outros dias, abra a pasta `%LOCALAPPDATA%\InfoPhoenix\logs` no Explorador de Arquivos: há um
arquivo por dia para cada parte, e só os 14 mais recentes de cada uma são mantidos.

## Entender o log

Cada linha começa com a data, a hora, o fuso horário e o nível entre colchetes. As mensagens são em inglês.

```text
2026-12-27 11:10:45.467 +00:00 [INF] Database backed up to C:\Users\Maria\AppData\Local\InfoPhoenix\backups\infophoenix_20261227_111045.bkp.
```

| Nível | Significado | O que fazer |
|---|---|---|
| `INF` | Informação: algo aconteceu como esperado. | Nada. |
| `WRN` | Aviso: algo não deu certo, mas o InfoPhoenix continuou. | Leia: costuma dizer qual arquivo ou pasta teve problema. |
| `ERR` | Erro: uma ação falhou. | Tente de novo. Se continuar, abra um chamado. |
| `FTL` | Erro grave: o InfoPhoenix parou. | Abra o InfoPhoenix de novo e, se repetir, abra um chamado. |

Depois de um `WRN` ou `ERR` podem vir várias linhas sem data, que começam com `at`. São detalhes para quem desenvolve; para
você, o mais útil é a linha com o nível e a seguinte.

### No log do Web

**Qual arquivo não foi lido na indexação.** Aqui, `recibo_danificado.docx` não é um documento válido:

```text
2026-12-27 11:07:37.416 +00:00 [WRN] Nameless.InfoPhoenix.Web.Indexing.IndexingService: Could not read the text of E:\Documentos\Contratos\recibo_danificado.docx.
System.IO.InvalidDataException: End of Central Directory record could not be found.
```

**O resumo de cada indexação.** `Indexed` são os arquivos lidos, `Removed` os que saíram da pasta, `Skipped` os que não mudaram,
`Failed` os que falharam e `Unsupported` os de tipo não aceito:

```text
2026-12-27 11:07:37.662 +00:00 [INF] Nameless.InfoPhoenix.Web.Indexing.IndexingService: Run ended: IndexingResult { …, Cancelled = False, …, Indexed = 2, Removed = 0, Skipped = 0, Failed = 1, Unsupported = 1 }
```

Outras mensagens comuns:

| Mensagem | Significado |
|---|---|
| `Could not store a copy of …` | O arquivo não pôde ser copiado para o banco de dados. Pode estar em uso. |
| `Could not list the folder …` | A pasta da coleção não existe, está em uma unidade desconectada ou você não tem acesso. |
| `Now listening on: http://127.0.0.1:…` | O Web iniciou. |

### No log do Tray

Uma restauração completa, do início ao fim:

```text
2026-12-27 11:10:49.937 +00:00 [INF] Restoring the database from C:\Users\Maria\AppData\Local\InfoPhoenix\backups\infophoenix_20261227_111045.bkp.
2026-12-27 11:10:50.140 +00:00 [INF] Database saved to C:\Users\Maria\AppData\Local\InfoPhoenix\backups\infophoenix_20261227_111050.bkp before the restore.
2026-12-27 11:10:51.983 +00:00 [INF] Database restored. Not recreated: []. Without a copy: [].
```

Os colchetes vazios no fim dizem que nenhuma coleção teve problema. Outras mensagens comuns:

| Mensagem | Significado |
|---|---|
| `InfoPhoenix Tray 0.2.1 started.` | O InfoPhoenix foi iniciado, com esta versão. |
| `Database backed up to …` | O backup terminou e está neste arquivo. |
| `InfoPhoenix is up to date.` | Não há versão mais nova. |
| `Could not open InfoPhoenix.` | O Web não iniciou. Veja também o log do Web. |

> [!NOTE]
> O log não guarda o que você pesquisou nem o texto dos documentos, mas tem **nomes de arquivos e pastas**. Confira antes de
> enviá-lo a alguém ou anexá-lo a um [chamado](https://github.com/marcoaoteixeira/InfoPhoenix/issues), que é público.

---

Anterior: [Configurações](03-configuracoes.md) · [Índice](README.md) · Próximo: [Backup e restauração](05-backup-e-restauracao.md)
