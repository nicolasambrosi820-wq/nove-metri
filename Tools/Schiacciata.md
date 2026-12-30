# Schiacciata da posto 4 · prova individuale

Manca la ripresa. Nessun video personale o file di movimento da pubblicare senza autorizzazione. I file grezzi restano fuori dal repository.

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
