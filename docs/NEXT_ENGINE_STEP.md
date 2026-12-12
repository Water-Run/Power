# Engine development resume notes

**English** · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · [한국어](NEXT_ENGINE_STEP.ko.md) · [Deutsch](NEXT_ENGINE_STEP.de.md) · [Español](NEXT_ENGINE_STEP.es.md) · [Italiano](NEXT_ENGINE_STEP.it.md) · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## Resume point

A fixed nozzle transports fuel in either direction. Each cell tracks vapor mass and the mean time since fuel entered from either end. [Fuel residence in a variable-area nozzle](RELAXING_FUEL_NOZZLE.md)

Run `relaxing-fuel-nozzle`. Read `mean_residence_time` in seconds on the internal cells. Initial fuel starts at zero. Incoming fuel starts at zero at the substep midpoint. This mass-weighted mean uses the net mass flux and does not track individual droplets.

## Next increment

Check discharge and phase timing against measured nozzle data. Model spray transport and couple it to a compatible fired receiver.

## Acceptance

Require independent analytic or limiting references, full mass/energy ledgers and step refinement appropriate to the new equations. Preserve batch rollback, cancellation, forks, stable channels, portable replay and prior asset readers. Then continue ignition, intake/exhaust, mechanical losses, transmission actuation and coordinated ECU/TCU control.

No phase slip, spray, moving throat or critical flow prediction is validated. Parameters remain `unverified`.

[DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) · [ROADMAP.md](ROADMAP.md) · [VALIDATION.md](VALIDATION.md)

[Frozen-quality fuel discharge and finite receivers](FUEL_DISCHARGE.md)
