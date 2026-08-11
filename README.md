# HideBetaRework — porte para SPT 4.1.2

Este projeto é baseado no mod [SPT-HideBetaRework](https://github.com/redlaser42/SPT-HideBetaRework),
que esconde o aviso de "alpha/beta", a etiqueta de versão e o botão de troca
de modo de jogo (PvP/PvE) no menu principal.

## ⚠️ O problema principal: nomes ofuscados

O código original foi escrito para a versão do cliente que o autor usava
(aparenta ser SPT 3.9). O jogo (`Assembly-CSharp.dll`) é ofuscado pela
Battlestate Games a cada atualização — nomes como `method_3`, `method_6`,
`____alphaWarningGameObject`, `____alphaVersionLabel` e
`____toggleGameModeButton` **não são garantidos entre versões**. Na 4.1.2
podem ter mudado (ex: `method_3` pode agora ser `method_5`, ou o campo pode
ter outro nome/índice).

Por isso, colar o código tal como está pode:
- Não compilar (o método/campo já não existe com esse nome), ou
- Compilar mas fazer o patch a um método errado, causando crashes ou
  comportamento estranho.

**Tens de confirmar os nomes atuais contra a tua própria instalação da
4.1.2 antes de compilar.** Os ficheiros `.cs` deste projeto já têm
comentários `ATENÇÃO` nos sítios onde isto importa.

## Passo 1 — Ferramentas necessárias

- **.NET SDK** (não precisas do Visual Studio completo) — descarrega em
  https://dotnet.microsoft.com/download (a versão LTS mais recente serve).
  Depois de instalado, confirma no `cmd`:
  ```cmd
  dotnet --version
  ```
- [dnSpyEx](https://github.com/dnSpyEx/dnSpy) (fork mantido do dnSpy) —
  para abrir e navegar no `Assembly-CSharp.dll` da tua instalação.
- Uma instalação limpa e a funcionar do SPT 4.1.2 (com o cliente do Tarkov
  correspondente).

Este projeto usa um `.csproj` no formato "SDK-style" com o pacote
`Microsoft.NETFramework.ReferenceAssemblies`, o que permite compilar para
`net472` (o alvo do BepInEx/Unity) só com o `dotnet build`, sem precisares
de instalar Visual Studio nem "Build Tools". Na primeira compilação o
`dotnet` vai descarregar esse pacote do NuGet — precisas de internet nessa
altura.

## Passo 2 — Localizar os DLLs de referência

Na tua pasta do SPT 4.1.2, vais precisar de:

```
<SPT>\BepInEx\core\BepInEx.dll
<SPT>\BepInEx\core\0Harmony.dll
<SPT>\BepInEx\plugins\spt\spt-common.dll
<SPT>\BepInEx\plugins\spt\spt-core.dll
<SPT>\BepInEx\plugins\spt\spt-reflection.dll
<SPT>\EscapeFromTarkov_Data\Managed\Assembly-CSharp.dll
<SPT>\EscapeFromTarkov_Data\Managed\UnityEngine.dll
<SPT>\EscapeFromTarkov_Data\Managed\UnityEngine.CoreModule.dll
<SPT>\EscapeFromTarkov_Data\Managed\UnityEngine.UI.dll
<SPT>\EscapeFromTarkov_Data\Managed\Comfort.dll
```

Os nomes exatos dentro de `plugins\spt\` podem variar ligeiramente entre
builds da 4.1.2 (por vezes vêm com sufixo de versão) — confirma o que lá
está e ajusta o `.csproj` incluído.

Edita a linha `<SptRoot>C:\SPT_4.1.2</SptRoot>` no `HideBetaRework.csproj`
para o caminho real da tua instalação.

## Passo 3 — Encontrar os métodos certos com o dnSpy

1. Abre o dnSpyEx e carrega `Assembly-CSharp.dll` da tua pasta
   `EscapeFromTarkov_Data\Managed`.
2. Usa Ctrl+Shift+K ("Search Assemblies") para procurar a classe
   `MenuScreen`.
3. Dentro de `MenuScreen`, procura o método que:
   - É chamado quando o menu principal é mostrado/inicializado (costuma
     conter referências a `SetActive` em vários `GameObject`, incluindo
     o do aviso de alpha).
   - Vais ver campos privados do tipo `GameObject` (aviso de alpha) e
     `ChangeGameModeButton` (botão de troca de modo). Usa "Analyze" (botão
     direito → Analyze) sobre o campo para confirmares onde é usado.
4. Repete o processo para `PreloaderUI`, procurando o método que ativa/
   desativa o `LocalizedText` da etiqueta de versão alpha (normalmente no
   ecrã de loading inicial).
5. Anota os nomes reais (`methodX`, `____campoY`) que encontrares — vão
   substituir `method_3`, `method_6`, `____alphaWarningGameObject`,
   `____alphaVersionLabel` e `____toggleGameModeButton` nos ficheiros
   `.cs` deste projeto.

Dica: se o dnSpy mostrar muitos "method_N" parecidos, filtra por métodos
que não têm parâmetros e que são chamados a partir do `Awake()` /
`Start()` / método de inicialização da tela — os patches originais visam
justamente o método de setup do ecrã.

## Passo 4 — Atualizar o código

Substitui nos 3 ficheiros de patch (`HideBetaPatch.cs`, `HideVersionPatch.cs`,
`HideGameModePatch.cs`) os nomes ofuscados pelos que encontraste no dnSpy.
Se o `AccessTools.Method` não encontrar o método, o jogo vai dar erro no
log do BepInEx (`BepInEx\LogOutput.log`) ao carregar — usa isso para
depurar.

## Passo 5 — Compilar pelo cmd

Abre o `cmd` normal (não precisas de "Developer Command Prompt"), navega
até à pasta do projeto e corre:

```cmd
cd C:\caminho\para\HideBetaRework-4.1.2
dotnet build HideBetaRework.csproj -c Release
```

Ou simplesmente faz duplo clique em `build.bat` (ou corre `build.bat` no
cmd), que faz o mesmo e mostra mensagens mais claras.

- A DLL final fica em `bin\Release\HideBetaRework.dll`.
- Se o caminho `SptRoot` no `.csproj` estiver correto e a pasta
  `BepInEx\plugins` existir, a DLL é copiada automaticamente para lá.
- Se vires `error MSB...` ou `metadata file ... could not be found`,
  confirma o valor de `<SptRoot>` no `HideBetaRework.csproj` — tem de
  apontar para a pasta raiz da tua instalação SPT 4.1.2.
- Se vires erros de rede/NuGet na primeira compilação, confirma que tens
  internet ativa (é só necessário na primeira vez, para descarregar o
  `Microsoft.NETFramework.ReferenceAssemblies`).

Depois de compilar sem erros, arranca o SPT 4.1.2 e confirma no
`BepInEx\LogOutput.log` que aparece "HideBetaRework carregado!" sem
erros de patch.

## Progresso do porte (SPT 4.1.2)

- ✅ `HideBetaPatch.cs` / `HideGameModePatch.cs` — confirmados. Nesta
  versão do jogo, `MenuScreen` já não está tão ofuscada: os campos
  `_alphaWarningGameObject` e `_toggleGameModeButton` são **públicos**
  (não precisam do truque `____` do Harmony), e o antigo `method_3`
  corresponde a `ChangeToReconnectionAvailable(bool)`.

  **Caso limite conhecido:** o botão de modo de jogo também é ativado/
  desativado por `ChangeScreenInGameStatus(bool)` (usado quando entras/
  sais duma raid, no menu "minimizado"). Se repares que o botão volta a
  aparecer nesse ecrã, adiciona um segundo `ModulePatch` igual ao
  `HideGameModePatch`, mas visando `ChangeScreenInGameStatus` em vez de
  `ChangeToReconnectionAvailable`.

- ✅ `HideVersionPatch.cs` — confirmado. `PreloaderUI.Awake()` é onde o
  campo público `_alphaVersionLabel` (LocalizedText) é configurado; nunca
  é desativado depois, por isso um Postfix simples chega para o esconder.

## Nota sobre o `HideTopGlowPatch`

O mod original tinha um quarto patch (`HideTopGlowPatch.cs`) que estava
comentado (desativado) no `Plugin.cs` original — provavelmente ainda em
desenvolvimento ou instável. Não o incluí aqui; se quiseres recriá-lo,
o processo é o mesmo do Passo 3, mas à procura do elemento visual do
"brilho" (glow) no topo do menu.
