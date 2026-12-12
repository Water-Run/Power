# Verweilzeit des Kraftstoffs in einer Düse mit variablem Querschnitt

[English](RELAXING_FUEL_NOZZLE.md) · [简体中文](RELAXING_FUEL_NOZZLE.zh-CN.md) · [Français](RELAXING_FUEL_NOZZLE.fr.md) · [Русский](RELAXING_FUEL_NOZZLE.ru.md) · [日本語](RELAXING_FUEL_NOZZLE.ja.md) · [한국어](RELAXING_FUEL_NOZZLE.ko.md) · **Deutsch** · [Español](RELAXING_FUEL_NOZZLE.es.md) · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · [Português](RELAXING_FUEL_NOZZLE.pt-BR.md)

Eine feste Düse lässt Kraftstoff in beide Richtungen strömen. Jede Zelle erfasst die Dampfmasse und die mittlere Zeit seit dem Eintritt an einem der beiden Enden.

## Geometrie und Verweilzeit

Verwenden Sie bei `relaxing_fuel_nozzle` für Behälter und Zellen `relaxing_fuel`. Geben Sie in `face_areas` einen Wert mehr als in `cells` an, von A nach B. Lassen Sie `area` weg. Die Geometrie bleibt fest. Eine separate Nadel kann den Durchfluss eines angeschlossenen Behälters regeln.

Das quasi eindimensionale Modell setzt sanfte Querschnittsänderungen, feste Wände sowie gemeinsame Geschwindigkeit, Temperatur und gemeinsamen Druck der Phasen voraus. Die Flüsse nutzen lokale Wellengeschwindigkeiten bei fester Zusammensetzung. Die Schallgeschwindigkeitsgrenze und die größte Fläche begrenzen den Zeitschritt. In Ruhe gleicht der Druck die Wandkräfte aus. Die Reibung nutzt mittlere Zellflächen und Volumengewichte. Der Transport erster Ordnung verschmiert Fronten. Prüfen Sie feinere Zeitschritte und Gitter.

```text
N = 1..24, 13 + 9 N + 2 × 8 + 1 ≤ 128 ⇒ N ≤ 10
A_i = (A_left + A_right) / 2
Δz_i = V_i / A_i
Q_i = A_i u_i
D_i = A_i (V_i / Σ V_cells) (R_linear Q_i + R_quadratic |Q_i| Q_i)
d(m, m u, E, m x)/dt = A_left F_face,left - A_right F_face,right
                       + (0, p_i (A_right - A_left) - D_i, -(1-f) D_i u_i, m (x_eq - x)/τ)
f = fluid_heat_fraction
dE_wall/dt = Σ (1-f) D_i u_i
F = (ρ u, ρ u² + p, u (E/V + p), ρ u x)
F_face = (F_L + F_R - max(|u_L| + c_L, |u_R| + c_R) (U_R - U_L)) / 2
U = (m, m u, E, m x) / V
d(m a)/dt = m + Σ_in (ṁ a_in) - Σ_out (ṁ a)
a = mean_residence_time [s], x = vapor_mass_fraction
Δt ≤ 0.2 min(V) / (max(A_face) max(|u| + c_bound))
```

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.de.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## Stoffdaten

Das n-Heptan-Beispiel nutzt konstante Wärmekapazitäten und einen Sättigungsbezugspunkt. Bei weiteren Temperaturen dienen Dampfdruck und Kalorimetrie als Vergleich. Dichte, Kompressionsmodul, Heizwert, Geometrie und Relaxationszeit sind Forschungsannahmen. Die Temperaturgrenzen bestimmen den Rechenbereich ohne Garantie der Stoffwertgenauigkeit.

| n-C7H16 | SI |
|---|---|
| [NIST SRD 69 · CAS 142-82-5](https://webbook.nist.gov/cgi/cbook.cgi?ID=C142825&Mask=4) | M = 0.1002019 kg/mol |
| [Scott, 1974](https://webbook.nist.gov/cgi/cbook.cgi?ID=C142825&Mask=1) | cp_v(298.15 K) = 165.2 J/(mol K) |
| [Saito & Tanaka, 1988](https://webbook.nist.gov/cgi/cbook.cgi?ID=C142825&Mask=2) | cp_l(298.15 K) = 224.72 J/(mol K) |
| [Willingham et al., 1945 · NIST](https://webbook.nist.gov/cgi/cbook.cgi?ID=C142825&Mask=4#Thermo-Phase) | log10(p_sat / 1e5 Pa) = 4.02832 − 1268.636 / (T/K − 56.199), 299.07–372.43 K |
| [Majer et al., 1979 · NIST](https://webbook.nist.gov/cgi/cbook.cgi?ID=C142825&Mask=4#Thermo-Phase) | Δh(313 K, 333 K, 353 K) = 35.6, 34.4, 33.1 kJ/mol |
| T0, T, p | 313 K, 280–360 K, 0 < p ≤ 1 MPa |
| ρ0, K, LHV, τ | 670 kg/m³, 1 GPa, 44 MJ/kg, 20000 ns |

```text
R = 8.31446261815324 / M
cv_v = cp_v / M - R
c_l = cp_l / M
p0 = p_sat(T0)
h_c = (K / ρ0) ln(1 + p0 / K)
reference_pressure = p0 exp(-h_c / (R T0))
latent_internal_energy = 35600 / M - R T0 + h_c
```

## Ausführen und auswerten

Starten Sie `relaxing-fuel-nozzle`. Lesen Sie `mean_residence_time` in Sekunden an den inneren Zellen ab. Für den Anfangsbestand beginnt die Zeit bei null, für einströmenden Kraftstoff in der Mitte des Teilschritts. Der massengewichtete Mittelwert nutzt den Nettomassenstrom und verfolgt keine einzelnen Tropfen.

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> Phasenschlupf, Zerstäubung, beweglicher Hals und kritischer Durchsatz sind ungeprüft. Die Parameter bleiben `unverified`.

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.de.md) · [`power.asset.v42`](ASSET_FORMAT.de.md) · [`VALIDATION`](VALIDATION.de.md)
