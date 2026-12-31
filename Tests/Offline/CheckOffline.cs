using NewCq;
using System;
using System.IO;
class CheckOffline {
 static void Main(){
  string dir=Path.Combine("Library","Offline-"+Guid.NewGuid().ToString("N"));
  try {
   var save=LocalSave.Open(dir);
   save.Create("战士",1,1);
   save.Heroes[0].X=210; save.Heroes[0].Y=345; save.Heroes[0].Hp=72; save.Heroes[0].Kills=1;
   save.Create("法师",2,2);
   try { save.Create("法师",3,1); throw new Exception("duplicate accepted"); } catch(ArgumentException) {}
   save=LocalSave.Open(dir);
   var h=save.Heroes[0];
   if(save.Selected!=1 || save.Heroes.Count!=2 || h.Role.Name!="战士" || h.Map().X!=210 || h.Map().Y!=345 || h.Hp!=72 || h.Kills!=1 || save.Heroes[1].Hp!=NewCq.LocalHero.MaxHp) throw new Exception("roundtrip");
   save.Selected=0; save.Write();
   File.WriteAllBytes(Path.Combine(dir,"single.pb"),new byte[0]);
   save=LocalSave.Open(dir);
   if(save.Selected!=1 || save.Heroes.Count!=2) throw new Exception("backup");
   save.Write();
   if(LocalSave.Open(dir).Heroes[0].Kills!=1) throw new Exception("recovery");
   Console.WriteLine("PASS offline: separate heroes, duplicate rejection, position, hp, kills, backup recovery");
  } finally { if(Directory.Exists(dir)) Directory.Delete(dir,true); }
 }
}
