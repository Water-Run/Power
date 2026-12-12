# Note sulla ripresa dello sviluppo del motore

[English](NEXT_ENGINE_STEP.md) · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · [한국어](NEXT_ENGINE_STEP.ko.md) · [Deutsch](NEXT_ENGINE_STEP.de.md) · [Español](NEXT_ENGINE_STEP.es.md) · **Italiano** · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## Punto di ripresa

L’ugello fisso permette il flusso nei due sensi. Ogni cella registra la massa di vapore e il tempo medio dall’ingresso del carburante da una delle due estremità. [Tempo di permanenza del carburante in un ugello a sezione variabile](RELAXING_FUEL_NOZZLE.it.md)

Eseguire `relaxing-fuel-nozzle` e leggere `mean_residence_time` in secondi nelle celle interne. Il carburante iniziale parte da zero. Per il carburante in ingresso il tempo decorre da metà sottopasso. La media ponderata per massa usa il flusso massico netto senza seguire le singole gocce.

## Prossimo incremento

Confrontare portata e tempo di cambio di fase con misure sull’ugello. Modellare il trasporto delle gocce e accoppiarlo a una camera di combustione compatibile.

## Accettazione

Richiedere riferimenti analitici/limite indipendenti, bilanci completi massa/energia e raffinamento appropriato. Conservare rollback del lotto, annullamento, rami, canali stabili, replay portabile e vecchi lettori. Continuare poi accensione, aspirazione/scarico, perdite meccaniche, trasmissione e coordinamento ECU/TCU.

Lo scorrimento tra le fasi, la nebulizzazione, la gola mobile e la previsione della portata critica non sono convalidati. I parametri restano `unverified`.

[DEVELOPMENT_STATUS.it.md](DEVELOPMENT_STATUS.it.md) · [ROADMAP.it.md](ROADMAP.it.md) · [VALIDATION.it.md](VALIDATION.it.md)

[Scarico carburante a titolo congelato e ricevitori finiti](FUEL_DISCHARGE.it.md)
