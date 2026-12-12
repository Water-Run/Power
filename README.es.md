# Power!

<img src="assets/branding/power-logo.png" alt="Logotipo de Power!" width="360">

[English](README.md) · [简体中文](README.zh-CN.md) · [Français](README.fr.md) · [Русский](README.ru.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · **Español** · [Italiano](README.it.md) · [Português](README.pt-BR.md)

Power! es un proyecto de modelado y experimentación de grupos motopropulsores: un núcleo físico en C# multiplataforma, un estudio de Unity 3D e interfaces MCP orientadas a agentes. Los modelos, los solvers, los experimentos y la presentación son preocupaciones separadas, de modo que los agentes pueden construir modelos, ejecutar y bifurcar experimentos e inspeccionar la evidencia física mediante contratos explícitos.

El repositorio público es [Water-Run/Power](https://github.com/Water-Run/Power).

## Cómo encaja todo

```mermaid
flowchart LR
    model["Documentos de modelo (JSON, unidades explícitas, límites de KPI)"]
    subgraph core["Power.Core — un único núcleo físico compilado"]
        solvers["Solvers acoplados: motor · combustible · transmisión · hidráulica · eléctrica · control"]
        invariants["Modelos inmutables · tiempo entero acotado · balance de energía · repetición · reversión"]
    end
    cli["Power.Cli — experimentos sin interfaz"]
    mcp["Power.Mcp — 12 herramientas MCP por stdio"]
    assets["Power.Assets — .powerasset v42"]
    unity["Estudio Unity 6.6 — laboratorios 3D"]

    model --> core
    core --> cli
    core --> mcp
    core --> assets
    assets --> unity
```

El mismo modelo compilado alimenta cada punto de entrada: la CLI, el MCP y el estudio de Unity importan los mismos documentos y repiten la misma evidencia.

## Tecnología

| Capa | Versión y responsabilidad |
|---|---|
| Unity 3D | **Unity 6.6 / 6000.6.0f1**, estudio de escritorio |
| Renderizado, entrada, UI | **URP 17.6.0**, **Input System 1.20.0**, UI Toolkit |
| Herramientas C# | **.NET 10 SDK 10.0.400 / C# 14**, núcleo, CLI, servicios de agente, herramientas de build |
| Ensamblados para Unity | **.NET Standard 2.1**, compilados desde las mismas fuentes del núcleo y los assets |
| Transporte de agente | **MCP C# SDK 2.2.0** oficial, stdio, archivos de bloqueo de dependencias confirmados |
| Prototipos nativos | **Zig 0.15.2**, biblioteca de investigación separada con el ABI binario preservado |

Fuentes: [notas de la versión de Unity](https://unity.com/releases/editor/whats-new/6000.6.0f1), [descargas de .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), [MCP SDK](https://www.nuget.org/packages/ModelContextProtocol/2.2.0).

El compilador propio de Unity admite C# 9 con .NET Standard 2.1 como perfil de API. El SDK de .NET externo compila C# moderno en ensamblados compatibles con Unity, y los scripts dentro de `Unity/Assets` usan sintaxis C# 9. Un Player de Unity no necesita una instalación aparte de .NET 10. Consulta el [soporte de compiladores de Unity](https://docs.unity3d.com/6000.6/Documentation/Manual/csharp-compiler.html) y la [documentación de compatibilidad de API](https://docs.unity3d.com/6000.6/Documentation/Manual/dotnet-profile-support.html).

## Compilar y verificar

Instala el SDK de .NET fijado, luego instala Zig y ejecuta desde la raíz del repositorio en Windows, macOS o Linux:

```sh
dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- install-zig
dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

`verify` compila la solución en serie, exporta los assets de modelos de Unity, ejecuta las comprobaciones del núcleo y del agente, ejercita un proceso real de servidor MCP y verifica el runtime de Zig, los hosts de bibliotecas compartidas, el ABI de P/Invoke de C# y la base numérica original. Los informes quedan en `artifacts/reports`.

> [!TIP]
> Un SDK fijado instalado en `.cache/dotnet/dotnet` también sirve; Git no rastrea las cachés.

> [!IMPORTANT]
> La auditoría de fuentes rechaza archivos de implementación y cabeceras C/C++, además de código fuente, bytecode y paquetes Lua. Mantén el repositorio libre de ellos.

La verificación en serie pasa en Windows; ejecuciones anteriores también dejaron evidencia en Linux y macOS. El alcance de cada ejecución está en [docs/VALIDATION.es.md](docs/VALIDATION.es.md). La validación de Unity Editor, Play Mode, renderizado e IL2CPP sigue pendiente — ver [Verificación de Unity](#verificación-de-unity).

Ejecutar un experimento directamente:

```sh
dotnet run --project src/Power.Cli -c Release -- assets/labs/electrothermal.power.json --output artifacts/reports/electrothermal.json
```

Los códigos de salida de la CLI son `0` para un experimento aprobado, `2` para KPIs o comprobaciones de repetición fallidas, y `1` para entrada inválida o errores de ejecución.

Los documentos de modelo especifican unidades, ticks fijos de nanosegundos, eventos de entrada y límites de KPI. Los informes incluyen hashes de fuentes, huellas de modelo, información del runtime, fidelidad, canales, evidencia de repetición y residuos de energía.

## Estudio de Unity

1. Ejecuta `dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- build`. Esto crea los ensamblados Core y Assets en `Unity/Assets/Plugins` y archivos `.powerasset` de ejemplo en `Unity/Assets/Generated/Resources`.
2. Añade el directorio `Unity` del repositorio a Unity Hub y selecciona **6000.6.0f1**.
3. Deja que la resolución de paquetes y la importación de scripts terminen — la primera preparación genera los assets URP y los materiales.
4. Abre `Assets/Scenes/PowerLab.unity`, o elige **Power > Open laboratory**, y entra en Play Mode.

La escena construye rotores, nodos térmicos, conexiones y controles de entrada a partir del modelo importado. Admite pausa, reinicio y experimentos guardados cuyos eventos se aplican en ticks de simulación exactos. El experimento electrotérmico por defecto ejecuta una secuencia de diez segundos de frenado y recuperación; `ThermalNetwork.powerasset` es un experimento de intercambio térmico sin entradas externas. Usa **Open in Studio** en el Inspector de un asset de modelo para seleccionarlo.

`SealedCylinder.powerasset` añade un experimento de compresión/expansión con un pistón móvil esquemático; sus canales de estado de gas, par de cigüeñal y energía usan la misma semántica de modelo que la CLI y el MCP. Consulta la [documentación del cilindro](docs/SEALED_CYLINDER.es.md).

Exportar otro modelo tras compilar:

```sh
dotnet src/Power.Cli/bin/Release/net10.0/Power.Cli.dll export assets/labs/electrothermal.power.json --name "My laboratory" --output Unity/Assets/Models/MyLaboratory.powerasset
```

El importador comprueba la integridad, recompila el modelo y verifica su huella — consulta el [formato de asset](docs/ASSET_FORMAT.es.md). Arrastra para orbitar y desplázate para hacer zoom. Cada `FixedUpdate` avanza como máximo 2 000 ticks completos: 20 ms para el modelo por defecto, 14 ms para el modelo térmico de 7 ms. La física no lee el `deltaTime` del render, así que los modelos con ticks muy finos no garantizan mantener el tiempo real.

Elija una salida en **A** y, si lo desea, otra con la misma unidad en **B**. Al cambiar de canal se vuelven a trazar las últimas 500 muestras de pantalla según el tiempo simulado. Si un experimento guardado cabe en una actualización, la reproducción avanza un intervalo de muestreo por actualización.

## Verificación de Unity

Las comprobaciones de Unity Editor y Play Mode son un punto de entrada separado. Configura `POWER_UNITY_EDITOR` con el ejecutable del editor y ejecuta:

```sh
dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- unity-test
```

> [!WARNING]
> Esta es la única vía que cuenta como evidencia real de Editor/Play Mode. Unity no se ha ejercitado en el entorno de desarrollo actual, y aún no hay una build de Player validada.

## Interfaz de agente

Tras compilar, lanza el servidor como proceso MCP stdio de un cliente:

```sh
dotnet /absolute/path/to/Power/src/Power.Mcp/bin/Release/net10.0/Power.Mcp.dll
```

El servicio expone doce herramientas con esquemas de entrada y salida:

| Herramienta | Qué hace |
|---|---|
| `get_capabilities` | Descubrir modelos, límites y convenciones de tiempo y revisión. Empieza aquí. |
| `get_model_schema` | JSON Schema 2020-12 para `power.model.v1` |
| `get_example_model` | Obtener un modelo sintético editable y su experimento (68 ejemplos) |
| `validate_model` | Validar un modelo sin ejecutarlo; diagnóstico de reparación estructurado |
| `run_experiment` | Ejecución sin interfaz y acotada, con repetición por lotes, KPIs y procedencia |
| `export_model_asset` | Exportar un `.powerasset` portátil |
| `create_session` | Crear una simulación independiente; devuelve id de sesión y revisión |
| `read_snapshot` | Leer tiempo, revisión, hash de estado y salidas elegidas |
| `set_inputs` | Cambiar entradas de forma atómica en el instante de simulación actual |
| `step_session` | Avanzar un número entero exacto de ticks |
| `fork_session` | Bifurcar desde un estado exacto para experimentos contrafactuales |
| `close_session` | Liberar una sesión y su estado |

La salida del protocolo usa stdout; los registros usan stderr. Los agentes operan el núcleo sin interfaz, sin conducir la UI de Unity ni llamar a un proveedor de modelos dentro del bucle físico.

La [API de agente](docs/AGENT_API.es.md) documenta la configuración del cliente y las secuencias de operación. El núcleo ofrece `TryCompile`, canales descubribles, `Fork`, cancelación y reversión atómica; el espacio de trabajo MCP añade comprobaciones de revisión e informes compactos.

## Modelos y laboratorios

Los modelos C# ejecutables cubren hoy inercia rotacional, ejes elásticos con relaciones positivas o negativas, motores CC RL, fuentes de par, capacidades térmicas, redes de conducción de calor, cilindros adiabáticos cerrados y cámaras de gas abiertas con acoplamiento presión-trabajo por biela-manivela, perfiles de válvula a 360/720 grados temporizados por cigüeñal y combustión premmezclada prescrita con transporte de combustible/aire/productos. La [física de intercambio de gas](docs/GAS_EXCHANGE.es.md) validada — gas ideal, volumen finito rastreado por masa y energía interna independientes, y una tobera compresible con flujo bloqueado y subcrítico — alimenta redes de gas de volumen fijo y variable. Embragues con capacidades estática/deslizante, restricciones ideales de engranajes y planetarios, convertidores de par mapeados y una red hidráulica con válvulas explícitas, flexibilidad y bomba accionada por cigüeñal se unen a la misma resolución acoplada. Fugas de presión explícitas y arrastre viscoso modelan las pérdidas de bomba; un motor CC puede alimentar la bomba a través del mismo sistema eléctrico y térmico. Un regulador de presión muestreado ajusta el voltaje del motor o el ciclo de trabajo desde la presión hidráulica medida. Carga finita, resistencia y polarización de batería y cargas de accesorios conmutadas alimentan el mismo balance de energía.

Raíles de combustible líquido finitos y flexibles suministran ahora combustible dosificado por ciclo a películas. Una pared finita paga el calor de evaporación, y solo el vapor queda disponible para la combustión prescrita. Un solenoide dependiente de la posición y un controlador de dosis muestreado pueden mover una aguja real, incluidos el retardo de cierre y el rebote en el asiento. Una repetición acotada de la planta puede planificar la retirada de voltaje anticipada para seguir la dosis. Consulta el [accionamiento de aguja](docs/NEEDLE_ACTUATION.es.md), la [inyección líquida](docs/LIQUID_FUEL_INJECTION.es.md) y el [contrato de película](docs/FUEL_FILM.es.md).

Un grafo de investigación de doble embrague de siete marchas añade ejes de entrada impares/pares, marcha atrás, tres ramas de salida y calor explícito de sincronización y cambio. Usa los mismos primitivos de engranaje/embrague; una máquina de estados muestreada puede poseer selectores y la entrega escalonada de tracción, confirmando el bloqueo real y exponiendo fallos. Consulta la [transmisión](docs/DUAL_CLUTCH_TRANSMISSION.es.md) y los contratos de [control](docs/DCT_CONTROL.es.md).

Un grafo de investigación Ravigneaux de cuatro rangos añade caminos planetarios compuestos y un experimento de convertidor/bloqueo. Una opción resuelta incluye giro interno de los satélites e inercia orbital. La actuación por pistón hidráulico alimenta los cinco elementos de rango y el bloqueo del convertidor. Consulta el [contrato físico](docs/RAVIGNEAUX_TRANSMISSION.es.md).

> [!NOTE]
> Todos los parámetros de ejemplo son `unverified`: valores de investigación, no mediciones calibradas.

Los laboratorios siguientes comparten definiciones entre las importaciones JSON, CLI, MCP y Studio. Las exportaciones usan `power.asset.v42`, con lectores para assets anteriores conservados.

La bomba del dominio de combustible alimenta ahora una aguja física y descarga con calidad congelada en un receptor encendido con volumen líquido finito. Los inventarios completos incluyen cambio de fase, trabajo de desplazamiento, energía cinética e impulso sobre pared inmóvil. [Descarga de combustible con calidad congelada y receptores finitos](docs/FUEL_DISCHARGE.es.md) [Bomba de combustible con cambio de fase impulsada por eje](docs/FUEL_CHAMBER_PUMP.es.md)

Un `fuel_inertial_pipe` conecta dos nodos finitos de combustible y una pared térmica finita. La línea horizontal rígida posee masa líquida, energía calórica y cinética propias, además de los recipientes. Densidad constante y temperatura variable perfectamente mezclada. Puertos y línea deben permanecer líquidos; los enlaces cuasiestáticos conservan su modelo bifásico separado. [Cantidad de movimiento en una línea finita de combustible líquido](docs/FUEL_INERTIAL_PIPE.es.md)

Un `equilibrium_fuel_duct` transporta masa, cantidad de movimiento y energía total por celdas explícitas `compressible_fuel`. El líquido es compresible y el vapor ideal; ambas fases comparten presión, temperatura y velocidad. El equilibrio local permite condensación y vaporización súbita. Dos depósitos finitos estacionarios y una pared térmica finita cierran los balances. [Conductos de combustible compresible en equilibrio](docs/EQUILIBRIUM_FUEL_DUCT.es.md)

Una `compressible_fuel_chamber` conecta un eje a un depósito finito `compressible_fuel`. Su movimiento cambia el volumen; el mismo trabajo de presión cambia energía del fluido y par del eje. El depósito puede alimentar o recibir un `equilibrium_fuel_duct`, con vaporización súbita y condensación en equilibrio. [Cámaras de combustible compresible accionadas por eje](docs/COMPRESSIBLE_FUEL_CHAMBER.es.md)

Una `compressible_fuel_nozzle` transporta flujo unidireccional entre depósitos finitos `compressible_fuel`, incluidas cámaras accionadas por eje. Compresión líquida y vapor ideal comparten el material. Declare `phase_mode` como `frozen`: la calidad másica permanece fija durante el tránsito y los depósitos se reequilibran. [Toberas de combustible compresible de calidad congelada](docs/COMPRESSIBLE_FUEL_NOZZLE.es.md)

Defina `phase_mode` de `compressible_fuel_nozzle` como `equilibrium` para equilibrio homogéneo instantáneo durante el tránsito. Líquido y vapor comparten presión, temperatura y velocidad; la calidad cambia sobre la isentrópica. Tobera y depósitos finitos usan el mismo potencial líquido compresible y referencia de vapor ideal. `frozen` sigue siendo una hipótesis independiente admitida. [Tránsito de combustible en equilibrio por toberas](docs/EQUILIBRIUM_FUEL_NOZZLE.es.md)

Un nodo `relaxing_fuel` tiene una fracción másica de vapor independiente. Líquido y vapor comparten presión, temperatura y velocidad, pero el equilibrio químico requiere un tiempo finito declarado. Un `relaxing_fuel_duct` transporta masa, cantidad de movimiento, energía total y masa de vapor por celdas explícitas. La residencia depende de su geometría y velocidad real. [Relajación de fase del combustible a velocidad finita](docs/RELAXING_FUEL.es.md)

Un `compressible_fuel_chamber` puede controlar el volumen de un depósito `relaxing_fuel`. El trabajo reversible del eje mantiene fija la fracción de vapor; la relajación química es una fuente separada que conserva energía. Un `compressible_fuel_nozzle` conecta dos depósitos relajantes con `phase_mode` en `frozen`, transportando masa total, vapor y entalpía de remanso. Una aguja física con bobina, muelle y tope puede dosificar la apertura. [Bombas de combustible con relajación y dosificación congelada](docs/RELAXING_FUEL_BOUNDARIES.es.md)

La tobera fija admite flujo en ambos sentidos. Cada celda registra la masa de vapor y el tiempo medio desde la entrada del combustible por cualquiera de los extremos. [Tiempo de residencia del combustible en una tobera de sección variable](docs/RELAXING_FUEL_NOZZLE.es.md)

<details>
<summary>Laboratorios disponibles (69)</summary>

| Nombre de ejemplo (`get_example_model`) | Laboratorio | Qué ejercita |
|---|---|---|
| `electrothermal` | `assets/labs/electrothermal.power.json` | secuencia por defecto de frenado/recuperación |
| solo CLI | `assets/labs/thermal-network.power.json` | intercambio térmico sin entradas externas |
| `sealed-cylinder` | `assets/labs/sealed-cylinder.power.json` | compresión y expansión adiabáticas cerradas |
| `gas-network` | `assets/labs/gas-network.power.json` | cámaras de volumen fijo, toberas, enlaces térmicos de pared |
| `moving-cylinder` | `assets/labs/moving-cylinder.power.json` | arranque remolcado con volumen dependiente del cigüeñal |
| `crank-timed-cylinder` | `assets/labs/crank-timed-cylinder.power.json` | perfiles de admisión/escape de 720° a velocidad cambiante |
| `fired-cylinder` | `assets/labs/fired-cylinder.power.json` | quemado premmezclado con transporte de combustible/aire/productos |
| `fired-clutch` | `assets/labs/fired-clutch.power.json` | embrague en seco: acoplamiento, liberación, reacoplamiento |
| `fired-planetary` | `assets/labs/fired-planetary.power.json` | tren planetario y cambios con freno de corona |
| `fired-converter` | `assets/labs/fired-converter.power.json` | mapas de convertidor y bloqueo programado |
| `fired-hydraulic` | `assets/labs/fired-hydraulic.power.json` | presión por válvula para embragues de cambio/bloqueo |
| `fired-pump` | `assets/labs/fired-pump.power.json` | bomba por cigüeñal, línea flexible, válvula de alivio |
| `fired-pump-losses` | `assets/labs/fired-pump-losses.power.json` | fugas de bomba, arrastre de eje y calor |
| `electric-pump` | `assets/labs/electric-pump.power.json` | alimentación por motor CC y embrague de presión accionado por válvula |
| `pressure-regulated-pump` | `assets/labs/pressure-regulated-pump.power.json` | realimentación de presión muestreada, voltaje de motor acotado y recuperación de perturbaciones |
| `battery-regulated-pump` | `assets/labs/battery-regulated-pump.power.json` | caída de voltaje de batería, cargas de accesorios y presión regulada por ciclo de trabajo |
| `piston-actuated-clutch` | `assets/labs/piston-actuated-clutch.power.json` | carrera libre del pistón, contacto de pastilla, captura/liberación del embrague y trabajo de fluido conservativo |
| `spool-regulated-pump` | `assets/labs/spool-regulated-pump.power.json` | realimentación mecánica de presión, derivación dosificada y captura de embrague de presión |
| `gas-accumulator-pump` | `assets/labs/gas-accumulator-pump.power.json` | almacenamiento de gas finito, movimiento del separador hidráulico y recuperación de energía transitoria |
| `metered-fired-cylinder` | `assets/labs/metered-fired-cylinder.power.json` | raíl de combustible finito, dosis por ciclo y quemado premmezclado separado |
| `film-fired-cylinder` | `assets/labs/film-fired-cylinder.power.json` | inventario líquido finito, evaporación pagada por la pared y quemado solo de vapor |
| `liquid-injected-cylinder` | `assets/labs/liquid-injected-cylinder.power.json` | raíl líquido finito, inyección por ciclo, reposición de película y evaporación separada |
| `needle-actuated-cylinder` | `assets/labs/needle-actuated-cylinder.power.json` | dinámica solenoide/aguja, realimentación de dosis muestreada y exceso de caudal observable |
| `closure-compensated-cylinder` | `assets/labs/closure-compensated-cylinder.power.json` | repetición de cierre acotada y planificación de corte en ticks físicos |
| `dual-clutch-transmission` | `assets/labs/dual-clutch-transmission.power.json` | arranque, preselección, siete caminos adelante y entregas subiendo/bajando |
| `fired-dual-clutch` | `assets/labs/fired-dual-clutch.power.json` | motor encendido con el camino de potencia DCT de investigación completo |
| `controlled-dual-clutch` | `assets/labs/controlled-dual-clutch.power.json` | sincronización muestreada, entrega escalonada y confirmación real de marcha |
| `hydraulic-ravigneaux-transmission` | `assets/labs/hydraulic-ravigneaux-transmission.power.json` | actuación dinámica por pistón alimentada por bomba de cinco elementos de rango |
| `fired-hydraulic-ravigneaux` | `assets/labs/fired-hydraulic-ravigneaux.power.json` | tren convertidor encendido con seis actuadores hidráulicos |
| `resolved-ravigneaux-transmission` | `assets/labs/resolved-ravigneaux-transmission.power.json` | inercia de giro/órbita de satélites con cuatro restricciones de engrane reales |
| `fired-resolved-ravigneaux-converter` | `assets/labs/fired-resolved-ravigneaux-converter.power.json` | tren convertidor encendido con movimiento planetario resuelto |
| `ravigneaux-transmission` | `assets/labs/ravigneaux-transmission.power.json` | entregas planetarias compuestas de cuatro rangos subiendo/bajando |
| `fired-ravigneaux-converter` | `assets/labs/fired-ravigneaux-converter.power.json` | motor encendido, convertidor/bloqueo y transmisión compuesta |
| `controlled-fired-dual-clutch` | `assets/labs/controlled-fired-dual-clutch.power.json` | motor encendido con control DCT muestreado y evidencia completa |
| `controlled-hydraulic-ravigneaux` | `assets/labs/controlled-hydraulic-ravigneaux.power.json` | control de presión muestreado y confirmación de marcha/bloqueo real |
| `controlled-fired-hydraulic-ravigneaux` | `assets/labs/controlled-fired-hydraulic-ravigneaux.power.json` | motor encendido con cambios AT hidráulicos por realimentación |
| `pump-fed-liquid-cylinder` | `assets/labs/pump-fed-liquid-cylinder.power.json` | relleno de riel por eje, mezcla calórica y balances completos |
| `pump-fed-needle-cylinder` | `assets/labs/pump-fed-needle-cylinder.power.json` | riel con bomba, aguja física y control de dosis |
| `finite-tank-liquid-cylinder` | `assets/labs/finite-tank-liquid-cylinder.power.json` | agotamiento del tanque finito, bombeo seco y transferencia interna |
| `finite-tank-needle-cylinder` | `assets/labs/finite-tank-needle-cylinder.power.json` | suministro finito con aguja física y evaporación |
| `equilibrium-tank-supply` | `assets/labs/equilibrium-tank-supply.power.json` | inversión de bomba, fases a densidad finita, fuente caliente y venteo de combustible |
| `equilibrium-tank-fired-cylinder` | `assets/labs/equilibrium-tank-fired-cylinder.power.json` | motor con equilibrio de tanque finito y toma líquida conservativa |
| `equilibrium-fuel-cell` | `assets/labs/equilibrium-fuel-cell.power.json` | condensación con pared finita, evaporación por venteo y balances de fase |
| `equilibrium-injected-cylinder` | `assets/labs/equilibrium-injected-cylinder.power.json` | suministro en equilibrio, combustión de vapor y márgenes de entrada/riel |
| `vented-tank-liquid-cylinder` | `assets/labs/vented-tank-liquid-cylinder.power.json` | espacio gaseoso finito, trabajo interno y venteo controlado |
| `vented-tank-needle-cylinder` | `assets/labs/vented-tank-needle-cylinder.power.json` | espacio gaseoso/venteo con dinámica física de aguja |
| `recirculating-liquid-cylinder` | `assets/labs/recirculating-liquid-cylinder.power.json` | retorno de alivio, mezcla simultánea tanque/riel y calor de pérdidas |
| `recirculating-needle-cylinder` | `assets/labs/recirculating-needle-cylinder.power.json` | combustible recirculado con aguja física y reproducción completa |
| `equilibrium-fuel-network` | `assets/labs/equilibrium-fuel-network.power.json` | descarga líquida a coexistencia, eventos de válvula y calor de pared finita |
| `electrothermal-fuel-network` | `assets/labs/electrothermal-fuel-network.power.json` | transporte inverso de mezcla y calor compartido con un laboratorio electromecánico |
| `equilibrium-fuel-pump` | `assets/labs/equilibrium-fuel-pump.power.json` | entrada insuficiente, formación de vapor y entrega por eje libre |
| `electric-equilibrium-fuel-pump` | `assets/labs/electric-equilibrium-fuel-pump.power.json` | motor CC, llenado líquido alimentado y calor finito de pared del motor |
| `finite-volume-fuel-discharge` | `assets/labs/finite-volume-fuel-discharge.power.json` | Descarga de combustible con calidad congelada y receptores finitos |
| `pump-fed-finite-volume-cylinder` | `assets/labs/pump-fed-finite-volume-cylinder.power.json` | Estrangulamiento de calidad congelada, desplazamiento finito y combustión con bomba/aguja físicas |
| `inertial-fuel-line` | `assets/labs/inertial-fuel-line.power.json` | Inventario líquido finito, caudal dinámico, mezcla térmica y trabajo conservativo |
| `inertial-pump-fed-cylinder` | `assets/labs/inertial-pump-fed-cylinder.power.json` | Inventario líquido finito, caudal dinámico, mezcla térmica y trabajo conservativo |
| `equilibrium-fuel-condensing-duct` | `assets/labs/equilibrium-fuel-condensing-duct.power.json` | Una alimentación líquida finita condensa el contenido húmedo del conducto |
| `equilibrium-fuel-flashing-duct` | `assets/labs/equilibrium-fuel-flashing-duct.power.json` | El líquido del conducto se vaporiza hacia depósitos bifásicos finitos |
| `compressible-fuel-chamber-duct` | `assets/labs/compressible-fuel-chamber-duct.power.json` | Trabajo de presión del eje acoplado al transporte compresible |
| `electric-compressible-fuel-duct` | `assets/labs/electric-compressible-fuel-duct.power.json` | Trabajo de presión del eje acoplado al transporte compresible |
| `compressible-fuel-nozzle` | `assets/labs/compressible-fuel-nozzle.power.json` | Bloqueo compresible congelado, descarga finita y aguja real |
| `compressible-pump-needle` | `assets/labs/compressible-pump-needle.power.json` | Bloqueo compresible congelado, descarga finita y aguja real |
| `equilibrium-flashing-nozzle` | `assets/labs/equilibrium-flashing-nozzle.power.json` | Vaporización en equilibrio, envolvente crítica global y aguja real |
| `equilibrium-pump-needle` | `assets/labs/equilibrium-pump-needle.power.json` | Vaporización en equilibrio, envolvente crítica global y aguja real |
| `relaxing-fuel-evaporation` | `assets/labs/relaxing-fuel-evaporation.power.json` | Fracción de vapor independiente, fase a velocidad finita y transporte conservativo |
| `relaxing-fuel-duct` | `assets/labs/relaxing-fuel-duct.power.json` | Fracción de vapor independiente, fase a velocidad finita y transporte conservativo |
| `relaxing-fuel-chamber` | `assets/labs/relaxing-fuel-chamber.power.json` | Depósitos con relajación finita, trabajo reversible y dosificación conservativa de vapor congelado |
| `relaxing-pump-needle` | `assets/labs/relaxing-pump-needle.power.json` | Depósitos con relajación finita, trabajo reversible y dosificación conservativa de vapor congelado |
| `relaxing-fuel-nozzle` | `assets/labs/relaxing-fuel-nozzle.power.json` | Tiempo de residencia del combustible en una tobera de sección variable |

</details>

Listar todos los laboratorios en JSON:

```sh
dotnet src/Power.Cli/bin/Release/net10.0/Power.Cli.dll list-labs
```

Pide `get_example_model` con un `name`, o ejecuta uno directamente:

```sh
dotnet src/Power.Cli/bin/Release/net10.0/Power.Cli.dll assets/labs/<name>.power.json --output artifacts/reports/<name>.json
```

La compilación exporta un `.powerasset` correspondiente para cada laboratorio. La evidencia de repetición — límites de informe emparejados, totales de trabajo y calor, residuos de energía — está registrada en [docs/VALIDATION.es.md](docs/VALIDATION.es.md) y en los documentos de contrato por función del [índice de documentación](#documentación).

## Alcance y límites

Los grupos motopropulsores completos son el objetivo, no el estado actual. Pendiente:

- Comportamiento completo del motor: oleaje/forma hidrostática, transporte bifásico bomba/riel y cavitación, llenado/regulación de bomba medidos, magnetismo/electrónica/pulverización refinados, encendido, admisión/escape, pérdidas mecánicas y termoquímica más rica.
- Actuación DCT completa, topología AT y controles de transmisión (ECU/TCU).
- Mapas medidos de pérdidas y control de bomba, química de batería y BMS medidos, y dinámica medida de válvulas/acumuladores.
- Grupos motopropulsores calibrados.

Los prototipos nativos y pruebas anteriores están portados a Zig en [legacy/native](legacy/native/README.md) como biblioteca de investigación separada; su funcionalidad no se ha migrado toda a C#. Las fuentes C originales fueron sustituidas por puertos Zig, con hashes originales y procedencia Git en [legacy/native/migration-manifest.json](legacy/native/migration-manifest.json). La [frontera Zig nativa](docs/NATIVE_ZIG.es.md) conserva el ABI binario versionado sin añadir una dependencia nativa a la aplicación C#/Unity.

La investigación OEM para EA211 DJS + DQ200 y PSA EC5 + AT8 permanece en [assets/samples](assets/samples), con su evidencia y límites de calibración intactos. Las mediciones OEM que faltan siguen faltando.

## Documentación

| Área | Documentos |
|---|---|
| Proyecto | [Arquitectura](docs/ARCHITECTURE.es.md) · [Hoja de ruta](docs/ROADMAP.es.md) · [Estado de desarrollo](docs/DEVELOPMENT_STATUS.es.md) · [Registro de validación](docs/VALIDATION.es.md) · [Notas de reanudación del motor](docs/NEXT_ENGINE_STEP.es.md) |
| Interfaces | [API de agente](docs/AGENT_API.es.md) · [Formato de asset](docs/ASSET_FORMAT.es.md) · [Frontera Zig nativa](docs/NATIVE_ZIG.es.md) |
| Motor y gas | [Cilindro cerrado](docs/SEALED_CYLINDER.es.md) · [Red de gas](docs/GAS_NETWORK.es.md) · [Intercambio de gas](docs/GAS_EXCHANGE.es.md) · [Cilindro móvil](docs/MOVING_CYLINDER.es.md) · [Distribución](docs/VALVE_TIMING.es.md) · [Combustión premmezclada](docs/PREMIXED_COMBUSTION.es.md) |
| Combustible e inyección | [Dosificación de combustible](docs/FUEL_METERING.es.md) · [Película de combustible](docs/FUEL_FILM.es.md) · [Inyección líquida](docs/LIQUID_FUEL_INJECTION.es.md) · [Accionamiento de aguja](docs/NEEDLE_ACTUATION.es.md) · [Predicción de cierre](docs/CLOSURE_PREDICTION.es.md) · [Geometría del tanque y espacio gaseoso finito](docs/TANK_HEADSPACE.es.md) · [Equilibrio de fases del combustible y límites de suministro](docs/FUEL_PHASE_EQUILIBRIUM.es.md) · [Equilibrio del tanque con volumen líquido finito](docs/TANK_PHASE_EQUILIBRIUM.es.md) |
| Transmisión | [Red de embragues](docs/CLUTCH_NETWORK.es.md) · [Física de embrague](docs/CLUTCH_PHYSICS.es.md) · [Red de engranajes](docs/GEAR_NETWORK.es.md) · [Engranajes ideales](docs/IDEAL_GEARS.es.md) · [Convertidor](docs/CONVERTER_NETWORK.es.md) · [Transmisión de doble embrague](docs/DUAL_CLUTCH_TRANSMISSION.es.md) · [Control DCT](docs/DCT_CONTROL.es.md) · [Transmisión Ravigneaux](docs/RAVIGNEAUX_TRANSMISSION.es.md) · [Planetarios resueltos](docs/RESOLVED_PLANETS.es.md) |
| Hidráulica | [Red hidráulica](docs/HYDRAULIC_NETWORK.es.md) · [Bomba](docs/HYDRAULIC_PUMP.es.md) · [Pistón](docs/HYDRAULIC_PISTON.es.md) · [Corredera](docs/HYDRAULIC_SPOOL.es.md) · [Acumulador de gas](docs/GAS_PISTON.es.md) · [Actuación AT](docs/AT_HYDRAULIC_ACTUATION.es.md) |

Las traducciones de esta página están al lado como `README.<locale>.md`. Cada documento del [índice](docs/README.es.md) tiene las mismas nueve traducciones.

## Licencia

El material original de Power! está bajo **GPL-3.0-or-later con la excepción de enlazado de Unity**. Lee juntos [COPYING.NOTICE](COPYING.NOTICE), el [texto GPLv3](LICENSE) sin modificar y la [excepción](UNITY-LINKING-EXCEPTION.md); la versión inglesa es la autoritativa.

La excepción permite la combinación con Unity indicada manteniendo Power! y sus modificaciones bajo los requisitos GPL. Unity y otro software de terceros conservan sus propias licencias; la excepción no otorga derechos de sus autores — consulta los [avisos de terceros](THIRD_PARTY_NOTICES.md). Conserva los archivos de licencia, copyright y aviso aplicables al distribuir fuentes o binarios.
