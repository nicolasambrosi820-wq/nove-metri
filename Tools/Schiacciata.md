# Schiacciata da posto 4 · prova individuale e muro a due

Esiste una prova manuale. Manca una registrazione mocap con licenza verificata.

## Revisione della rincorsa da posto 4

Nella V5 i primi due appoggi restano fuori dalla laterale. Il destro entra con un passo lungo e il sinistro chiude in dieci fotogrammi a 60 Hz. Tempi e direzione stimati dal video USA–Italia, circa 1,4–3,2 s. La profondità è ricostruita a mano. Dal campione 83 i dati sorgente coincidono con la V4. L’attaccante porta il gomito destro indietro e in alto, poi distende il braccio prima della chiusura del polso. Il filmato di riferimento serve solo per la lettura del gesto e resta fuori dal progetto.

Nel banco la partenza nominale Unity è (4,79 m, 0 m, 4,13 m). Il bersaglio statico della clip manuale, quando visibile, è (3,40 m, 2,74 m, 0,85 m). Verificare dopo il retarget Humanoid. Nel test in campo la calibrazione usa il segmento dal polso alla base del medio e la superficie della mesh al fotogramma 105. Il test richiede che la rincorsa inizi all’esterno. Se l’Avatar cambia la curva occorre verificare l’importazione.

## Prova sincronizzata

Aprire ProvaAnimazioni in Play Mode. Selezionare **Muro a due con la schiacciata** e avviare **Schiacciata completa**. Per osservare la chiusura selezionare **Dietro** e **Vista Dietro dal lato del muro**. La modalità singola resta disponibile. Le tracce e lo scheletro seguono solo lo schiacciatore. Il banco mostra il movimento senza simulare la deviazione della palla.

I tre Playable condividono il tempo e il reset. La rincorsa ha quattro appoggi ai campioni 22, 42, 63 e 73. L'esterno si muove dal 6, stacca all'86 e ricade al 126. Il centrale si muove dal 16, stacca al 93 e ricade al 131. I due muri sono disponibili nel banco e non cambiano la difesa in partita.

Ogni scheletro sorgente ha 52 ossa principali e 16 ausiliarie. Le curve aggiuntive interessano scapole, torsioni degli arti, talloni e avampiedi. Humanoid trasferisce la posa mappata. I pesi delle ossa aggiuntive della prova web non si trasferiscono automaticamente sul modello Rocketbox. Verificare in Unity l'Avatar, l'orientamento degli spostamenti, le suole, la chiusura e la posizione delle mani dopo il retargeting. Il controllo di esportazione in Blender riguarda solo i tre FBX.

## Prova in Editor

Con Gioco aperto in Play Mode e il menu iniziale visibile, scegliere **Nove Metri → Partita → Alzata alta 6 contro 6**. L'esercizio avvia una partita nuova dal secondo tocco. Usare il comando di attacco della squadra. Il primo laterale di casa è destro e a scala metrica per questa prova. Il pulsante normale Gioca mantiene le animazioni di partita. Per vedere solo il gesto usare ProvaAnimazioni → Schiacciata completa.

La sequenza manuale QuattroPassi ha campioni da 0 a 165 a 60 Hz, con stacco 83, colpo 105 e rientro 126. Il grafo Playables usa l'Avatar dell'FBX originale. Il banco di partita campiona il gesto prima dell'avvio e usa il bacino campionato a ogni passo di simulazione. La posizione iniziale viene scelta per l'esercizio in base alla superficie della mano sul modello originale. L'alzata è costruita per il gesto. La maglia di gioco usa il rig della divisa. Il punto finale va verificato anche sul modello vestito. La transizione in uscita parte dal fotogramma 150. Nessuna correzione IK o warping.

I normali attacchi possono richiedere meno di 1,75 secondi dal momento della scelta. L'esercizio rimane separato dalla selezione tattica finché non sono disponibili rincorse brevi e una convalida visiva in Unity.

Il test Tools/TestAlzataAlta.cs è un eseguibile console .NET 8. Compilarlo con Dati, Animatore, Partita, Squadre, Scambio e AlzataAlta da Assets/Codice. Eseguire dalla radice del progetto. Verifica solo la logica della partita con punto prefissato e 12 semi casuali.

## Acquisizione futura

 Nessun video personale o file di movimento da pubblicare senza autorizzazione. I file grezzi restano fuori dal repository.

## Riprese consigliate

1. Tre telefoni fissi in orizzontale, 1080p a 60 fps con audio. Stessa frequenza, lente 1×, esposizione e fuoco bloccati, niente zoom, stabilizzazione dinamica o modalità rallentatore. Palestra luminosa, senza controluce. Verificare che non ci siano bande o scie sulle mani. Maglia aderente in contrasto con i pantaloncini e scarpe distinguibili dal parquet.
2. Centrare il volume fra partenza e stacco. Una vista laterale dal lato del braccio d'attacco, una obliqua da dietro e una obliqua frontale dal lato opposto. Distanza iniziale 5–7 m dal centro, altezza 1,3–1,5 m. Tenere i telefoni fuori dalle zone di gioco. Spostarsi indietro se serve per vedere piedi, palla e dita sopra il colpo. Evitare che la rete copra la mano. Verificare con un salto di prova prima di calibrare.
3. [Tavola ChArUco 5×3 di FreeMoCap](https://docs.freemocap.org/tutorials/calibrate/). Stampa grande su supporto rigido. Annotare il lato di un quadrato nero in millimetri. Avviare tutti i telefoni, battere le mani in vista, tavola prima piatta a terra per alcuni secondi. Poi muoverla lentamente per 30–60 s in tutta la zona, inclinandola. Almeno due viste contemporanee. Non muovere più i telefoni.
4. Togliere la tavola. Due secondi in T, poi braccia lungo i fianchi. Registrare tre attacchi naturali con quattro passi e due con rincorsa corta, ciascuno con vera alzata e palla. Un solo atleta nel campo di ripresa. Lasciare due secondi prima della partenza e dopo il recupero. Un secondo battito di mani alla fine per controllare la deriva temporale.
5. Conservare i tre originali con audio e indicare misura del quadrato e mano dominante. Evitare compressione via social. Una sola vista permette una valutazione tecnica ma non la triangolazione.

## Elaborazione prevista

- [FreeMoCap](https://docs.freemocap.org/guides/posthoc-mocap/) per sincronizzare, calibrare e ricostruire il corpo in 3D. Verificare il sincronismo anche alla fine. Ricavare due gruppi di video sincronizzati, calibrazione e gesto, senza cambiare geometria o frequenza. Controllare scala, piano di terra e riproiezione. Triangolare separatamente il centro palla dai video e marcare il primo contatto mano-palla.
- Esportare in Blender, controllare mappatura e orientamenti, conservare traslazione e altezza della radice. Esportare FBX del solo scheletro con animazione, campionamento per fotogramma, senza semplificazione, senza ossa terminali aggiunte. Una ripresa per file, al ritmo originale. Conservare i quattro passi, il volo e l'intero recupero.
- In una copia locale, importare in Assets/Prova/Attacchi/. Il postprocessore lascia libera anche la componente verticale della radice. In ProvaAnimazioni impostare attacchi sul BancoAnimazioni, con clip, numero passi, fotogrammi da zero per stacco, colpo e primo appoggio. Calibrare il punto del palmo locale, indicare il centro palla in coordinate Partita e attivare il bersaglio. Il riferimento giallo è statico.
- Il banco usa il tempo disponibile come tc, con origine a zero. Mantiene velocità 1× e riproduce dal primo campione. Il rallentatore riguarda solo la visione. Non forza il contatto. Lo scarto radiale rispetto alla superficie della palla non verifica l'orientamento della mano. Quota è un riferimento balistico per il baricentro, non una curva da imporre alla radice.
- Prima della convalida servono verifica di volo, piedi, orientamento del palmo e visione a 1× e 0,25×. IK e warping restano spenti. Il controllo della finestra IK non applica correzioni.

## Test del pianificatore senza Unity

In PowerShell dalla radice del progetto, in una sessione nuova

```powershell
Add-Type -Path @((Resolve-Path Assets/Prova/PianoAttacco.cs).Path,(Resolve-Path Tools/TestAttacco.cs).Path)
[TestAttacco]::Run()
```

Risultato previsto 14. I dati dei test sono solo tempi numerici, senza pose.
