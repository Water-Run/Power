# Stato di sviluppo

[English](DEVELOPMENT_STATUS.md) · [简体中文](DEVELOPMENT_STATUS.zh-CN.md) · [Français](DEVELOPMENT_STATUS.fr.md) · [Русский](DEVELOPMENT_STATUS.ru.md) · [日本語](DEVELOPMENT_STATUS.ja.md) · [한국어](DEVELOPMENT_STATUS.ko.md) · [Deutsch](DEVELOPMENT_STATUS.de.md) · [Español](DEVELOPMENT_STATUS.es.md) · **Italiano** · [Português](DEVELOPMENT_STATUS.pt-BR.md)

Power! ha un nucleo di simulazione gestito, documenti di modello condivisi e asset portabili, una CLI senza interfaccia, un servizio agente MCP e uno studio Unity preparato. I laboratori sintetici esercitano il comportamento del motore, della trasmissione, dell'idraulica e dell'elettrica. I gruppi motopropulsori completi, il controllo ECU/TCU coordinato, la calibrazione misurata e un'applicazione desktop Unity accettata restano incompiuti.

## Implementazione attuale

| Area | Implementato | Accettazione restante |
|---|---|---|
| Nucleo | Unità esplicite e ID stabili; compilazione immutabile; tempo intero limitato; registri osservabili; replay, annullamento, fork indipendenti e rollback dell'intero batch | Evidenza di lungo periodo e del gruppo motopropulsore completo |
| Motore | Cilindri chiusi/aperti, lavoro di pressione biella-manovella, flusso di gas bidirezionale, valvole fasate sull'albero a gomiti, calore di parete e combustione premiscelata prescritta | Aspirazione/scarico dettagliati, accensione, perdite meccaniche, termochimica più ricca e comportamento misurato del motore |
| Carburante | Dosaggio per ciclo, rail cedevoli alimentati da pompa, serbatoi finiti, ritorni conservativi, evaporazione del film, aghi fisici e previsione limitata di chiusura; [Geometria del serbatoio e spazio gassoso finito](TANK_HEADSPACE.it.md); [Equilibrio di fase del carburante e limiti di alimentazione](FUEL_PHASE_EQUILIBRIUM.it.md); [Equilibrio del serbatoio con volume liquido finito](TANK_PHASE_EQUILIBRIUM.it.md); [Pompa carburante a cambio di fase azionata da albero](FUEL_CHAMBER_PUMP.it.md); [Scarico carburante a titolo congelato e ricevitori finiti](FUEL_DISCHARGE.it.md); [Condotti di combustibile comprimibile in equilibrio](EQUILIBRIUM_FUEL_DUCT.it.md); [Camere di combustibile comprimibile azionate da albero](COMPRESSIBLE_FUEL_CHAMBER.it.md); [Ugelli di combustibile comprimibile a titolo congelato](COMPRESSIBLE_FUEL_NOZZLE.it.md); [Transito di combustibile all’equilibrio negli ugelli](EQUILIBRIUM_FUEL_NOZZLE.it.md); [Rilassamento di fase del combustibile a velocità finita](RELAXING_FUEL.it.md); [Pompe a combustibile con rilassamento e dosaggio congelato](RELAXING_FUEL_BOUNDARIES.it.md) · [Tempo di permanenza del carburante in un ugello a sezione variabile](RELAXING_FUEL_NOZZLE.it.md) | Confrontare portata e tempo di cambio di fase con misure sull’ugello. Modellare il trasporto delle gocce e accoppiarlo a una camera di combustione compatibile. |
| Trasmissione | Frizioni statiche/striscianti, azionamento a contatto, ingranaggi/planetari con segno, convertitore/blocco mappato e percorsi DCT a sette avanti/retromarcia e Ravigneaux a quattro avanti/retromarcia con rotazione dei satelliti e inerzia orbitale risolte | Cedevolezza/perdite di ingranamento e ripartizione del carico, azionamento DCT, controllo completo di pressione/cambio AT e instradamento misurato, cambi coordinati, perdite misurate e comportamento più ricco del convertitore |
| Idraulica | Volumi cedevoli, restrizioni, pompe con trafilamento/trascinamento espliciti, scarico, stantuffi dinamici, cursori dosati e accumulatori a gas a energia finita | Mappe misurate di valvole/accumulatori/pompe, attrito delle tenute, cavitazione e idraulica completa della trasmissione |
| Elettrica | Motori RL, solenoidi a induttanza variabile reciproca, batteria a carica finita, polarizzazione resistiva/RC, conversione di duty mediata e accessori | Comportamento chimico/termico misurato, BMS, controllo di corrente e integrazione completa dell'alimentazione |
| Controlli | PI di pressione campionato, dosaggio/chiusura dell'ago, passaggio DCT a stadi e cambi AT con retroazione di pressione e conferma fisica del blocco | Coordinamento di coppia ECU/TCU, sensori, attuatori e gestione dei guasti |
| Documenti e asset | 69 laboratori JSON/CLI, 68 esempi MCP, asset v42 e lettori v1-v41 | Modifica/salvataggio e raccolte di modelli calibrati |
| Agenti | Dodici strumenti MCP definiti da schema; evidenza compatta, controlli di revisione e diagnostica azionabile | Flussi completi per l'ambito fisico/di controllo restante |
| Unity | Importazione dei modelli, riproduzione a tick esatti, componenti schematici 3D, controlli, reset e test del ciclo di vita preparati · Grafici con selezione dei canali | Editor / Play / Player / IL2CPP · Modifica e salvataggio del grafo |
| Archivio nativo | Prototipi di ricerca Zig 0.15.2, ABI conservata e provenienza dei sorgenti originali | Riferimento storico; la migrazione gestita resta separata dalla funzionalità completa |

Core e Assets puntano sia a `net10.0` sia a `netstandard2.1`; il Core non ha dipendenze da Unity, trasporto, fornitore di modelli o terze parti. Gli script in Unity Assets usano C# 9. Unity carica gli assembly Standard compilati dall'SDK esterno; non compila sorgenti .NET 10/C# 14.

L’ugello fisso permette il flusso nei due sensi. Ogni cella registra la massa di vapore e il tempo medio dall’ingresso del carburante da una delle due estremità. [Tempo di permanenza del carburante in un ugello a sezione variabile](RELAXING_FUEL_NOZZLE.it.md)

Eseguire `relaxing-fuel-nozzle` e leggere `mean_residence_time` in secondi nelle celle interne. Il carburante iniziale parte da zero. Per il carburante in ingresso il tempo decorre da metà sottopasso. La media ponderata per massa usa il flusso massico netto senza seguire le singole gocce.

[Riferimento della quantità di moto all'ingresso liquido](LIQUID_COLUMN.it.md) · [Quantità di moto della linea finita di carburante liquido](FUEL_INERTIAL_PIPE.it.md)

## Evidenza e limiti

Il comando seriale richiesto `dotnet run --file tools/Build.cs -- verify` copre entrambi i target assembly, un processo MCP reale, tutti i laboratori, l'archivio Zig e l'ABI C#. Conteggi, risultati e percorsi dei log sono in [VALIDATION.md](VALIDATION.md). Le verifiche Standard su .NET 10 non attestano l'accettazione del runtime Unity.

L'alimentazione comprende [serbatoi finiti](LIQUID_FUEL_TANK.it.md) e [ritorni di scarico tracciati](LIQUID_FUEL_RETURN.it.md), con bilanci di massa, energia calorica/chimica e lavoro di pressione. Il [controllore AT idraulico](AT_CONTROL.it.md) regola la pressione degli attuatori e conferma rapporto/blocco fisici. Riferimenti indipendenti e transazioni complete sostengono questi modelli di ricerca; coordinamento ECU/TCU completo e comportamento hardware misurato restano aperti.

`POWER_UNITY_EDITOR` non è impostato nell'ambiente corrente. Import Studio, replay e test predisposti richiedono ancora prove reali Editor/Play, rendering e Player/IL2CPP.

Tutti i parametri restano `unverified`. EA211 DJS + DQ200 e PSA EC5 + AT8 conservano confini completi e manifesti di evidenza in [assets/samples](../assets/samples). Le misure OEM mancanti restano mancanti. Licenze e provenienza storica del codice sono preservate.

CLI `list-labs`, scoperta degli esempi MCP e verifica seriale condividono [un catalogo dei laboratori](../assets/labs/catalog.json). La verifica controlla che copra ogni sorgente di laboratorio.

## Dati dei veicoli

Entrambe le configurazioni sono provvisorie. La tabella conta le voci dei due elenchi delle fonti. Ogni valore confermato ha un ambito di validità. La calibrazione richiede ancora il confronto con il veicolo donatore, le mappe motore e i dati della trasmissione.

| `source_manifest.toml` | `sources` | `confirmed_parameters` | `needs_verification` | `provisional_assumptions` |
|---|---:|---:|---:|---:|
| [EA211 DJS + DQ200](../assets/samples/ea211_djs_dq200/source_manifest.toml) | 7 | 21 | 11 | 4 |
| [PSA EC5 + AT8 4AT](../assets/samples/psa_ec5_at8_4at/source_manifest.toml) | 7 | 15 | 12 | 4 |

Verificare prima il veicolo donatore e le mappe motore. Per il DQ200 confermare i rapporti finali e i dati delle frizioni. Per l’AT8 a quattro marce confermare il convertitore, il blocco e l’idraulica.

## Prossima sequenza di sviluppo

1. Confrontare portata e tempo di cambio di fase con misure sull’ugello. Modellare il trasporto delle gocce e accoppiarlo a una camera di combustione compatibile.
2. Estendi il motore con controllo dell'accensione, dinamica di aspirazione/scarico, perdite meccaniche e termochimica più ricca. Conserva l'obiettivo completo del motore.
3. Estendere attuazione DCT e idraulica planetaria/AT misurata, poi coordinare richieste di coppia e cambi ECU/TCU con i controllori DCT e AT campionati esistenti. Aggiungere sensori/attuatori misurati e guasti recuperabili.
4. Verificare selezione dei canali e riproduzione nell’Editor con `unity-test`, poi Player/IL2CPP. Modifica e salvataggio del grafo restano da implementare.
5. Ottieni mappe misurate, dati OEM e budget di incertezza per i due gruppi motopropulsori obiettivo prima di dichiarare campioni calibrati o prontezza al rilascio.
