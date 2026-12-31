# Nove Metri · Fonti della prova Humanoid

## Modello

[Microsoft Rocketbox](https://github.com/microsoft/Microsoft-Rocketbox), Microsoft Corporation. Licenza [MIT](https://github.com/microsoft/Microsoft-Rocketbox/blob/master/LICENSE.md). Si usa Sports_Male_02.fbx già presente nel progetto. Conservare l'avviso di copyright e il testo MIT nelle distribuzioni. Le animazioni Rocketbox sono escluse dalla selezione perché non è stata verificata la provenienza mocap di ciascun gesto.

## Crediti per le registrazioni

The 100STYLE Dataset — Ian Mason, Sebastian Starke, Taku Komura (2022).
[Originale](https://www.ianxmason.com/100style/) · [Zenodo](https://doi.org/10.5281/zenodo.8127870) · [Creative Commons Attribution 4.0 International](https://creativecommons.org/licenses/by/4.0/).

Uso commerciale e adattamento consentiti con attribuzione, collegamento alla licenza e indicazione delle modifiche. Riportare questi crediti anche nel gioco distribuito. Modifiche previste per Nove Metri: conversione BVH in FBX, unità metriche, nomi delle ossa, estrazione di intervalli continui e retargeting Unity Humanoid. Nessun modello Geno incluso.

## Altre fonti esaminate

[CMU Graphics Lab](https://mocap.cs.cmu.edu/) ammette l'uso in prodotti commerciali e vieta la rivendita diretta dei dati, anche convertiti. Nessun dato CMU incluso.

## Materiale incluso

Le registrazioni sono state convertite in FBX a 60 Hz. Gli indici partono da zero, estremi inclusi.
I file di prova sono già incorporati. Nessun download dello ZIP o conversione locale.

| File | Registrazione Neutral | Fotogrammi |
|---|---|---|
| ID | ID | 890–1189 |
| FW | TR1 | 1861–1941 |
| FR | FR | 499–567 |
| START | TR1 | 3840–3920 |
| STOP | TR1 | 3890–3963 |
| TURN | TR1 | 402–575 |
| DX | SW | 330–474 |
| SX | SW | 536–689 |
| SW | SW | 320–705 |
| TR1 | TR1 | 3580–4327 |

Le riprese integrali ID, SW e TR1 provengono dalla [copia dei BVH originali](https://github.com/aether-lang-dev/ae3d/tree/HEAD/tests/fixtures/people/100style/whole). Per ID e FR brevi si usano i [ritagli documentati](https://github.com/rywible/wrela-legacy/tree/7ae6711ef088d3e343c8f17720e96e6743360d4d/content/humanoid/assets). FR è un ritaglio di ae3d. I crediti CC BY 4.0 si applicano anche all'anteprima video. La mesh è Rocketbox, con colori semplificati per la prova.

## Banco

Aprire Assets/Prova/ProvaAnimazioni.unity in Play Mode. Il confronto con il sistema precedente riguarda solo la posa ready. I pulsanti riavviano prove indipendenti. Laterali e Transizioni riproducono sequenze continue. Nessun raccordo fra clip separate è ancora validato. Le tracce proiettano le caviglie a terra e non misurano il contatto della suola. Il video di controllo esterno usa una mappatura delle ossa separata da Humanoid e non certifica il comportamento del gioco.

## Microsoft Rocketbox


MIT License

Copyright (c) 2020 Microsoft

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

## Prova 2 · Controllo esterno delle suole

Le prove START e STOP sono finestre sovrapposte della sequenza TR1. Per vedere il raccordo senza tagli, riprodurre TR1. FR mostra una corsa leggera. Nessuna correzione IK o modifica delle curve. Le fasi di appoggio fra file indipendenti non sono ancora sincronizzate.

Misura preliminare su Rocketbox in Blender, radice scalata uniformemente a 0,928 per le proporzioni. Campioni a 60 Hz. Per ogni piede e fotogramma, si segue il vertice più basso della suola finché resta sotto 5 mm da terra per almeno 6 campioni. Si prende la distanza orizzontale massima dal punto iniziale. Questa stima può includere rotazioni e perdere appoggi molto brevi. Non certifica i contatti in Unity.

| Estratto | Penetrazione max (mm) | Spostamento stimato max (mm) |
|---|---:|---:|
| ID | 0,3 | 3,6 |
| FW | 2,8 | 8,3 |
| FR | 3,6 | 7,8 |
| START | 3,0 | 5,0 |
| STOP | 3,0 | 5,0 |
| TURN | 4,9 | 7,6 |
| DX | 3,5 | 5,8 |
| SX | 3,7 | 4,7 |
| SW | 4,3 | 7,1 |
| TR1 | 3,3 | 8,5 |

## Posa di riferimento 100STYLE

Le dieci clip usano lo stesso scheletro statico in T ricavato dalla gerarchia di Neutral_FR.bvh. La quota del bacino nella sola posa di riferimento mette le estremità delle dita dei piedi sul piano di terra. Le curve FBX conservano il movimento registrato. Questa modifica riguarda gli FBX delle animazioni. L'atleta Rocketbox mantiene il proprio Avatar separato.

In Blender 4.3.2 il confronto con le versioni precedenti ha dato uno scarto massimo fra le posizioni delle articolazioni inferiore a 0,008 mm su 2212 campioni. È una misura della conservazione del movimento, non dello scivolamento dei piedi.

Il pulsante Partenza → arresto legge i campioni 260–383 di TR1 (3840–3963 nella registrazione), includendo tutta la sovrapposizione START / STOP una sola volta. È un riferimento per giudicare i raccordi futuri tra registrazioni diverse.

Per controllare nella cartella del progetto le dieci importazioni, i tempi, la posa comune e le sovrapposizioni, eseguire `blender -b --python-exit-code 1 -P Tools/Verifica100Style.py`. Il controllo non richiede i BVH originali.

## Fonti valutate per la schiacciata

[MADS, City University of Hong Kong](https://visal.cs.cityu.edu.hk/research/mads/) documenta pallavolo e dati 3D di 19 articolazioni nel [README](https://visal.cs.cityu.edu.hk/static/downloads/MADS/README.txt). Non è confermata una sequenza completa a quattro passi con permesso di adattamento commerciale e redistribuzione pubblica. Nessun dato MADS incluso.

## QuattroPassi.fbx, MuroEsterno.fbx e MuroCentrale.fbx

Studio manuale originale per Nove Metri. Le tre sequenze hanno 166 campioni ciascuna a 60 Hz. Il rig usa le proporzioni misurate su Sports_Male_02. Ogni file contiene solo lo scheletro e le curve, senza filmati, registrazioni MADS o movimenti 100STYLE. Per le proporzioni Rocketbox si conserva l'avviso seguente.

MIT License

Copyright (c) 2020 Microsoft

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
