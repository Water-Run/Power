# Notizen zur Motorfortsetzung

[English](NEXT_ENGINE_STEP.md) · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · [한국어](NEXT_ENGINE_STEP.ko.md) · **Deutsch** · [Español](NEXT_ENGINE_STEP.es.md) · [Italiano](NEXT_ENGINE_STEP.it.md) · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## Fortsetzungspunkt

Eine feste Düse lässt Kraftstoff in beide Richtungen strömen. Jede Zelle erfasst die Dampfmasse und die mittlere Zeit seit dem Eintritt an einem der beiden Enden. [Verweilzeit des Kraftstoffs in einer Düse mit variablem Querschnitt](RELAXING_FUEL_NOZZLE.de.md)

Starten Sie `relaxing-fuel-nozzle`. Lesen Sie `mean_residence_time` in Sekunden an den inneren Zellen ab. Für den Anfangsbestand beginnt die Zeit bei null, für einströmenden Kraftstoff in der Mitte des Teilschritts. Der massengewichtete Mittelwert nutzt den Nettomassenstrom und verfolgt keine einzelnen Tropfen.

## Nächster Schritt

Durchfluss und Phasenwechselzeit mit Messungen an der Düse vergleichen. Tropfentransport modellieren und an einen geeigneten Brennraum koppeln.

## Abnahme

Unabhängige analytische/Grenzreferenzen, vollständige Masse/Energie und passende Schrittverfeinerung verlangen. Batch-Rollback, Abbruch, Zweige, stabile Kanäle, portables Replay und alte Leser erhalten. Danach Zündung, Einlass/Auslass, mechanische Verluste, Getriebeaktuation und ECU/TCU-Koordination fortsetzen.

Phasenschlupf, Zerstäubung, beweglicher Hals und kritischer Durchsatz sind ungeprüft. Die Parameter bleiben `unverified`.

[DEVELOPMENT_STATUS.de.md](DEVELOPMENT_STATUS.de.md) · [ROADMAP.de.md](ROADMAP.de.md) · [VALIDATION.de.md](VALIDATION.de.md)

[Kraftstoffaustritt mit eingefrorenem Dampfanteil und endliche Empfänger](FUEL_DISCHARGE.de.md)
