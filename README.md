# Nocturne Dock 1.0.0

Português (Brasil) · [English](README.en.md) · [Histórico em 12 idiomas](Changelog.html)

Dock portátil para Windows, em tema escuro, com atalhos fixados e múltiplos docks independentes.

<p align="center">
  <img src="assets/screenshots/settings-general.png" alt="Configurações do Nocturne Dock" width="32%" />
  <img src="assets/screenshots/settings-about.png" alt="Sobre o Nocturne Dock" width="32%" />
  <img src="assets/screenshots/dock-context-menu.png" alt="Menu do Dock" width="32%" />
</p>

**Versão 1.0.0 · Windows 10/11 · x64** · [Baixar para Windows](https://github.com/Emertels/NocturneDock/releases/download/v1.0.0/NocturneDock-1.0.0-win-x64.zip) · [Código-fonte](https://github.com/Emertels/NocturneDock)

## Executável portátil

Baixe o pacote portátil na página da [versão 1.0.0](https://github.com/Emertels/NocturneDock/releases/tag/v1.0.0), extraia o ZIP e abra `NocturneDock.exe`. O programa é autocontido para Windows x64 e não exige instalação do .NET. Mantenha juntos o executável e os arquivos distribuídos ao lado dele. As configurações ficam na pasta do aplicativo; os backups automáticos são gravados em `Backups/`.

## Uso

As janelas próprias do Dock usam cabeçalhos sem faixa cinza: título e controles ficam sobre o fundo da janela, mantendo a área de arraste.

O controle **Opacidade das legendas** aparece primeiro e afeta a legenda completa. Depois vêm os controles independentes de sombra, sublinhado, fundo e contorno do fundo. O último chama-se **Opacidade do contorno do fundo das legendas**.

Os nomes dos docks acompanham a posição automaticamente. O principal aparece como **Dock principal · Superior/Inferior/Esquerda/Direita**; os demais usam o nome da borda. Ao remover ou encerrar o principal enquanto outros docks continuam abertos, outro assume o papel; uma única cópia restante se torna principal. A promoção preserva itens, preferências e o arquivo do perfil, atualiza as configurações abertas e é mantida após reiniciar e restaurar um backup. Duplicar copia a aparência e os itens, mas mantém apenas um principal.

- Use **+** ou o menu do botão direito para selecionar vários arquivos ou aplicativos de uma vez, além de adicionar pastas, ícones em branco e separadores. Os itens escolhidos pelo **+** são inseridos na ordem da seleção. Arquivos e pastas da área de trabalho também podem ser selecionados pelo seletor ou arrastados diretamente para o Dock. O relógio e a lixeira são itens únicos, controlados em **Geral → Dock e atalhos**.
- Arraste arquivos e pastas da área de trabalho ou do Explorador diretamente para o ponto desejado no dock. Um marcador mostra onde o atalho será inserido; o mesmo arquivo pode ser fixado mais de uma vez.
- Arraste ícones e separadores para reorganizá-los. Durante o arraste, a prévia mantém o tamanho do ícone ou o desenho completo do separador; os vizinhos deslizam para abrir espaço e os efeitos de passar o mouse ficam pausados. Separadores podem ser inseridos entre dois ícones em docks horizontais e verticais. Solte um item fora da superfície visível do Dock para removê-lo; a detecção acompanha o tamanho e a orientação da barra. Para mover a barra inteira, mantenha **Ctrl + Shift** pressionado antes de clicar e arrastar.
- Clique com o botão direito em um ícone para alterar o destino, trocar a imagem ou removê-lo. Nos separadores, escolha entre dez estilos.
- Com **Desativar animações do dock** marcado, os separadores também permanecem parados ao passar o mouse, inclusive quando o efeito selecionado é ampliação bolha.
- Em **Estilo → Legendas**, o contorno do fundo pode ser ligado ou desligado independentemente do preenchimento. Com **Fundo nas legendas** desligado, é possível mostrar apenas o contorno. Essas opções atualizam a prévia e as legendas existentes imediatamente.
- Se a janela de configurações estiver minimizada, escolha **Configurações do Dock…** no menu do botão direito para restaurá-la e trazê-la para frente.
- **Indicadores de aplicativos em execução** mostram um marcador centralizado acima do ícone: quadrado arredondado verde para janela aberta, traço amarelo para janela minimizada e ponto azul para processo em segundo plano sem janela visível.
- **Mostrar relógio no Dock** exibe um único relógio digital; **Mostrar lixeira no Dock** exibe uma única lixeira. Ative ou desative cada item em **Geral → Dock e atalhos**. O relógio com segundos vem ligado por padrão; a lixeira vem desligada.
- **Criar outro dock** começa com as configurações padrão e sem itens pessoais. **Duplicar dock** copia as configurações e os itens do dock de origem; o novo dock fica em um perfil separado e pode ser ajustado independentemente.
- Mostrar ou ocultar o relógio ou a lixeira recalcula o tamanho do dock sem alterar sua borda, monitor, deslocamento ou distância da tela. Relógio e lixeira são controlados somente em **Geral → Dock e atalhos**; também podem ser removidos arrastando-os para fora do dock, e a opção correspondente nas configurações acompanha a remoção. Os botões de configurações e **+** podem ser removidos da mesma forma.
- As configurações aplicam as mudanças na hora. Incluem formato de pílula, retângulo suave ou retângulo compacto com cantos discretamente arredondados, sete temas (Safira, Floresta, Ametista, Âmbar, Rubi, Quartzo Rosa e Citrino), transparência independente para dock e ícones, tamanho e ampliação dos ícones, espessura da barra numa escala de 0,0 a 10,0 em passos de 0,1, mapeada proporcionalmente para 0 a 5 px, espaçamento e visibilidade da borda de 1 a 100%, monitor, posição, camada, ocultação automática e seus tempos. Perfis antigos com o tema Meia-Noite passam a usar Safira, preservando a cor azul.
- Na aba **Estilo**, personalize as legendas com família, estilo e tamanho da fonte, cor do texto, cor e opacidade do contorno do fundo, do sublinhado e da sombra. A escala de fonte vai de 1 a 10 e corresponde a 8–12 pt. As quatro opacidades controlam efeitos separados: preenchimento do fundo, contorno, sublinhado e sombra. Ao trocar o tema, texto, contorno e sombra recebem a nova cor de destaque; uma alteração manual vale até a próxima troca de tema. Perfis antigos preservam as cores manuais e a intensidade anterior do sublinhado ao migrar para os novos controles. Família, estilo, tamanho, cor e opacidades atualizam as legendas existentes sem reconstruir o Dock. As cores acompanham as alterações em tempo real; o X fecha a janela de cor; não há botão de confirmação. Os seletores ficam abertos ao lado das configurações sem bloquear seu uso, seguem o tema atual, usam janelas escuras e arredondadas e barras de rolagem temáticas. A prévia acompanha os ajustes. As legendas fixas ficam fora da superfície do Dock, não aumentam a barra, mantêm cada palavra inteira sem truncar nomes e acompanham a ocultação automática e o arraste dos ícones, inclusive quando o Dock é movido com Ctrl + Shift. Nas laterais, configurações ficam no início e **+** no fim da lista de itens, sem grandes espaços vazios; as legendas permanecem fora da superfície e acompanham o alinhamento do ícone ampliado. A legenda ao passar o mouse aparece imediatamente. Legendas fixas e legenda de hover são modos alternativos: ativar uma desativa a outra.
- Em **Geral**, escolha entre doze idiomas: português do Brasil, português de Portugal, inglês, espanhol, francês, alemão, italiano, japonês, chinês simplificado, russo, coreano e hindi. Na primeira execução, o Nocturne Dock seleciona o idioma compatível com o idioma do Windows; uma escolha salva é mantida. Os textos das configurações são atualizados ao escolher o idioma.
- No final das dicas em **Sobre**, os botões **GitHub**, **YouTube**, **Discord** e **Ko-fi**, nessa ordem, abrem os links do autor no navegador padrão. Cada botão tem um ícone e uma dica curta traduzida.
- Ao criar um atalho na área de trabalho com **Ctrl + arraste**, pequenos quadrados na cor do tema se espalham e desaparecem no ponto de soltura. O efeito só aparece após a criação bem-sucedida; remover um item mantém a fumacinha. A opção de desativar animações também desativa esses efeitos.
- O menu da área de notificação permite mostrar ou ocultar o dock. Em **Geral**, escolha se o ícone da área de notificação fica visível, além de configurar a inicialização com o Windows e a inicialização oculta.
- Na aba **Backups**, escolha também se o perfil é salvo junto ao executável para uso portátil. Configure cópias automáticas diárias ou mensais, horário, quantidade a manter e se o backup inclui o dock atual ou todos os docks. O arquivo inclui todas as opções salvas, todos os campos de cada item, atalhos em cache e imagens PNG dos ícones personalizados. Os ZIPs novos usam um manifesto com hashes; a restauração valida o conteúdo antes de aplicá-lo e repõe os arquivos anteriores se algo falhar. Backups antigos continuam aceitos. Restaurar um Dock secundário registra o perfil sem substituir os outros Docks. O executável do Nocturne Dock não faz parte do backup. Também é possível criar um backup manual do dock atual ou de todos e restaurar as configurações padrão. Por padrão, os backups automáticos são diários às 12:00, incluem todos os docks e mantêm os 10 mais recentes; ao atingir o limite, o mais antigo é removido quando um novo é criado.
- Em **Comportamento ao fechar**, escolha **Sair do Nocturne Dock** ou **Fechar somente as configurações (manter o Dock aberto)**. A segunda opção fecha apenas a janela de configurações e mantém os docks abertos. O ícone da bandeja pode ser mostrado ou ocultado pela opção em **Geral**. Iniciar novamente pelo atalho da área de trabalho restaura docks ocultos sem depender do ícone da bandeja. Com **Ocultar automaticamente** ativo, o Dock fica totalmente fora da área de trabalho útil sem cobrir a barra de tarefas. O X da barra de título segue a opção escolhida.
- Segure **Ctrl + Shift** antes de clicar e arraste qualquer parte de um dock para movê-lo, inclusive os docks secundários. A prévia translúcida aparece quando a borda real da superfície do Dock chega a até 14 pixels da área de trabalho útil; depois de aparecer, mantém-se estável até 24 pixels. A posição do cursor sozinha não ativa o encaixe. A prévia tem borda suave na cor de destaque e o tamanho exato da superfície atual do dock: horizontal em cima/embaixo e vertical nas laterais. Com as configurações abertas, monitor, borda, deslocamento e compensação vertical (distância até a borda) são atualizados em tempo real na aba **Posição**. As legendas abertas acompanham o Dock durante todo o arraste. Ao soltar, os valores são aplicados. Se o arraste for cancelado ou perder a captura do mouse, a prévia fecha e o dock volta à posição inicial. Se soltar longe das bordas, permanece no ponto escolhido. O arraste comum dos ícones continua reordenando os atalhos.
- Com o cursor sobre o Dock, segure **Ctrl** e role para cima ou para baixo para aumentar ou diminuir os ícones e o tamanho modular da barra com uma transição curta e suave. Se as configurações estiverem abertas, o controle **Tamanho dos ícones** acompanha o novo valor em tempo real; durante um arraste Ctrl + Shift, a prévia também se atualiza ao mudar o tamanho. O pop-up da legenda acompanha a ampliação e permanece do lado de fora do ícone, conforme a borda do Dock.
- Ao abrir um menu com o botão direito, a ampliação fica pausada para manter os ícones estáveis enquanto o menu está aberto.
- Os separadores reservam espaço para a animação ao passar o cursor, mantendo distância dos ícones, relógio, configurações e botão **+**.
- A legenda temporária ao passar o mouse quebra linha após cada palavra e aparece centralizada em relação ao ícone: abaixo no topo, acima na base, à direita na lateral esquerda e à esquerda na lateral direita. Nas laterais, cada item usa sua própria altura e a largura do dock acompanha os ícones e controles, sem incluir as legendas; os itens não são escondidos nem rolados com o scroll do mouse.

## Propriedades e execução dos atalhos

No menu de um ícone, abra **Propriedades do ícone** para editar nome, destino, pasta **Iniciar em** e **Executar**. Atalhos de programas mostram o destino resolvido do programa, preservando o atalho original quando o destino não é alterado. Escolha **Normal**, **Minimizado** ou **Maximizado**. O Windows aplica o estado de abertura e o Dock acompanha a janela quando necessário; alguns aplicativos podem aparecer brevemente antes de minimizar ou controlar a própria janela.

Clique uma vez na prévia para abrir o seletor escuro de ícones do Windows, ou use **Procurar neste computador…** para escolher um arquivo. Também é possível arrastar um arquivo de ícone ou imagem para a prévia. A seta volta às propriedades dentro da mesma janela. A dica da prévia usa duas linhas e acompanha a largura do idioma. As janelas abrem centralizadas e podem ser movidas pelo cabeçalho.

Com vários Docks abertos, **Sair deste Dock** fecha somente o escolhido; **Sair de todos os Docks** encerra o aplicativo. A opção de sair de todos aparece tanto no menu da barra quanto no menu dos ícones, inclusive em Docks duplicados. Fechar um Dock secundário preserva seu perfil; **Cancelar este Dock** remove seu registro após confirmação.

## Efeitos ao passar o mouse

As seis opções aparecem nesta ordem:

- **Nenhum:** mantém a aparência normal, sem ampliação nem brilho.
- **Ampliação plana:** amplia o ícone sob o cursor, sem halo de brilho.
- **Ampliação bolha:** amplia gradualmente conforme a distância do ponteiro e movimenta os separadores próximos.
- **Brilho:** aplica um halo suave somente ao ícone sob o cursor, sem ampliação.
- **Brilho + ampliação plana:** combina o halo localizado com a ampliação do ícone em foco.
- **Brilho + ampliação bolha:** combina o halo localizado com a ampliação gradual.

**Destacar ícone sob o cursor** mantém os demais ícones levemente opacos nos modos ativos e realça o ícone em foco. A opacidade de repouso permanece estável ao cruzar espaços entre itens. **Aura translúcida ao passar o mouse** é uma opção independente, com uma superfície na cor do tema, e também funciona no modo Nenhum. Intensidade, escala, suavidade e velocidade controlam a ampliação e sua transição.

## Backup e restauração

Na aba Backups, o campo de horário tem largura compacta de 60 px, cantos arredondados e seleção/foco na cor do tema. Os quatro botões de backup e restauração usam realce translúcido na cor do tema ao passar o mouse, inclusive depois de trocar o tema com a janela aberta.

O backup completo inclui todos os perfis salvos e os docks abertos, com todas as preferências, itens, modos de execução, nomes, posições, monitor, relógio, lixeira, estilos, fontes, cores, opacidades, animações e agendamento. Atalhos em cache e ícones personalizados são incorporados ao ZIP com referências portáteis. Os ZIPs versão 3 também guardam `DefaultDockSettings.json`, usado por **Restaurar configurações originais** e por Docks novos. O manifesto registra o principal, os perfis, o arquivo padrão e os hashes de todos os dados; a restauração valida as referências antes de gravar, adapta os caminhos à pasta atual e reverte as alterações se uma gravação falhar. Backups das versões 1 e 2 e ZIPs antigos sem manifesto continuam aceitos. O escopo **Dock atual** inclui o perfil escolhido, suas dependências e o padrão global do aplicativo; **Todos os Docks** inclui ainda os demais perfis registrados e o manifesto de Docks.

Escolha o Dock atual ou todos os Docks para exportar um ZIP. A janela de salvamento começa na pasta `Backups` ao lado do aplicativo. O backup usa as configurações atuais dos Docks abertos e os perfis salvos dos demais, incluindo preferências das abas, ordenação, separadores, relógio, modo de execução e pasta de trabalho. Cópias dos atalhos ficam em `Shortcuts/`; ícones personalizados disponíveis são incorporados como PNG em `IconAssets/`, inclusive quando extraídos de bibliotecas do Windows. Programas e documentos apontados pelos atalhos precisam continuar disponíveis no computador.

Para restaurar, selecione o ZIP na aba **Backups**. Os ZIPs novos incluem um manifesto versionado com hashes para confirmar que os perfis, atalhos em cache e ícones personalizados estão íntegros. O aplicativo valida e prepara todos os arquivos antes de aplicá-los; se uma gravação falhar, restaura os arquivos anteriores. Os ícones são instalados antes dos perfis, e os caminhos internos são convertidos para a pasta local do aplicativo. Ao restaurar um backup de um Dock secundário, o perfil é adicionado ao registro sem substituir os outros Docks. Backups antigos sem manifesto continuam aceitos e recuperam somente os campos e arquivos que já continham. As configurações em memória não sobrescrevem os arquivos restaurados durante o fechamento. **Restaurar configurações originais** usa o padrão abaixo e remove os atalhos e separadores do Dock escolhido, mediante confirmação.

## Configurações padrão

O padrão atual foi capturado do perfil principal salvo em **27/10/2026** e está em `DefaultDockSettings.json`. Um Dock novo e **Restaurar configurações originais** usam esse mesmo conjunto completo de preferências, sem copiar atalhos pessoais, separadores, identificadores de monitor ou coordenadas pessoais. Perfis já existentes permanecem intactos; Duplicar Dock continua copiando o perfil de origem.

- **Geral:** iniciar com o Windows, indicadores de execução, configurações, **+**, relógio com segundos e dicas ativados; bandeja, inicialização oculta e lixeira desativadas. O idioma é detectado pelo Windows. Não há atalhos pessoais nem separadores no perfil padrão.
- **Ícones:** 34 px, opacidade 100%, espaçamento 0 px, qualidade **Alta (lento)**, destaque sob o cursor ativado e aura desligada. Efeito **Brilho + ampliação bolha**, intensidade conforme o perfil salvo, escala 2×, transição 500 ms e velocidade 100%.
- **Posição:** borda superior, deslocamento 0%, compensação salva de -5 px. Cada novo Dock usa a borda solicitada e não reutiliza monitor nem coordenadas do Dock de origem.
- **Estilo:** Safira, retângulo compacto, opacidade do Dock 20%, borda suave com visibilidade 1% e espessura 0,0. Legendas temporárias ativadas e fixas desativadas; Arial Negrito, aproximadamente 10,02 pt. Fundo, sombra e sublinhado começam desligados; contorno do fundo ligado. As quatro opacidades começam em 20%. As cores seguem o tema até serem alteradas manualmente.
- **Comportamento:** ocultação automática desativada; transições de 700 ms ao ocultar e 150 ms ao mostrar. Camada **Sempre abaixo**; os demais efeitos usam os valores completos guardados no arquivo padrão.
- **Backups:** automáticos, diariamente às 12:00, para todos os Docks, com retenção de 10 cópias.

**Opacidade das legendas** varia de 0% a 100% e controla o conjunto completo (texto, fundo, contorno, sublinhado e sombra), inclusive quando a cor ou a fonte é personalizada. Ela aparece primeiro na sequência de opacidades e começa em 100%. Os quatro controles seguintes ajustam cada efeito separadamente. Backups v3 salvam essa preferência junto com o perfil completo e o padrão global; backups anteriores que não têm o campo usam 100% ao restaurar. Alterar a opacidade é aplicado diretamente nas legendas já abertas, sem reconstruí-las.

A aba **Estilo** aparece logo depois de **Geral**. Os seletores de cor identificam separadamente sombra e contorno; a opção de interface usa o nome **Cor do contorno** e cada seletor exibe seu próprio título traduzido.

## Projeto

Aplicativo WPF em C#/.NET 9, versão 1.0.0, compilado como executável autocontido de arquivo único para Windows x64. O ícone `NocturneDock.ico` também é incorporado ao executável e acompanha a distribuição para a área de notificação.

Para compilar, execute `dotnet build NocturneDock.csproj -c Release`. Para gerar a versão portátil x64, execute `dotnet publish NocturneDock.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o portable`.

Instruções de desenvolvimento: [Português (Brasil)](AGENTS.md) · [English](AGENTS.en.md).

## Autor e comunidade

[GitHub](https://github.com/Emertels?tab=repositories) · [YouTube](https://www.youtube.com/@emersonteles2379) · [Discord](https://emertels.github.io/discord) · [Ko-fi](https://ko-fi.com/emertels)
