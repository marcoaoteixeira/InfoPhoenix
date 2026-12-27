# 2. Pesquisar

Anterior: [Primeiros passos](01-primeiros-passos.md) · [Índice](README.md) · Próximo: [Configurações](03-configuracoes.md)

## Fazer uma pesquisa

Clique em **Pesquisa** no menu à esquerda, digite as palavras e clique em **Pesquisar** (ou tecle Enter).

<img src="imagens/pesquisa.png" alt="Página Pesquisa, com as pesquisas recentes" width="600">

- A pesquisa encontra os documentos que têm **qualquer uma** das palavras, no texto ou no nome do arquivo. Os que têm mais
  palavras vêm primeiro.
- Maiúsculas e acentos não fazem diferença: `inflacao` encontra "Inflação".
- Palavras muito comuns, como "de" e "com", não contam.
- Embaixo da caixa, uma frase explica o que será pesquisado, por exemplo: *Documentos com "contrato" ou "aluguel".*
- Em **Pesquisas recentes**, clique em uma pesquisa para repeti-la.

## Pesquisa avançada

Clique em **Pesquisa avançada** para abrir três campos. Você também pode digitar os símbolos direto na caixa de pesquisa, e o
resultado é o mesmo.

| Quero | Campo | Na caixa de pesquisa |
|---|---|---|
| As palavras juntas e nesta ordem | Expressão exata | `"guerra fria"` |
| Palavras que contêm um trecho | Contém parte da palavra | `%contrat%` |
| Palavras que começam com um trecho | – | `contrat%` |
| Palavras que terminam com um trecho | – | `%trato` |
| Deixar documentos de fora | Deixar de fora | `-solar` ou `-"guerra fria"` |

### Expressão exata

Sem aspas, `guerra fria` encontra documentos com "guerra" **ou** "fria": 10 nos documentos deste exemplo. Com a
expressão exata, só 1.

<img src="imagens/pesquisa-expressao.png" alt="Campo Expressão exata com guerra fria; a caixa mostra o texto entre aspas" width="560">

![Resultado da expressão exata: 1 documento](imagens/resultado-expressao.png)

### Parte da palavra

O sinal `%` fica no lugar de qualquer parte da palavra. `contrat%` encontra "contrato", "contratos" e "contratado".

<img src="imagens/pesquisa-parte.png" alt="Campo Contém parte da palavra com contrat" width="560">

### Exclusão de um termo

Os documentos que têm um termo excluído não aparecem, mesmo que tenham os outros. No exemplo, os documentos com "guerra", menos
os que falam da "guerra fria":

<img src="imagens/pesquisa-excluir.png" alt="Campo Deixar de fora com guerra fria entre aspas" width="560">

![Resultado da pesquisa com exclusão: 9 documentos](imagens/resultado-excluir.png)

O sinal `-` fica colado no termo e tem um espaço antes: `energia -solar`. Neste campo, use aspas para excluir uma expressão;
sem elas, cada palavra é excluída separadamente.

## Destaque dos termos encontrados

Os termos pesquisados aparecem com fundo colorido no trecho de cada resultado e no texto do documento. O contorno marca a
ocorrência em que você está.

![Resultado da pesquisa: lista à esquerda e documento à direita, com os termos destacados](imagens/resultado.png)

## Navegar no resultado

**A lista**, à esquerda, mostra o nome do arquivo, a coleção, um trecho do texto e a relevância em relação ao primeiro
resultado. Clique em um documento para ler o texto ao lado. Depois do clique, as setas ↑ e ↓ do teclado passam para o documento
anterior e o próximo.

**O filtro**, acima da lista, escolhe de quais coleções mostrar resultados. Ele também tem a opção **Agrupar por coleção**:

<img src="imagens/resultado-filtro.png" alt="Filtro de coleções aberto" width="330"> <img src="imagens/resultado-agrupado.png" alt="Resultados agrupados por coleção" width="330">

**A barra**, embaixo do texto, vai de uma ocorrência a outra e muda o zoom (de 50% a 150%). Clique na porcentagem para
voltar a 100%.

<img src="imagens/ocorrencias.png" alt="Barra com Ocorrência 1 de 9, setas e zoom" width="600">

- São mostrados no máximo 200 documentos. Se houver mais, um aviso aparece: use mais termos ou uma expressão exata.
- Em uma janela estreita, o texto não aparece ao lado: o documento abre em uma nova aba.

## Expandir a visualização do documento

Acima do texto ficam os botões **Abrir arquivo** e **Expandir**.

<img src="imagens/botoes-documento.png" alt="Botões Abrir arquivo e Expandir" width="600">

**Expandir** abre o texto em uma nova aba, com mais espaço para ler. Ela mantém os destaques, as setas e o zoom, e mostra o
caminho do arquivo, com um botão para copiá-lo.

![Documento expandido em uma nova aba](imagens/documento-expandido.png)

O InfoPhoenix mostra só o **texto** do documento. Para ver imagens, tabelas e formatação, abra o arquivo original.

## Abrir o documento no aplicativo padrão

Clique em **Abrir arquivo**, no painel de leitura ou na página expandida. O arquivo original abre no programa que o Windows
usa para aquele tipo: um `.docx` no Word, por exemplo.

Um aviso aparece acima do texto quando o arquivo não é mais o mesmo:

- **O arquivo foi alterado depois da indexação**: o texto mostrado pode estar desatualizado. Indexe a coleção de novo.
- **Arquivo não encontrado**: ele foi movido ou excluído, e o botão fica desativado. O texto mostrado é o que foi indexado.

---

Anterior: [Primeiros passos](01-primeiros-passos.md) · [Índice](README.md) · Próximo: [Configurações](03-configuracoes.md)
