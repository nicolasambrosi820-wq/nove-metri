# Nove Metri · Fonti della prova Humanoid

## Modello

[Microsoft Rocketbox](https://github.com/microsoft/Microsoft-Rocketbox), Microsoft Corporation. Licenza [MIT](https://github.com/microsoft/Microsoft-Rocketbox/blob/master/LICENSE.md). Si usa Sports_Male_02.fbx già presente nel progetto. Conservare l'avviso di copyright e il testo MIT nelle distribuzioni. Le animazioni Rocketbox sono escluse dalla selezione perché non è stata verificata la provenienza mocap di ciascun gesto.

## Crediti per le registrazioni

The 100STYLE Dataset — Ian Mason, Sebastian Starke, Taku Komura (2022).
[Originale](https://www.ianxmason.com/100style/) · [Zenodo](https://doi.org/10.5281/zenodo.8127870) · [Creative Commons Attribution 4.0 International](https://creativecommons.org/licenses/by/4.0/).

Uso commerciale e adattamento consentiti con attribuzione, collegamento alla licenza e indicazione delle modifiche. Riportare questi crediti anche nel gioco distribuito. Modifiche previste per Nove Metri: conversione BVH in FBX, unità metriche, nomi delle ossa, estrazione di intervalli continui e retargeting Unity Humanoid. Nessun modello Geno incluso.

## Altre fonti esaminate

[CMU Graphics Lab](https://mocap.cs.cmu.edu/) ammette l'uso in prodotti commerciali e vieta la rivendita diretta dei dati, anche convertiti. Nessun dato CMU incluso.

## Prova locale

1. Scarica [100STYLE.zip](https://zenodo.org/records/8127870/files/100STYLE.zip?download=1) da Zenodo, circa 1,5 GB. Lascia lo ZIP fuori da Assets. MD5 pubblicato da Zenodo: 3cf627852fd8192024c04a8d0ef49583.
2. Nell'Editor, fuori da Play Mode, scegli **Nove Metri → Importa 100STYLE da ZIP**. Seleziona lo ZIP e attendi la conferma in Console. Il comando usa Blender 5 in background. Scrive gli FBX di prova in Assets/Sorgenti/Anim/Prova100STYLE, esclusa da Git.
3. Apri **Assets/Prova/ProvaAnimazioni.unity** e premi Play. Gli oggetti vengono creati a runtime. Il confronto con il vecchio sistema riguarda solo la posa ready. Non vengono aggiunte scene alla build.

ID, FW, FR, SW e TR1 sono le riprese Neutral intere. **Transizioni** e **Laterali** conservano l'ordine originale degli appoggi. START, STOP e TURN sono finestre candidate di TR1. DX e SX sono finestre di SW. Le soglie cinematiche non certificano la qualità. I pulsanti grigi indicano una clip assente o non importabile. Ogni pulsante riavvia una prova indipendente. Non ci sono raccordi dinamici tra clip. Le tracce proiettano le caviglie a terra e non misurano il contatto della suola. Non promuovere alcuna clip senza controllo visivo e misure sulla scarpa.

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
