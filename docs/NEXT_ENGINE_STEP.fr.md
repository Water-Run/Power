# Notes de reprise du développement moteur

[English](NEXT_ENGINE_STEP.md) · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · **Français** · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · [한국어](NEXT_ENGINE_STEP.ko.md) · [Deutsch](NEXT_ENGINE_STEP.de.md) · [Español](NEXT_ENGINE_STEP.es.md) · [Italiano](NEXT_ENGINE_STEP.it.md) · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## Point de reprise

Une buse fixe permet un écoulement dans les deux sens. Chaque cellule suit la masse de vapeur et le temps moyen depuis l’entrée du carburant par l’une des extrémités. [Temps de séjour du carburant dans une buse à section variable](RELAXING_FUEL_NOZZLE.fr.md)

Lancez `relaxing-fuel-nozzle`. Lisez `mean_residence_time` en secondes dans les cellules internes. Le carburant initial part de zéro. Le carburant entrant part de zéro au milieu du sous-pas. La moyenne pondérée par la masse utilise le débit massique net sans suivre les gouttes individuelles.

## Prochaine étape

Comparer débit et durée du changement de phase aux mesures sur buse. Modéliser le jet pulvérisé et le coupler à une chambre de combustion compatible.

## Acceptation

Exiger références analytiques ou limites indépendantes, bilans complets masse/énergie et raffinement du pas adapté. Préserver retour arrière complet, annulation, branches, canaux stables, rejeu portable et anciens lecteurs. Continuer ensuite allumage, admission/échappement, pertes mécaniques, transmission et coordination ECU/TCU.

Le glissement, la pulvérisation, le col mobile et la prévision du débit critique restent sans validation. Les paramètres restent `unverified`.

[DEVELOPMENT_STATUS.fr.md](DEVELOPMENT_STATUS.fr.md) · [ROADMAP.fr.md](ROADMAP.fr.md) · [VALIDATION.fr.md](VALIDATION.fr.md)

[Décharge de carburant à titre figé et récepteurs finis](FUEL_DISCHARGE.fr.md)
