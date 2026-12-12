# 变截面喷嘴内的燃料停留时间

[English](RELAXING_FUEL_NOZZLE.md) · **简体中文** · [Français](RELAXING_FUEL_NOZZLE.fr.md) · [Русский](RELAXING_FUEL_NOZZLE.ru.md) · [日本語](RELAXING_FUEL_NOZZLE.ja.md) · [한국어](RELAXING_FUEL_NOZZLE.ko.md) · [Deutsch](RELAXING_FUEL_NOZZLE.de.md) · [Español](RELAXING_FUEL_NOZZLE.es.md) · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · [Português](RELAXING_FUEL_NOZZLE.pt-BR.md)

固定喷嘴允许燃料双向流动。每个单元记录蒸汽质量，以及燃料从任一端进入后的平均停留时间。

## 几何与停留时间

`relaxing_fuel_nozzle` 的储腔和内部单元均使用 `relaxing_fuel`。按从 A 到 B 的顺序填写 `face_areas`，数量比 `cells` 多一项。省略 `area`。通道形状固定，另接的针阀可控制储腔流量。

准一维近似要求截面缓变、壁面静止，液相和汽相共用速度、压力和温度。截面通量采用局部冻结波速，时间步受材料声速上界和最大截面限制。静止时单元压力与壁面作用力平衡。摩擦采用单元平均面积和体积权重。一阶输运会使波前扩散，需分别细化时间步和网格。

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

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.zh-CN.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## 物性依据

正庚烷示例采用恒定比热和一个饱和参考点。其余温度点用蒸汽压和量热数据检验近似误差。密度、体积模量、低热值、几何和弛豫时间均为研究假设。温度上下限表示求解范围，不能保证物性精度。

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

## 运行与观察

运行 `relaxing-fuel-nozzle`，读取内部单元的 `mean_residence_time`，单位为秒。初始燃料从零开始计时。新流入的燃料从子步中点开始计时。均值按质量加权，采用净质量通量，不跟踪单个液滴。

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> 相间滑移、喷雾、移动喉口和临界流量预测均未经验证。参数仍为 `unverified`。

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.zh-CN.md) · [`power.asset.v42`](ASSET_FORMAT.zh-CN.md) · [`VALIDATION`](VALIDATION.zh-CN.md)
