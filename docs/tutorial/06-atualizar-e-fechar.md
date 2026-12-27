# 6. Atualizar e fechar

Anterior: [Backup e restauração](05-backup-e-restauracao.md) · [Índice](README.md)

## Atualizar o InfoPhoenix

O InfoPhoenix não se atualiza sozinho: você decide quando. É preciso ter internet.

1. Espere terminar qualquer indexação em andamento.
2. Clique com o botão direito no ícone do InfoPhoenix e escolha **Verificar atualizações**.

   ![Menu com "Verificar atualizações" selecionado](imagens/menu-atualizar.png)

3. Se não houver versão nova, uma mensagem diz que o InfoPhoenix está atualizado. Se houver, ela mostra as duas versões.
   Clique em **OK** para atualizar ou em **Cancelar** para deixar para depois.

   ![Confirmação da atualização, com a versão instalada e a nova](imagens/atualizar-confirmar.png)

4. Espere o download. **Cancelar** desiste sem mudar nada.

   ![Janela de progresso do download](imagens/atualizar-baixando.png)

5. A notificação **Atualização do InfoPhoenix** avisa que a instalação vai começar. O InfoPhoenix fecha, instala a nova versão e
   abre de novo sozinho. O ícone some por alguns instantes; é normal.
6. Uma mensagem confirma a nova versão. Ao fechá-la, uma página nova abre.

   ![Mensagem de que o InfoPhoenix foi atualizado](imagens/atualizar-concluido.png)

Cuidados:

- **Não desligue o computador nem abra o InfoPhoenix** enquanto o ícone estiver sumido. Espere a mensagem.
- **Feche as páginas antigas** do InfoPhoenix no navegador. Elas param de funcionar.
- **Verifique se há espaço no disco.** Antes de instalar, o InfoPhoenix salva uma cópia do banco de dados na pasta `backups`. Se não
  conseguir, ele não atualiza.
- **Apague os backups antigos de vez em quando.** Cada atualização e cada restauração cria mais um, e o InfoPhoenix não apaga
  nenhum. Eles ficam em `%LOCALAPPDATA%\InfoPhoenix\backups`.
- **Atualize pelo menu**, e não instalando um `.msi` mais novo por cima.

As coleções, os documentos e as configurações continuam os mesmos. Se a instalação falhar, uma
mensagem avisa, e a versão anterior continua funcionando com os mesmos dados.

## Fechar o InfoPhoenix

**Fechar a aba do navegador não fecha o InfoPhoenix**: ele continua ativo perto do relógio, e uma indexação em andamento
continua.

Para fechar de verdade, clique com o botão direito no ícone e escolha **Fechar**.

![Menu com "Fechar" selecionado](imagens/menu-fechar.png)

- Não há confirmação. O ícone some na hora, e as páginas abertas param de funcionar.
- Uma indexação em andamento é interrompida. O que já foi lido fica salvo; na próxima vez, clique em **Indexar** para continuar.
- Os programas que você abriu com **Abrir arquivo** continuam abertos.

---

Anterior: [Backup e restauração](05-backup-e-restauracao.md) · [Índice](README.md)
