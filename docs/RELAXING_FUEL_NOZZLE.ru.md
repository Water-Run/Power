# Время пребывания топлива в сопле переменного сечения

[English](RELAXING_FUEL_NOZZLE.md) · [简体中文](RELAXING_FUEL_NOZZLE.zh-CN.md) · [Français](RELAXING_FUEL_NOZZLE.fr.md) · **Русский** · [日本語](RELAXING_FUEL_NOZZLE.ja.md) · [한국어](RELAXING_FUEL_NOZZLE.ko.md) · [Deutsch](RELAXING_FUEL_NOZZLE.de.md) · [Español](RELAXING_FUEL_NOZZLE.es.md) · [Italiano](RELAXING_FUEL_NOZZLE.it.md) · [Português](RELAXING_FUEL_NOZZLE.pt-BR.md)

Через неподвижное сопло топливо течёт в обоих направлениях. Каждая ячейка хранит массу пара и среднее время после входа топлива с любой стороны.

## Геометрия и время пребывания

Для резервуаров и ячеек `relaxing_fuel_nozzle` используйте `relaxing_fuel`. В `face_areas` укажите на одно значение больше, чем в `cells`, в порядке от A к B. Опустите `area`. Форма канала фиксирована. Отдельная игла может дозировать поток подключённого резервуара.

Квазиодномерная модель предполагает плавное изменение сечения, неподвижную стенку и общие скорость, давление и температуру фаз. Потоки используют местные скорости волн при неизменном составе. Шаг ограничен верхней оценкой скорости звука и наибольшей площадью. В покое давление уравновешивает силы стенки. Для трения используются средняя площадь и объёмные веса. Перенос первого порядка размывает фронты. Проверяйте сгущение сетки и уменьшение шага.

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

[Quasi-1D Euler](https://www.sciencedirect.com/science/article/pii/S0377042702006970) · [Rusanov · `relaxing_fuel`](RELAXING_FUEL.ru.md) · [Downar-Zapolski et al., 1996](https://www.sciencedirect.com/science/article/pii/030193229500078X)

## Данные о веществе

В примере с н-гептаном заданы постоянные теплоёмкости и опорная точка насыщения. При других температурах модель сравнивается с данными о давлении пара и теплоте испарения. Плотность, модуль объёмной упругости, теплота сгорания, геометрия и время релаксации остаются допущениями. Пределы температур задают область расчёта без гарантии точности свойств.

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

## Запуск и наблюдение

Запустите `relaxing-fuel-nozzle` и считайте `mean_residence_time` в секундах во внутренних ячейках. Начальный запас отсчитывает время с нуля. Входящее топливо начинает отсчёт в середине подшага. Среднее взвешено по массе и использует результирующий поток без отслеживания отдельных капель.

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/relaxing-fuel-nozzle.power.json --output artifacts/reports/relaxing-fuel-nozzle.json
```

> [!NOTE]
> Скольжение фаз, распыление, подвижное горло и прогноз критического расхода не проверены. Статус параметров — `unverified`.

[`relaxing-fuel-nozzle`](../assets/labs/relaxing-fuel-nozzle.power.json) · [MCP](AGENT_API.ru.md) · [`power.asset.v42`](ASSET_FORMAT.ru.md) · [`VALIDATION`](VALIDATION.ru.md)
