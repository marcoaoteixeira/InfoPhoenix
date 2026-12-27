# 1. Primeiros passos

[Índice](README.md) · Próximo: [Pesquisar](02-pesquisar.md)

## Instalar o InfoPhoenix

1. Abra a página de [versões](https://github.com/marcoaoteixeira/InfoPhoenix/releases/latest) e baixe o arquivo
   **`InfoPhoenix-win.msi`**.
2. Abra o arquivo e siga o instalador. Não é preciso ser administrador do computador.

O Windows pode mostrar um aviso de segurança ao abrir o arquivo, porque o instalador não tem assinatura digital. Continue só se
você o baixou da página acima.

Tudo fica na pasta `%LOCALAPPDATA%\InfoPhoenix`:

| Pasta | O que tem |
|---|---|
| `app` | O programa |
| `data` | As coleções, as cópias dos documentos, o índice da pesquisa e as configurações |
| `logs` | Os [logs](04-logs.md) |
| `backups` | Os [backups](05-backup-e-restauracao.md) |

> [!WARNING]
> **Não guarde nada na pasta `app`**: ela é apagada inteira quando o InfoPhoenix é desinstalado. As outras três continuam no
> computador, e os seus dados voltam a aparecer se você instalar de novo.

## Iniciar o InfoPhoenix

1. Abra o **InfoPhoenix** pelo menu Iniciar ou pelo atalho da área de trabalho. Nenhuma janela aparece: ele fica na área
   de notificação do Windows, perto do relógio.
2. Procure o ícone <img src="../../resources/imgs/application_64x64.png" alt="ícone do InfoPhoenix" width="20">. Se não
   estiver visível, clique na seta **^** ao lado do relógio para mostrar os ícones ocultos.
3. Clique duas vezes no ícone. Ou clique nele com o botão direito e escolha **Abrir InfoPhoenix**.

![Menu do ícone do InfoPhoenix, com "Abrir InfoPhoenix" selecionado](imagens/menu-abrir.png)

O InfoPhoenix abre no seu navegador. A primeira vez pode levar alguns segundos.

- Se aparecer **"O InfoPhoenix já está em execução"**, ele já foi iniciado: use o ícone perto do relógio.
- Não guarde o endereço da página nos favoritos. Ele muda cada vez que o InfoPhoenix é iniciado.

## Criar uma coleção de documentos

Uma coleção é uma pasta do seu computador que o InfoPhoenix lê e pesquisa.

1. No menu à esquerda, clique em **Coleções** e depois em **Nova coleção**.

   ![Página Coleções ainda vazia, com o botão "Nova coleção"](imagens/colecoes-vazia.png)

2. Digite o caminho da pasta ou clique em **Procurar…** para escolhê-la. Na lista, clique em uma pasta para entrar nela e,
   quando estiver na pasta certa, clique em **Selecionar**.

   <img src="imagens/selecionar-pasta.png" alt="Janela Selecionar pasta, com as subpastas de E:\Documentos" width="480">

3. Confira o nome. O InfoPhoenix sugere o nome da pasta, e você pode trocar.
4. Deixe marcada a opção **Indexar assim que a coleção for criada** e clique em **Criar coleção**.

   <img src="imagens/nova-colecao.png" alt="Janela Nova coleção preenchida" width="480">

O que saber sobre a pasta:

- **As subpastas não são lidas.** Crie uma coleção para cada pasta que tem documentos.
- Os tipos aceitos são `.txt`, `.pdf`, `.docx`, `.doc`, `.rtf` e `.xps`. Para ler `.doc` e `.rtf`, o Microsoft Word precisa
  estar instalado.
- PDF digitalizado (só imagem) não tem texto, e a pesquisa não encontra o que está escrito na imagem.
- Duas coleções não podem ter o mesmo nome nem a mesma pasta.

## Indexar a coleção

Indexar é ler os arquivos da pasta para que a pesquisa os encontre. **Um documento só aparece na pesquisa depois de
indexado.**

Indexe de novo sempre que arquivos da pasta forem adicionados, alterados ou excluídos, porque o InfoPhoenix não faz isso
sozinho:

- **Indexar**, na linha da coleção, indexa só aquela coleção.
- **Indexar todas**, no alto da página, indexa todas, uma de cada vez.

![Coleção "Provérbios" sendo indexada, com o progresso e o botão "Parar"](imagens/indexando.png)

Você pode usar o InfoPhoenix enquanto ele indexa. O botão **Parar** interrompe; o que já foi lido continua valendo, e
**Indexar** continua de onde parou.

No fim, um resumo aparece embaixo da coleção:

![Resumo da indexação de três coleções](imagens/indexacao-concluida.png)

| Mensagem | O que significa |
|---|---|
| arquivos indexados | Foram lidos e já podem ser encontrados. |
| arquivos sem alterações | Não mudaram desde a última vez e não foram lidos de novo. Por isso as próximas indexações são mais rápidas. |
| arquivos removidos da pesquisa | Não estão mais na pasta. |
| não pôde ser lido ou copiado | O arquivo pode estar danificado, com senha ou em uso. O nome dele está no [log do Web](04-logs.md). |
| ignorado porque este tipo ainda não é aceito | O tipo não está na lista de tipos aceitos. |

> [!IMPORTANT]
> Ao indexar, o InfoPhoenix também guarda uma cópia de cada documento no banco de dados. Quando um arquivo some da pasta e
> você indexa de novo, a cópia dele também é apagada. Se arquivos sumiram por engano, **não indexe**: use primeiro
> **Recriar documentos** ou [restaure um backup](05-backup-e-restauracao.md#restaurar-um-backup).

Os outros botões da linha são **Editar** (nome e pasta), **Recriar documentos** (troca os documentos da pasta pelas cópias
guardadas no banco de dados; leia a confirmação com atenção) e **Excluir** (tira a coleção da pesquisa; os arquivos continuam
na pasta). Para mudar a ordem das coleções, arraste a linha pelos pontinhos à esquerda do nome.

---

[Índice](README.md) · Próximo: [Pesquisar](02-pesquisar.md)
