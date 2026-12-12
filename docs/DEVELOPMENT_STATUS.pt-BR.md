# Estado de desenvolvimento

[English](DEVELOPMENT_STATUS.md) · [简体中文](DEVELOPMENT_STATUS.zh-CN.md) · [Français](DEVELOPMENT_STATUS.fr.md) · [Русский](DEVELOPMENT_STATUS.ru.md) · [日本語](DEVELOPMENT_STATUS.ja.md) · [한국어](DEVELOPMENT_STATUS.ko.md) · [Deutsch](DEVELOPMENT_STATUS.de.md) · [Español](DEVELOPMENT_STATUS.es.md) · [Italiano](DEVELOPMENT_STATUS.it.md) · **Português**

O Power! tem um núcleo de simulação gerenciado, documentos de modelo compartilhados e assets portáteis, uma CLI sem interface, um serviço de agente MCP e um estúdio Unity preparado. Laboratórios sintéticos exercitam comportamentos de motor, transmissão, hidráulica e elétrica. Powertrains completos, controle coordenado de ECU/TCU, calibração medida e um aplicativo Unity de desktop aceito continuam inacabados.

## Implementação atual

| Área | Implementado | Aceitação restante |
|---|---|---|
| Núcleo | Unidades explícitas e IDs estáveis; compilação imutável; tempo inteiro limitado; balanços observáveis; replay, cancelamento, ramificações independentes e rollback do lote inteiro | Evidência de longa duração e de powertrain completo |
| Motor | Cilindros fechados/abertos, trabalho de pressão da biela-manivela, escoamento de gás bidirecional, válvulas cronometradas pelo virabrequim, calor de parede e combustão premisturada prescrita | Admissão/escape detalhados, ignição, perdas mecânicas, termoquímica mais rica e comportamento medido do motor |
| Combustível | Dosagem por ciclo, trilhos flexíveis com bomba, tanques finitos, retornos conservativos de alívio, evaporação de filme, agulhas físicas e previsão limitada de fechamento; [Geometria do tanque e espaço gasoso finito](TANK_HEADSPACE.pt-BR.md); [Equilíbrio de fases do combustível e limites de suprimento](FUEL_PHASE_EQUILIBRIUM.pt-BR.md); [Equilíbrio do tanque com volume líquido finito](TANK_PHASE_EQUILIBRIUM.pt-BR.md); [Bomba de combustível com mudança de fase acionada por eixo](FUEL_CHAMBER_PUMP.pt-BR.md); [Descarga de combustível com título congelado e receptores finitos](FUEL_DISCHARGE.pt-BR.md); [Dutos de combustível compressível em equilíbrio](EQUILIBRIUM_FUEL_DUCT.pt-BR.md); [Câmaras de combustível compressível acionadas por eixo](COMPRESSIBLE_FUEL_CHAMBER.pt-BR.md); [Bocais de combustível compressível com título congelado](COMPRESSIBLE_FUEL_NOZZLE.pt-BR.md); [Trânsito de combustível em equilíbrio nos bocais](EQUILIBRIUM_FUEL_NOZZLE.pt-BR.md); [Relaxação de fase do combustível com taxa finita](RELAXING_FUEL.pt-BR.md); [Bombas de combustível com relaxação e dosagem congelada](RELAXING_FUEL_BOUNDARIES.pt-BR.md) · [Tempo de residência do combustível em um bocal de seção variável](RELAXING_FUEL_NOZZLE.pt-BR.md) | Comparar a vazão e o tempo de mudança de fase com medições no bocal. Modelar o transporte das gotas e acoplá-lo a uma câmara de combustão compatível. |
| Transmissão | Embreagens estática/deslizante, acionamento por contato, engrenagens/planetárias com sinal, conversor/trava mapeados e caminhos DCT de sete marchas à frente/ré e Ravigneaux de quatro faixas à frente/ré com giro/inércia orbital dos planetas resolvidos | Flexibilidade/perdas de engrenamento e divisão de carga, acionamento DCT, controle completo de pressão/troca da AT e roteamento medido, trocas coordenadas, perdas medidas e comportamento mais rico do conversor |
| Hidráulica | Volumes flexíveis, restrições, bombas com vazamento/arrasto explícitos, alívio, pistões dinâmicos, carretéis dosados e acumuladores de gás de energia finita | Mapas medidos de válvula/acumulador/bomba, atrito de vedação, cavitação e hidráulica completa da transmissão |
| Elétrica | Motores RL, solenoides recíprocos de indutância variável, bateria de carga finita, polarização por resistência/RC, conversão de duty médio e acessórios | Comportamento químico/térmico medido, BMS, controle de corrente e integração completa da alimentação |
| Controles | PI de pressão amostrado, dose/fechamento da agulha, transição DCT escalonada e trocas AT por realimentação de pressão com confirmação física da trava | Coordenação de torque ECU/TCU, sensores, atuadores e tratamento de falhas |
| Documentos e assets | 69 laboratórios JSON/CLI, 68 exemplos MCP, asset v42 e leitores v1-v41 | Edição/salvamento e coleções de modelos calibrados |
| Agentes | Doze ferramentas MCP definidas por esquema; evidência compacta, verificações de revisão e diagnósticos acionáveis | Fluxos de trabalho completos para o escopo físico/de controle restante |
| Unity | Importação de modelo, reprodução em ticks exatos, componentes 3D esquemáticos, controles, reinício e testes de ciclo de vida preparados · Gráficos com seleção de canais | Editor / Play / Player / IL2CPP · Edição e gravação de grafos |
| Acervo nativo | Protótipos de pesquisa Zig 0.15.2, ABI preservado e procedência original das fontes | Referência histórica; a migração gerenciada continua separada da funcionalidade completa |

Core e Assets visam tanto `net10.0` quanto `netstandard2.1`; o Core não tem dependência de Unity, transporte, provedor de modelos nem de terceiros. Os scripts de Assets do Unity usam C# 9. O Unity carrega os assemblies Standard compilados pelo SDK externo; ele não compila código-fonte .NET 10/C# 14.

O bocal fixo permite fluxo nos dois sentidos. Cada célula registra a massa de vapor e o tempo médio desde a entrada do combustível por qualquer extremidade. [Tempo de residência do combustível em um bocal de seção variável](RELAXING_FUEL_NOZZLE.pt-BR.md)

Execute `relaxing-fuel-nozzle` e leia `mean_residence_time` em segundos nas células internas. O combustível inicial começa em zero. Para o combustível que entra, a contagem começa na metade do subpasso. A média ponderada pela massa usa o fluxo de massa líquido sem rastrear gotas individuais.

[Referência de quantidade de movimento na entrada líquida](LIQUID_COLUMN.pt-BR.md) · [Quantidade de movimento da linha finita de combustível líquido](FUEL_INERTIAL_PIPE.pt-BR.md)

## Evidência e limites

O comando serial exigido `dotnet run --file tools/Build.cs -- verify` cobre ambos os alvos de assembly, um processo MCP real, todos os laboratórios, o arquivo Zig e a ABI C#. Contagens, resultados e caminhos dos logs estão em [VALIDATION.md](VALIDATION.md). Verificações Standard no .NET 10 não estabelecem aceitação do runtime Unity.

O suprimento inclui [tanques finitos](LIQUID_FUEL_TANK.pt-BR.md) e [retornos de alívio rastreados](LIQUID_FUEL_RETURN.pt-BR.md), com balanços de massa, energia calórica/química e trabalho de pressão. O [controlador AT hidráulico](AT_CONTROL.pt-BR.md) regula pressão dos atuadores e confirma marcha/trava físicas. Referências independentes e transações completas sustentam esses modelos de pesquisa; coordenação ECU/TCU completa e comportamento medido do hardware seguem pendentes.

`POWER_UNITY_EDITOR` não está definido no ambiente atual. Importação Studio, reprodução e testes preparados ainda precisam de evidência real de Editor/Play, renderização e Player/IL2CPP.

Todos os parâmetros permanecem `unverified`. EA211 DJS + DQ200 e PSA EC5 + AT8 mantêm limites completos e manifestos de evidência em [assets/samples](../assets/samples). Medições OEM ausentes continuam ausentes. Licenças e procedência histórica do código são preservadas.

CLI `list-labs`, descoberta de exemplos MCP e verificação serial compartilham [um catálogo de laboratórios](../assets/labs/catalog.json). A verificação exige a cobertura de cada fonte de laboratório.

## Dados dos veículos

As duas configurações são provisórias. A tabela conta as entradas dos dois inventários de fontes. Cada valor confirmado tem um escopo definido. A calibração ainda exige a conferência do veículo doador, dos mapas do motor e dos dados da transmissão.

| `source_manifest.toml` | `sources` | `confirmed_parameters` | `needs_verification` | `provisional_assumptions` |
|---|---:|---:|---:|---:|
| [EA211 DJS + DQ200](../assets/samples/ea211_djs_dq200/source_manifest.toml) | 7 | 21 | 11 | 4 |
| [PSA EC5 + AT8 4AT](../assets/samples/psa_ec5_at8_4at/source_manifest.toml) | 7 | 15 | 12 | 4 |

Verifique primeiro a identidade do veículo doador e os mapas do motor. Para a DQ200, confirme as relações finais e os dados das embreagens. Para a AT8 de quatro marchas, confirme o conversor, o bloqueio e a hidráulica.

## Próxima sequência de desenvolvimento

1. Comparar a vazão e o tempo de mudança de fase com medições no bocal. Modelar o transporte das gotas e acoplá-lo a uma câmara de combustão compatível.
2. Estenda o motor com controle de ignição, dinâmica de admissão/escape, perdas mecânicas e termoquímica mais rica. Conserve o objetivo completo do motor.
3. Estender acionamento DCT e hidráulica planetária/AT medida, depois coordenar solicitações de torque e trocas ECU/TCU com os controladores DCT e AT amostrados existentes. Acrescentar sensores/atuadores medidos e falhas recuperáveis.
4. Verificar seleção de canais e reprodução no Editor com `unity-test` e depois testar Player/IL2CPP. A edição e a gravação de grafos continuam pendentes.
5. Obtenha mapas medidos, dados OEM e orçamentos de incerteza para os dois powertrains alvo antes de declarar amostras calibradas ou prontidão de lançamento.
