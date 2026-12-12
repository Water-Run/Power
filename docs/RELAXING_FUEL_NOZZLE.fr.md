# Temps de séjour du carburant dans une buse à section variable

[English](RELAXING_FUEL_NOZZLE.md) · [简体中文](RELAXING_FUEL_NOZZLE.zh-CN.md) · **Français** · [Русский](RELAXING_FUEL_NOZZLE.ru.md) · [日本語](RELAXING_FUEL_NOZZLE.ja.md) · [한국어](RELAXING_FUEL_NOZZLE.ko.md) · [Deutsch](RELAXING_FUEL_NOZZLE.de.md) · [Español](RELAXING_FUEL_NOZZLE.es.md) · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · [Português](RELAXING_FUEL_NOZZLE.pt-BR.md)

Une buse fixe permet un écoulement dans les deux sens. Chaque cellule suit la masse de vapeur et le temps moyen depuis l’entrée du carburant par l’une des extrémités.

## Géométrie et séjour

Avec `relaxing_fuel_nozzle`, utilisez `relaxing_fuel` pour les réservoirs et les cellules. Indiquez une valeur de plus dans `face_areas` que dans `cells`, de A vers B. Omettez `area`. La géométrie est fixe. Une aiguille séparée peut doser le débit d’un réservoir relié.

Le modèle quasi unidimensionnel suppose une section progressive, une paroi fixe et une vitesse, une pression et une température communes aux phases. Les flux utilisent les vitesses d’onde locales à composition figée. Le pas dépend de la borne acoustique du fluide et de la plus grande section. Au repos, la pression équilibre les forces de paroi. Le frottement utilise la section moyenne et les poids volumiques. Le transport du premier ordre diffuse les fronts. Affinez le pas et le maillage.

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

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.fr.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## Données du fluide

L’exemple du n-heptane utilise des capacités thermiques constantes et un point de saturation. Les autres températures permettent une comparaison aux pressions de vapeur et aux mesures calorimétriques. La masse volumique, le module de compressibilité, le pouvoir calorifique, la géométrie et le temps de relaxation restent des hypothèses. Les limites thermiques définissent la plage de calcul sans garantir la précision des propriétés.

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

## Exécution et observation

Lancez `relaxing-fuel-nozzle`. Lisez `mean_residence_time` en secondes dans les cellules internes. Le carburant initial part de zéro. Le carburant entrant part de zéro au milieu du sous-pas. La moyenne pondérée par la masse utilise le débit massique net sans suivre les gouttes individuelles.

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> Le glissement, la pulvérisation, le col mobile et la prévision du débit critique restent sans validation. Les paramètres restent `unverified`.

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.fr.md) · [`power.asset.v42`](ASSET_FORMAT.fr.md) · [`VALIDATION`](VALIDATION.fr.md)
