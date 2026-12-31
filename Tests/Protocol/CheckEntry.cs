using System;
using System.IO;
using System.Text;
using NewCq.Entry;
class CheckEntry {
 static void Check(bool ok) { if (!ok) throw new Exception("assert"); }
 static MemoryStream Reply(string name, params byte[] pb) {
  var s=new MemoryStream(); s.WriteByte(1); s.WriteByte((byte)name.Length);
  s.Write(Encoding.ASCII.GetBytes(name),0,name.Length); s.Write(pb,0,pb.Length); return s;
 }
 static void Main() {
  byte[] frame=null; var s=new EntrySession(b=>frame=b);
  s.Login("a",2);
  Check(BitConverter.ToString(frame)=="11-00-00-00-00-00-01-08-4C-6F-67-69-6E-52-65-71-08-01-12-01-61-18-02");
  Check(!s.Receive(Reply("LoginRsp",8,2)));
  Check(s.Receive(Reply("LoginRsp",8,1)) && s.LoggedIn);
  Check(!s.Receive(Reply("LoginRsp",8,1)));
  s.Create("X",1,1); Check(s.Receive(Reply("CreateRoleRsp",8,2,16,7)) && s.Roles.Count==0);
  s.Create("Y",3,2); Check(s.Receive(Reply("CreateRoleRsp",8,3,26,2,8,9)) && s.Roles[0].Id==9);
  try { s.Enter(8); throw new Exception(); } catch(InvalidOperationException) {}
  s.Enter(9); Check(s.Receive(Reply("EnterMapRsp",8,4,24,9,32,5,40,6,48,7)) && s.Map.Y==7);
  try { EntryWire.Decode(new MemoryStream(new byte[]{1,9,65})); throw new Exception(); } catch(InvalidDataException) {}
  Check(Encoding.ASCII.GetString(frame,8,frame[7])=="SyncReq");
  Check(s.Receive(Reply("InventoryPush",8,1,16,1,26,6,8,42,16,1,24,2)));
  Check(NewCq.Business.Bag[42].Count==2);
  Check(!s.Receive(Reply("InventoryPush",8,1,16,1)));
  s.Command(seq=>new NewCq.Gameplay.UseItemReq {Seq=seq, ItemId=42, Count=1});
  Check(Encoding.ASCII.GetString(frame,8,frame[7])=="UseItemReq");
  Console.WriteLine("PASS entry + world sync + inventory");
 }
}
