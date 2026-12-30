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
| FW | FW | 1836–1974 |
| FR | FR | 499–577 |
| START | ID | 1680–1860 |
| STOP | ID | 1820–1995 |
| TURN | ID | 120–280 |
| DX | SW | 330–474 |
| SX | SW | 536–689 |
| SW | SW | 320–705 |
| TR1 | TR1 | 6660–7070 |

Le riprese integrali ID, SW e TR1 provengono dalla [copia dei BVH originali](https://github.com/aether-lang-dev/ae3d/tree/HEAD/tests/fixtures/people/100style/whole). Per ID, FW e FR brevi si usano i [ritagli documentati](https://github.com/rywible/wrela-legacy/tree/7ae6711ef088d3e343c8f17720e96e6743360d4d/content/humanoid/assets). FW e FR sono ritagli di ae3d. I crediti CC BY 4.0 si applicano anche all'anteprima video. La mesh è Rocketbox, con colori semplificati per la prova.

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
