# Notas de reanudación del desarrollo del motor

[English](NEXT_ENGINE_STEP.md) · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · [한국어](NEXT_ENGINE_STEP.ko.md) · [Deutsch](NEXT_ENGINE_STEP.de.md) · **Español** · [Italiano](NEXT_ENGINE_STEP.it.md) · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## Punto de continuación

La tobera fija admite flujo en ambos sentidos. Cada celda registra la masa de vapor y el tiempo medio desde la entrada del combustible por cualquiera de los extremos. [Tiempo de residencia del combustible en una tobera de sección variable](RELAXING_FUEL_NOZZLE.es.md)

Ejecute `relaxing-fuel-nozzle` y consulte `mean_residence_time` en segundos en las celdas internas. El combustible inicial parte de cero. Para el entrante, el tiempo empieza a mitad del subpaso. La media ponderada por masa utiliza el flujo másico neto sin seguir gotas individuales.

## Próximo incremento

Contrastar el caudal y el tiempo de cambio de fase con mediciones en la tobera. Modelar el transporte de gotas y acoplarlo a una cámara de combustión compatible.

## Aceptación

Exigir referencias analíticas o límite independientes, balances completos de masa/energía y refinamiento adecuado. Preservar rollback de lote, cancelación, ramas, canales estables, replay portable y lectores anteriores. Continuar luego encendido, admisión/escape, pérdidas mecánicas, transmisión y coordinación ECU/TCU.

El deslizamiento, la pulverización, la garganta móvil y la predicción de caudal crítico siguen sin validarse. Los parámetros son `unverified`.

[DEVELOPMENT_STATUS.es.md](DEVELOPMENT_STATUS.es.md) · [ROADMAP.es.md](ROADMAP.es.md) · [VALIDATION.es.md](VALIDATION.es.md)

[Descarga de combustible con calidad congelada y receptores finitos](FUEL_DISCHARGE.es.md)
