# Tiempo de residencia del combustible en una tobera de sección variable

[English](RELAXING_FUEL_NOZZLE.md) · [简体中文](RELAXING_FUEL_NOZZLE.zh-CN.md) · [Français](RELAXING_FUEL_NOZZLE.fr.md) · [Русский](RELAXING_FUEL_NOZZLE.ru.md) · [日本語](RELAXING_FUEL_NOZZLE.ja.md) · [한국어](RELAXING_FUEL_NOZZLE.ko.md) · [Deutsch](RELAXING_FUEL_NOZZLE.de.md) · **Español** · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · [Português](RELAXING_FUEL_NOZZLE.pt-BR.md)

La tobera fija admite flujo en ambos sentidos. Cada celda registra la masa de vapor y el tiempo medio desde la entrada del combustible por cualquiera de los extremos.

## Geometría y residencia

Use `relaxing_fuel` en los depósitos y celdas de `relaxing_fuel_nozzle`. Incluya en `face_areas` un valor más que en `cells`, en orden de A a B. Omita `area`. La geometría es fija. Una aguja aparte puede dosificar el flujo de un depósito conectado.

El modelo cuasiunidimensional supone cambios suaves de sección, pared fija y velocidad, presión y temperatura comunes a las fases. Los flujos usan velocidades de onda locales con composición congelada. El límite acústico del material y la mayor sección limitan el paso. En reposo la presión equilibra las fuerzas de pared. La fricción usa el área media y pesos por volumen. El transporte de primer orden difumina los frentes. Compruebe el refinamiento de tiempo y malla.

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

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.es.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## Datos del material

El ejemplo de n-heptano usa capacidades térmicas constantes y una referencia de saturación. A otras temperaturas se compara con datos de presión de vapor y calorimetría. Densidad, módulo volumétrico, poder calorífico, geometría y tiempo de relajación son hipótesis de investigación. Los límites de temperatura delimitan el cálculo sin garantizar la precisión de las propiedades.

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

## Ejecución y observación

Ejecute `relaxing-fuel-nozzle` y consulte `mean_residence_time` en segundos en las celdas internas. El combustible inicial parte de cero. Para el entrante, el tiempo empieza a mitad del subpaso. La media ponderada por masa utiliza el flujo másico neto sin seguir gotas individuales.

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> El deslizamiento, la pulverización, la garganta móvil y la predicción de caudal crítico siguen sin validarse. Los parámetros son `unverified`.

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.es.md) · [`power.asset.v42`](ASSET_FORMAT.es.md) · [`VALIDATION`](VALIDATION.es.md)
