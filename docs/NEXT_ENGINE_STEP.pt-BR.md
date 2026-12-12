# Notas de retomada do desenvolvimento do motor

[English](NEXT_ENGINE_STEP.md) · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · [한국어](NEXT_ENGINE_STEP.ko.md) · [Deutsch](NEXT_ENGINE_STEP.de.md) · [Español](NEXT_ENGINE_STEP.es.md) · [Italiano](NEXT_ENGINE_STEP.it.md) · **Português**

## Ponto de retomada

O bocal fixo permite fluxo nos dois sentidos. Cada célula registra a massa de vapor e o tempo médio desde a entrada do combustível por qualquer extremidade. [Tempo de residência do combustível em um bocal de seção variável](RELAXING_FUEL_NOZZLE.pt-BR.md)

Execute `relaxing-fuel-nozzle` e leia `mean_residence_time` em segundos nas células internas. O combustível inicial começa em zero. Para o combustível que entra, a contagem começa na metade do subpasso. A média ponderada pela massa usa o fluxo de massa líquido sem rastrear gotas individuais.

## Próximo incremento

Comparar a vazão e o tempo de mudança de fase com medições no bocal. Modelar o transporte das gotas e acoplá-lo a uma câmara de combustão compatível.

## Aceitação

Exigir referências analíticas/limite independentes, balanços completos de massa/energia e refinamento apropriado. Preservar rollback do lote, cancelamento, ramos, canais estáveis, replay portável e leitores antigos. Continuar depois ignição, admissão/escape, perdas mecânicas, transmissão e coordenação ECU/TCU.

Deslizamento entre fases, pulverização, garganta móvel e previsão de vazão crítica seguem sem validação. Os parâmetros continuam `unverified`.

[DEVELOPMENT_STATUS.pt-BR.md](DEVELOPMENT_STATUS.pt-BR.md) · [ROADMAP.pt-BR.md](ROADMAP.pt-BR.md) · [VALIDATION.pt-BR.md](VALIDATION.pt-BR.md)

[Descarga de combustível com título congelado e receptores finitos](FUEL_DISCHARGE.pt-BR.md)
