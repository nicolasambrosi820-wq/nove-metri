using System;
using System.IO;
using Nove;
class TestAlzataAlta {
 public static void Main(){
 Dati.Load(File.ReadAllBytes("Assets/Resources/dati.bytes"));
 for(int k=0;k<12;k++){
 Rng.R=new Random(122+k);
 var o=new Opz{modo="squadra",nomi=new[]{"Verona","Trento"},squadre=new[]{Squadre.Rosa(Squadre.Tutte[2]),Squadre.Rosa(Squadre.Tutte[1])}};
 o.squadre[0][1].scala=1f/1.09f;o.squadre[0][1].mancino=false;var m=new Partita(o);
 var h=m.AlzataAlta(-3.639f,4.16f,-3.4f,2.74f,.85f);
 int frame=-1;bool prompt=false;
 for(int i=1;i<=360;i++){
 if(m.prompt?.tipo=="att")prompt=true;
 if(i==203){m.Giu();m.Su(50,130);}
 m.Step(1f/120);
 if(h.st.att>0&&frame<0)frame=i;
 if(!float.IsFinite(m.ball.y))throw new Exception("NaN");
 }
 Console.WriteLine($"{k}: {frame} {h.st.att} {prompt} {Partita.Fantasmi} {m.state} {m.ball.kind}");
 if(Math.Abs(frame-210)>1||h.st.att!=1||!prompt||Partita.Fantasmi!=0)throw new Exception("Tocco");
 }
 }}
