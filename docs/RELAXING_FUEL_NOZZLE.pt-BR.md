# Tempo de residência do combustível em um bocal de seção variável

[English](RELAXING_FUEL_NOZZLE.md) · [简体中文](RELAXING_FUEL_NOZZLE.zh-CN.md) · [Français](RELAXING_FUEL_NOZZLE.fr.md) · [Русский](RELAXING_FUEL_NOZZLE.ru.md) · [日本語](RELAXING_FUEL_NOZZLE.ja.md) · [한국어](RELAXING_FUEL_NOZZLE.ko.md) · [Deutsch](RELAXING_FUEL_NOZZLE.de.md) · [Español](RELAXING_FUEL_NOZZLE.es.md) · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · **Português**

O bocal fixo permite fluxo nos dois sentidos. Cada célula registra a massa de vapor e o tempo médio desde a entrada do combustível por qualquer extremidade.

## Geometria e residência

Use `relaxing_fuel` nos reservatórios e nas células de `relaxing_fuel_nozzle`. Inclua em `face_areas` um valor a mais que em `cells`, de A para B. Omita `area`. A geometria é fixa. Uma agulha separada pode dosar a vazão de um reservatório conectado.

O modelo quase unidimensional supõe mudanças graduais de seção, parede fixa e velocidade, pressão e temperatura comuns às fases. Os fluxos usam velocidades de onda locais com composição congelada. O limite acústico do material e a maior seção limitam o passo. Em repouso a pressão equilibra as forças da parede. O atrito usa a área média e pesos por volume. O transporte de primeira ordem difunde frentes. Verifique o refinamento do passo e da malha.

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

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.pt-BR.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## Dados do material

O exemplo de n-heptano usa capacidades térmicas constantes e uma referência de saturação. Nas outras temperaturas a aproximação é comparada a dados de pressão de vapor e calorimetria. Densidade, módulo volumétrico, poder calorífico, geometria e tempo de relaxamento são hipóteses de pesquisa. Os limites de temperatura definem a faixa de cálculo sem garantir a precisão das propriedades.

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

## Execução e observação

Execute `relaxing-fuel-nozzle` e leia `mean_residence_time` em segundos nas células internas. O combustível inicial começa em zero. Para o combustível que entra, a contagem começa na metade do subpasso. A média ponderada pela massa usa o fluxo de massa líquido sem rastrear gotas individuais.

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> Deslizamento entre fases, pulverização, garganta móvel e previsão de vazão crítica seguem sem validação. Os parâmetros continuam `unverified`.

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.pt-BR.md) · [`power.asset.v42`](ASSET_FORMAT.pt-BR.md) · [`VALIDATION`](VALIDATION.pt-BR.md)
