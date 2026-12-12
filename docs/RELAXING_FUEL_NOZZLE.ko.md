# 가변 단면 노즐의 연료 체류 시간

[English](RELAXING_FUEL_NOZZLE.md) · [简体中文](RELAXING_FUEL_NOZZLE.zh-CN.md) · [Français](RELAXING_FUEL_NOZZLE.fr.md) · [Русский](RELAXING_FUEL_NOZZLE.ru.md) · [日本語](RELAXING_FUEL_NOZZLE.ja.md) · **한국어** · [Deutsch](RELAXING_FUEL_NOZZLE.de.md) · [Español](RELAXING_FUEL_NOZZLE.es.md) · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · [Português](RELAXING_FUEL_NOZZLE.pt-BR.md)

고정 노즐에서는 연료가 양방향으로 흐릅니다. 각 셀은 증기 질량과 양쪽 끝 중 하나로 유입된 뒤의 평균 체류 시간을 기록합니다.

## 형상과 체류 시간

`relaxing_fuel_nozzle`의 저장조와 내부 셀에는 `relaxing_fuel`을 사용합니다. `face_areas`에 A에서 B 순서로 `cells`보다 한 개 더 많은 값을 지정하고 `area`는 생략합니다. 유로 형상은 고정됩니다. 연결된 저장조의 유량은 별도 니들로 조절할 수 있습니다.

준일차원 근사는 완만한 단면 변화와 고정 벽을 가정합니다. 두 상의 속도, 압력, 온도는 같습니다. 유속 계산에는 국소 동결 음속을 사용하며 시간 간격은 물질의 음속 상한과 최대 단면적으로 제한합니다. 정지 상태에서 압력과 벽면력이 균형을 이룹니다. 마찰에는 평균 면적과 체적 가중치를 적용합니다. 일차 수송은 파면을 확산시키므로 시간 간격과 격자를 세분화해 확인하세요.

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

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.ko.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## 물성 근거

n-헵탄 예제는 일정한 비열과 포화 기준점을 사용합니다. 다른 온도의 증기압과 열량 측정값으로 근사를 확인합니다. 밀도, 체적 탄성률, 발열량, 형상과 완화 시간은 연구용 가정입니다. 온도 한계는 계산 범위를 나타내며 물성의 정확도를 보장하지 않습니다.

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

## 실행과 관측

`relaxing-fuel-nozzle`을 실행하고 내부 셀에서 초 단위의 `mean_residence_time`을 확인합니다. 초기 연료는 0부터, 유입 연료는 하위 시간 단계의 중간부터 시간을 잽니다. 순 질량 유속으로 계산한 질량 가중 평균이며 개별 액적은 추적하지 않습니다.

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> 상간 미끄럼, 분무, 이동 목과 임계 유량 예측은 검증되지 않았습니다. 매개변수는 `unverified`입니다.

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.ko.md) · [`power.asset.v42`](ASSET_FORMAT.ko.md) · [`VALIDATION`](VALIDATION.ko.md)
