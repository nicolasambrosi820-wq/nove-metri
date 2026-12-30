// Squadre, giocatori e valori
using System; using System.Collections.Generic; using System.Linq;
namespace Nove {
public class Club { public string citta, sigla; public int forza, serie; public string[] casa, fuori; }
public static class Squadre {
  static Club T(string c, string s, int f, int t, string[] a, string[] b) => new Club { citta = c, sigla = s, forza = f, serie = t, casa = a, fuori = b }; // colori: maglia, maglia scura, inserti, scritte, pantaloncini
  public static readonly Club[] Tutte = {
    T("Perugia","PERUGIA",88,0,new[]{"#c8102e","#7e0a1e","#ffffff","#ffffff","#16181d"},new[]{"#f5f5f2","#d9dadd","#c8102e","#c8102e","#f5f5f2"}),
    T("Trento","TRENTO",86,0,new[]{"#ffffff","#dfe6ee","#0b7a4b","#0b3d2a","#0b7a4b"},new[]{"#0b7a4b","#07482d","#ffffff","#ffffff","#07482d"}),
    T("Verona","VERONA",84,0,new[]{"#1450c8","#0b2f86","#ffd21f","#ffffff","#0d1f4f"},new[]{"#ffd21f","#f0b400","#1450c8","#0d1f4f","#1450c8"}),
    T("Modena","MODENA",82,0,new[]{"#ffd400","#f2b600","#123a8c","#123a8c","#123a8c"},new[]{"#123a8c","#0a2357","#ffd400","#ffd400","#0a2357"}),
    T("Milano","MILANO",81,0,new[]{"#ec1f6e","#a90f4a","#1a1c24","#ffffff","#1a1c24"},new[]{"#1a1c24","#0e0f14","#ec1f6e","#ffffff","#1a1c24"}),
    T("Civitanova","CIVITANOVA",80,0,new[]{"#e23b22","#a82412","#ffffff","#ffffff","#ffffff"},new[]{"#20242e","#12141a","#e23b22","#ffffff","#20242e"}),
    T("Piacenza","PIACENZA",79,0,new[]{"#f3f4f6","#d5d9e0","#c21d2b","#c21d2b","#c21d2b"},new[]{"#c21d2b","#7d0f19","#ffffff","#ffffff","#7d0f19"}),
    T("Taranto","TARANTO",76,0,new[]{"#0f2f6b","#081a3d","#e2453a","#ffffff","#081a3d"},new[]{"#e2453a","#a82a22","#0f2f6b","#ffffff","#0f2f6b"}),
    T("Padova","PADOVA",70,1,new[]{"#ffffff","#e3e6ec","#d4142a","#1a1c24","#d4142a"},new[]{"#1a1c24","#0e0f14","#d4142a","#ffffff","#1a1c24"}),
    T("Bergamo","BERGAMO",69,1,new[]{"#13202f","#0a121c","#38b6ff","#ffffff","#0a121c"},new[]{"#38b6ff","#1b8dd1","#13202f","#0a121c","#13202f"}),
    T("Brescia","BRESCIA",68,1,new[]{"#2b6bd6","#1b469a","#ffffff","#ffffff","#ffffff"},new[]{"#ffffff","#e3e6ec","#2b6bd6","#1b469a","#2b6bd6"}),
    T("Ravenna","RAVENNA",67,1,new[]{"#f2c200","#cf9f00","#a3151f","#a3151f","#a3151f"},new[]{"#a3151f","#6e0c14","#f2c200","#ffffff","#6e0c14"}),
    T("Cuneo","CUNEO",66,1,new[]{"#d01c1f","#8f0f12","#ffffff","#ffffff","#8f0f12"},new[]{"#ffffff","#e8e8ea","#d01c1f","#d01c1f","#d01c1f"}),
    T("Siena","SIENA",65,1,new[]{"#111318","#050608","#ffffff","#ffffff","#111318"},new[]{"#ffffff","#dfe1e6","#111318","#111318","#ffffff"}),
    T("Prato","PRATO",63,1,new[]{"#5b2a86","#3a1759","#ffd23a","#ffffff","#3a1759"},new[]{"#ffd23a","#eab400","#5b2a86","#3a1759","#5b2a86"}),
    T("Mantova","MANTOVA",62,1,new[]{"#c1121f","#780a12","#f7f2e6","#ffffff","#f7f2e6"},new[]{"#f7f2e6","#e2dbc8","#c1121f","#780a12","#c1121f"}),
    T("Dossobuono","DOSSOBUONO",52,2,new[]{"#1c63d6","#10398a","#ffffff","#ffffff","#10398a"},new[]{"#ffffff","#e1e7f2","#1c63d6","#10398a","#1c63d6"}),
    T("Villafranca","VILLAFRANCA",53,2,new[]{"#d9372c","#96211a","#ffd84d","#ffffff","#1a1c24"},new[]{"#1a1c24","#0d0e12","#d9372c","#ffffff","#1a1c24"}),
    T("Bussolengo","BUSSOLENGO",51,2,new[]{"#0e8f5a","#075c39","#ffffff","#ffffff","#075c39"},new[]{"#ffffff","#e4ebe7","#0e8f5a","#075c39","#0e8f5a"}),
    T("Legnago","LEGNAGO",50,2,new[]{"#f4f4f4","#dcdde1","#1b1f2a","#1b1f2a","#1b1f2a"},new[]{"#1b1f2a","#0c0e14","#f4f4f4","#ffffff","#0c0e14"}),
    T("Soave","SOAVE",49,2,new[]{"#e9c51c","#c79f00","#2c6e3f","#1d4a2a","#2c6e3f"},new[]{"#2c6e3f","#1a4727","#e9c51c","#ffffff","#1a4727"}),
    T("Lazise","LAZISE",48,2,new[]{"#12b1c9","#0a7d90","#ffffff","#ffffff","#0b3b45"},new[]{"#0b3b45","#06232a","#12b1c9","#ffffff","#0b3b45"}),
    T("San Bonifacio","S. BONIFACIO",51,2,new[]{"#8d1c3d","#5b0f26","#f0b9c8","#ffffff","#5b0f26"},new[]{"#f7e9ee","#ecd3dc","#8d1c3d","#8d1c3d","#8d1c3d"}),
    T("Peschiera","PESCHIERA",47,2,new[]{"#f26a1b","#bd4708","#14233f","#ffffff","#14233f"},new[]{"#14233f","#0a1425","#f26a1b","#ffffff","#14233f"}),
  };
  static readonly string[] COGN = "Rinaldi,Galli,Moretti,Ferrari,Conti,Marini,Greco,Bruno,Costa,Giordano,Mancini,Rizzo,Lombardi,Barbieri,Fontana,Santoro,Mariani,Rossetti,Caruso,Ferrara,Martinelli,Gatti,Pellegrini,Palumbo,Sanna,Farina,Riva,Monti,Cattaneo,Morelli,Amato,Silvestri,Mazza,Testa,Grassi,Pellegrino,Carbone,Giuliani,Benedetti,Barone,Zanetti,Bernardi,Coppola,Vitali,Longo,Leone,Serra,Donati,Neri,Valentini,Fabbri,Sartori,Villa,Parisi,Orlando,Bellini,Basile,Riccardi,Fiore,Negri,Ruggiero,Basso,Zorzi,Perin,Dal Bosco,Tosi,Bianco,Adami,Vesentini,Okafor,Diallo,Novak,Petrov,Kovac,Silva,Santos,Keita,Toure".Split(',');
  public static readonly string[] AT = { "att", "bat", "ric", "dif", "mur", "alz", "vel", "sal" };
  static readonly Dictionary<char, int[]> PROF = new Dictionary<char, int[]> { ['P'] = new[] { -10, 0, -14, 2, -2, 12, 4, 0 }, ['S'] = new[] { 5, 4, 5, 3, -3, -14, 2, 3 }, ['C'] = new[] { 5, -3, -18, -10, 11, -14, -4, 4 }, ['O'] = new[] { 9, 6, -14, -4, 2, -14, -1, 6 }, ['L'] = new[] { -25, -15, 14, 14, -30, -2, 9, -8 } };
  public static readonly Dictionary<char, float> SC = new Dictionary<char, float> { ['P'] = .962f, ['S'] = .982f, ['C'] = 1.018f, ['O'] = 1.005f, ['L'] = .915f };
  public static Club Trova(string sigla) => Tutte.First(t => t.sigla == sigla);
  public static Scheda[] Rosa(Club T, int seme = 0) {
    int h = 17 + seme; foreach (char c in T.sigla) h = unchecked(h * 31 + c); var r = new Random(h); var usati = new HashSet<string>(); var num = new HashSet<int>(); int nt = 0; var teste = Enumerable.Range(0, 7).OrderBy(_ => r.Next()).ToArray();
    return "PSCOSCL".Select(ruolo => { string n; do n = COGN[r.Next(COGN.Length)]; while (!usati.Add(n)); int k; do k = 1 + r.Next(20); while (!num.Add(k)); bool scuro = n == "Okafor" || n == "Diallo" || n == "Keita" || n == "Toure"; var s = new Scheda { nome = n, num = k, ruolo = ruolo, scala = SC[ruolo] + ((float)r.NextDouble() - .5f) * .035f, mancino = r.NextDouble() < (ruolo == 'O' ? .5 : .08), testa = scuro ? 5 + r.Next(2) : teste[nt++ % 7] }; for (int i = 0; i < 8; i++) s.at[AT[i]] = Math.Max(15, Math.Min(97, T.forza + PROF[ruolo][i] + ((float)r.NextDouble() - .5f) * 12)); return s; }).ToArray();
  }
}
}
