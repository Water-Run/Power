# Релаксационные топливные насосы и дозирование с замороженной фазой

[English](RELAXING_FUEL_BOUNDARIES.md) · [简体中文](RELAXING_FUEL_BOUNDARIES.zh-CN.md) · [Français](RELAXING_FUEL_BOUNDARIES.fr.md) · **Русский** · [日本語](RELAXING_FUEL_BOUNDARIES.ja.md) · [한국어](RELAXING_FUEL_BOUNDARIES.ko.md) · [Deutsch](RELAXING_FUEL_BOUNDARIES.de.md) · [Español](RELAXING_FUEL_BOUNDARIES.es.md) · [Italiano](RELAXING_FUEL_BOUNDARIES.it.md) · [Português](RELAXING_FUEL_BOUNDARIES.pt-BR.md)

## Физическая модель

`compressible_fuel_chamber` может задавать объём резервуара `relaxing_fuel`. Обратимая работа вала сохраняет массовую долю пара; химическая релаксация служит отдельным энергосохраняющим источником. `compressible_fuel_nozzle` соединяет два релаксирующих резервуара при `phase_mode` равном `frozen`, перенося общую массу, массу пара и энтальпию торможения. Физическая игла с катушкой, пружиной и упором регулирует открытие.

[NASA: isentropic ideal-gas relations](https://www.grc.nasa.gov/www/k-12/airplane/isentrop.html) · [Lund: two-phase relaxation hierarchy](https://www.sintef.no/globalassets/project/co2-dynamics/publications/lund_two-phase_relaxation_hierarchy.pdf)

## Сопряжение и численный метод

Энтропийное соотношение при фиксированной доле задаёт давление и температуру после изменения объёма. Работа включает холодную энергию сжатия жидкости и устойчивые приращения для малых перемещений. Та же дискретная работа определяет момент вала. Каждый глобальный интервал однократно применяет источник каждого узла вокруг консервативного переноса по каналу и замороженному соплу. Интервалы ограничены CFL и долей 0.02 меньшего запаса на портах; допускается не более 4096. Работа и источник разделены. Связанный перенос остаётся первого порядка и требует временного сгущения.

```text
x = vapor_mass / total_mass
cp_x = (1-x) c_liquid + x (c_vapor+R)
cv_x = (1-x) c_liquid + x c_vapor
alpha = x R/cp_x
T/T0 = (p/p0)^alpha                         (fixed quality and entropy)
v(p) = (1-x)/(rho0 (1+p/K)) + x R T/p
work_on_fluid = mass [cv_x T0 expm1(alpha ln(p/p0)) + (1-x) delta_u_cold]
fluid_torque = -work_on_fluid/delta_angle   (nonzero angular increment)
delta_vapor_mass_volume_work = 0
delta_vapor_mass_nozzle = transferred_total_mass * source_vapor_quality
donor_delta_energy = -transferred_total_mass * stagnation_enthalpy
receiver_delta_energy = -donor_delta_energy - wall_fraction * jet_kinetic_energy
dx/dt_phase_source = (x_equilibrium(rho,u)-x)/tau
```

## Использование, доказательства и ограничения

Запустите `relaxing-fuel-chamber` или `relaxing-pump-needle`. Наблюдаются объём и работа, фактическая и равновесная доли, фазовая энтропия, `total_vapor_delivered`, запасы портов и глобальная невязка пара. Проверки сравнивают чистофазные адиабаты, независимую квадратуру давления при фиксированной доле, бесконечно малую работу, обратимый цикл и независимое ODE вала с идеальным паром. Отдельно проверяются сгущение связанной релаксации, время источника общих резервуаров, полные балансы, отмена, откат, ветвление, выделения памяти, переносимое воспроизведение и реальный MCP. Числа приведены в доказательствах валидации.

Параметры остаются `unverified`. Оба порта должны иметь одинаковые домен и материал; равновесный проход для релаксирующих портов запрещён. Конечная релаксация в резервуарах не разрешает химию или время пребывания внутри сопла нулевого объёма. Нет скольжения фаз, отрицательного натяжения жидкости, барьера зародышеобразования, распыла, несущего газа или горящего приёмника. Подвижные резервуары перемешаны с нулевой средней скоростью; внутренние ячейки жёсткие и имеют одного владельца. Нужен разреженный идеальный пар вдали от критической области, заявленные положительные давления и температуры, положительная скрытая энтальпия и различные объёмы сосуществования. Начальная доля пара задаётся явно как исследовательская. Численное совпадение не доказывает измеренную калибровку или приёмку Unity.

[Время пребывания топлива в сопле переменного сечения](RELAXING_FUEL_NOZZLE.ru.md)

[VALIDATION.ru.md](VALIDATION.ru.md)
