# Estado de desarrollo

[English](DEVELOPMENT_STATUS.md) · [简体中文](DEVELOPMENT_STATUS.zh-CN.md) · [Français](DEVELOPMENT_STATUS.fr.md) · [Русский](DEVELOPMENT_STATUS.ru.md) · [日本語](DEVELOPMENT_STATUS.ja.md) · [한국어](DEVELOPMENT_STATUS.ko.md) · [Deutsch](DEVELOPMENT_STATUS.de.md) · **Español** · [Italiano](DEVELOPMENT_STATUS.it.md) · [Português](DEVELOPMENT_STATUS.pt-BR.md)

Power! tiene un núcleo de simulación gestionado, documentos de modelo y assets portátiles compartidos,
una CLI sin interfaz, un servicio de agente MCP y un estudio de Unity preparado. Los laboratorios
sintéticos ejercitan el comportamiento del motor, la transmisión, la hidráulica y la parte eléctrica.
Siguen inconclusos los grupos motopropulsores completos, el control coordinado de ECU/TCU, la calibración medida y una
aplicación de escritorio de Unity aceptada.

## Implementación actual

| Área | Implementado | Aceptación restante |
|---|---|---|
| Núcleo | Unidades explícitas e IDs estables; compilación inmutable; tiempo entero acotado; libros observables; repetición, cancelación, bifurcaciones independientes y reversión del lote entero | Evidencia de larga duración y del grupo motopropulsor completo |
| Motor | Cilindros cerrados y abiertos, trabajo de presión de biela-manivela, flujo de gas bidireccional, válvulas temporizadas por cigüeñal, calor de pared y combustión premmezclada prescrita | Admisión y escape detallados, encendido, pérdidas mecánicas, termoquímica más rica y comportamiento medido del motor |
| Combustible | Dosificación por ciclo, rieles flexibles con bomba, tanques finitos, retornos de alivio conservativos, evaporación de película, agujas físicas y predicción acotada de cierre; [Geometría del tanque y espacio gaseoso finito](TANK_HEADSPACE.es.md); [Equilibrio de fases del combustible y límites de suministro](FUEL_PHASE_EQUILIBRIUM.es.md); [Equilibrio del tanque con volumen líquido finito](TANK_PHASE_EQUILIBRIUM.es.md); [Bomba de combustible con cambio de fase impulsada por eje](FUEL_CHAMBER_PUMP.es.md); [Descarga de combustible con calidad congelada y receptores finitos](FUEL_DISCHARGE.es.md); [Conductos de combustible compresible en equilibrio](EQUILIBRIUM_FUEL_DUCT.es.md); [Cámaras de combustible compresible accionadas por eje](COMPRESSIBLE_FUEL_CHAMBER.es.md); [Toberas de combustible compresible de calidad congelada](COMPRESSIBLE_FUEL_NOZZLE.es.md); [Tránsito de combustible en equilibrio por toberas](EQUILIBRIUM_FUEL_NOZZLE.es.md); [Relajación de fase del combustible a velocidad finita](RELAXING_FUEL.es.md); [Bombas de combustible con relajación y dosificación congelada](RELAXING_FUEL_BOUNDARIES.es.md) · [Tiempo de residencia del combustible en una tobera de sección variable](RELAXING_FUEL_NOZZLE.es.md) | Contrastar el caudal y el tiempo de cambio de fase con mediciones en la tobera. Modelar el transporte de gotas y acoplarlo a una cámara de combustión compatible. |
| Transmisión | Embragues estáticos y deslizantes, actuación por contacto, engranajes y planetarios con signo, convertidor y bloqueo mapeados, y caminos DCT de siete marchas adelante y marcha atrás y Ravigneaux de cuatro adelante y marcha atrás, con giro de satélite e inercia orbital resueltos | Flexibilidad, pérdidas y reparto de carga del engrane, actuación DCT, control completo de presión y cambio de la AT y encaminamiento medido, cambios coordinados, pérdidas medidas y comportamiento de convertidor más rico |
| Hidráulica | Volúmenes flexibles, restricciones, bombas con fugas y arrastre explícitos, alivio, pistones dinámicos, correderas dosificadas y acumuladores de gas de energía finita | Mapas medidos de válvulas, acumuladores y bombas, fricción de juntas, cavitación e hidráulica completa de transmisión |
| Eléctrica | Motores RL, solenoides recíprocos de inductancia variable, batería de carga finita, polarización por resistencia y RC, conversión de ciclo de trabajo promediada y accesorios | Comportamiento químico y térmico medido, BMS, control de corriente e integración completa de la alimentación |
| Controles | PI de presión muestreado, dosis/cierre de aguja, relevo DCT escalonado y cambios AT por realimentación de presión con confirmación física de bloqueo | Coordinación de par de ECU/TCU, sensores, actuadores y tratamiento de fallos |
| Documentos y assets | 69 laboratorios JSON/CLI, 68 ejemplos MCP, asset v42 y lectores v1-v41 | Edición/guardado y colecciones de modelos calibrados |
| Agentes | Doce herramientas MCP definidas por esquema; evidencia compacta, comprobaciones de revisión y diagnósticos accionables | Flujos completos para el alcance físico y de control restante |
| Unity | Importación de modelos, reproducción en ticks exactos, componentes 3D esquemáticos, controles, reinicio y pruebas de ciclo de vida preparadas · Gráficas con selección de canales | Editor / Play / Player / IL2CPP · Edición y guardado de grafos |
| Archivo nativo | Prototipos de investigación en Zig 0.15.2, ABI conservado y procedencia original de las fuentes | Referencia histórica; la migración gestionada sigue separada de la funcionalidad completa |

El núcleo y Assets tienen como destino tanto `net10.0` como `netstandard2.1`; el núcleo no tiene dependencias de Unity,
de transporte, de proveedor de modelos ni de terceros. Los scripts de Unity Assets usan
C# 9. Unity carga los ensamblados Standard compilados por el SDK externo; no
compila fuente de .NET 10 ni de C# 14.

La tobera fija admite flujo en ambos sentidos. Cada celda registra la masa de vapor y el tiempo medio desde la entrada del combustible por cualquiera de los extremos. [Tiempo de residencia del combustible en una tobera de sección variable](RELAXING_FUEL_NOZZLE.es.md)

Ejecute `relaxing-fuel-nozzle` y consulte `mean_residence_time` en segundos en las celdas internas. El combustible inicial parte de cero. Para el entrante, el tiempo empieza a mitad del subpaso. La media ponderada por masa utiliza el flujo másico neto sin seguir gotas individuales.

[Referencia de cantidad de movimiento en la entrada líquida](LIQUID_COLUMN.es.md) · [Cantidad de movimiento en una línea finita de combustible líquido](FUEL_INERTIAL_PIPE.es.md)

## Evidencia y límites

El comando serie requerido `dotnet run --file tools/Build.cs -- verify` cubre ambos destinos de ensamblado, un proceso MCP real, todos los laboratorios, el archivo Zig y la ABI C#. Los recuentos, resultados y rutas de registros están en [VALIDATION.md](VALIDATION.md). Las comprobaciones Standard en .NET 10 no establecen aceptación del runtime Unity.

El suministro incluye [tanques finitos](LIQUID_FUEL_TANK.es.md) y [retornos de alivio rastreados](LIQUID_FUEL_RETURN.es.md), con balances de masa, energía calórica/química y trabajo de presión. El [controlador AT hidráulico](AT_CONTROL.es.md) regula la presión de actuadores y confirma marcha/bloqueo físicos. Referencias independientes y transacciones completas respaldan estos modelos de investigación; la coordinación ECU/TCU completa y el comportamiento medido de hardware siguen pendientes.

`POWER_UNITY_EDITOR` no está definido en el entorno actual. La importación Studio, la reproducción y las pruebas preparadas aún necesitan evidencia real de Editor/Play, renderizado y Player/IL2CPP.

Todos los parámetros siguen `unverified`. EA211 DJS + DQ200 y PSA EC5 + AT8 conservan límites completos y manifiestos de evidencia en [assets/samples](../assets/samples). Las mediciones OEM ausentes siguen ausentes. Se conservan las licencias y la procedencia histórica del código.

CLI `list-labs`, el descubrimiento de ejemplos MCP y la verificación serie comparten [un catálogo de laboratorios](../assets/labs/catalog.json). La verificación comprueba que cubra cada fuente de laboratorio.

## Datos de los vehículos

Ambas configuraciones son provisionales. La tabla cuenta las entradas de los dos inventarios de fuentes. Cada valor confirmado tiene un alcance definido. La calibración exige comprobar el vehículo donante, los mapas del motor y los datos de la transmisión.

| `source_manifest.toml` | `sources` | `confirmed_parameters` | `needs_verification` | `provisional_assumptions` |
|---|---:|---:|---:|---:|
| [EA211 DJS + DQ200](../assets/samples/ea211_djs_dq200/source_manifest.toml) | 7 | 21 | 11 | 4 |
| [PSA EC5 + AT8 4AT](../assets/samples/psa_ec5_at8_4at/source_manifest.toml) | 7 | 15 | 12 | 4 |

Verificar primero el vehículo donante y los mapas del motor. Para la DQ200, confirmar las relaciones finales y los datos de los embragues. Para la AT8 de cuatro marchas, confirmar el convertidor, el bloqueo y la hidráulica.

## Siguiente secuencia de desarrollo

1. Contrastar el caudal y el tiempo de cambio de fase con mediciones en la tobera. Modelar el transporte de gotas y acoplarlo a una cámara de combustión compatible.
2. Amplía el motor con control de encendido, dinámica de admisión y escape, pérdidas
   mecánicas y termoquímica más rica. Conserva el objetivo del motor completo.
3. Extender el accionamiento DCT y la hidráulica planetaria/AT medida, y coordinar solicitudes de par y cambios ECU/TCU con los controladores DCT y AT muestreados existentes. Añadir sensores/actuadores medidos y fallos recuperables.
4. Comprobar la selección de canales y la reproducción en el Editor con `unity-test` y después Player/IL2CPP. La edición y el guardado de grafos siguen pendientes.
5. Obtén mapas medidos, datos OEM y presupuestos de incertidumbre para los dos grupos
   motopropulsores objetivo antes de declarar muestras calibradas o preparación para la publicación.
