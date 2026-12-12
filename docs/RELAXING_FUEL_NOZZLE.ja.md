# 可変断面ノズル内の燃料滞留時間

[English](RELAXING_FUEL_NOZZLE.md) · [简体中文](RELAXING_FUEL_NOZZLE.zh-CN.md) · [Français](RELAXING_FUEL_NOZZLE.fr.md) · [Русский](RELAXING_FUEL_NOZZLE.ru.md) · **日本語** · [한국어](RELAXING_FUEL_NOZZLE.ko.md) · [Deutsch](RELAXING_FUEL_NOZZLE.de.md) · [Español](RELAXING_FUEL_NOZZLE.es.md) · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · [Português](RELAXING_FUEL_NOZZLE.pt-BR.md)

固定ノズルには両方向に燃料が流れます。各セルは蒸気質量と、どちらかの端から流入してからの平均滞留時間を記録します。

## 形状と滞留時間

`relaxing_fuel_nozzle` の両端の容器と内部セルには `relaxing_fuel` を使います。`face_areas` には A から B の順に `cells` より一つ多くの値を指定し、`area` は省略します。流路形状は固定です。接続した容器の流量は別のニードルで調節できます。

準一次元近似では断面が緩やかに変化し、壁は静止し、両相は速度、圧力、温度を共有します。流束には局所的な凍結音速を使い、時間刻みは物性による音速上限と最大断面積で制限します。静止時には圧力と壁面力が釣り合います。摩擦には平均断面積と体積重みを使います。一次精度の輸送で波面が拡散するため、時間刻みと格子を細かくして確認してください。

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

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.ja.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## 物性の根拠

n-ヘプタンの例は一定比熱と飽和基準点を使います。他の温度では蒸気圧と熱量測定値で近似を確認します。密度、体積弾性率、発熱量、形状、緩和時間は研究用の仮定です。温度範囲は計算の範囲を表し、物性精度を保証しません。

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

## 実行と観測

`relaxing-fuel-nozzle` を実行し、内部セルの `mean_residence_time` を秒単位で読み取ります。初期燃料は時刻ゼロから、流入燃料はサブステップの中点から計時します。正味質量流束を使った質量加重平均で、個々の液滴は追跡しません。

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> 相間滑り、噴霧、可動スロート、臨界流量予測は未検証です。パラメーターは `unverified` です。

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.ja.md) · [`power.asset.v42`](ASSET_FORMAT.ja.md) · [`VALIDATION`](VALIDATION.ja.md)
