using System;
using System.IO;
using System.Collections.Generic;
using ProtoBuf;
using NewCq.Entry;

namespace NewCq
{
    [ProtoContract]
    internal sealed class LocalHero
    {
        public const int MaxHp = 20000;
        public const int MaxMp = 20000;

        [ProtoMember(1)] public Role Role;
        [ProtoMember(2)] public int X;
        [ProtoMember(3)] public int Y;
        [ProtoMember(4)] public int Hp;
        [ProtoMember(5)] public int Kills;
        [ProtoMember(6)] public List<Gameplay.ItemState> Items = new List<Gameplay.ItemState>();
        [ProtoMember(7)] public bool InventoryInitialized;
        public EnterMapRsp Map() => new EnterMapRsp {RoleId=Role.Id, MapId=1001, X=X, Y=Y};
    }

    [ProtoContract]
    internal sealed class LocalSave
    {
        [ProtoMember(1)] public int Version;
        [ProtoMember(2)] public List<LocalHero> Heroes = new List<LocalHero>();
        [ProtoMember(3)] public int Selected;
        string path;
        bool recovered;

        public static LocalSave Open(string directory)
        {
            Directory.CreateDirectory(directory);
            string file=Path.Combine(directory,"single.pb");
            if (!File.Exists(file) && !File.Exists(file+".bak")) return new LocalSave {path=file, Version=1};
            try { return Read(file); }
            catch (Exception) when (File.Exists(file+".bak"))
            {
                var backup=Read(file+".bak");
                backup.path=file;
                backup.recovered=true;
                return backup;
            }
        }
        static LocalSave Read(string file)
        {
            LocalSave data;
            using(var input=File.OpenRead(file)) data=Serializer.Deserialize<LocalSave>(input);
            if(data==null || data.Version!=1 || data.Selected<0 || data.Selected>=data.Heroes.Count)
                throw new InvalidDataException("Invalid single player save");
            var names=new HashSet<string>();
            int index=0;
            foreach(var hero in data.Heroes)
            {
                var r=hero.Role;
                if(r==null || r.Id!=(ulong)++index || string.IsNullOrWhiteSpace(r.Name) || !names.Add(r.Name)
                   || r.Job<1 || r.Job>3 || r.Sex<1 || r.Sex>2 || r.Level==0 || hero.Hp<1 || hero.Hp>LocalHero.MaxHp
                   || hero.Kills<0 || hero.X<0 || hero.X>=1000 || hero.Y<0 || hero.Y>=800)
                    throw new InvalidDataException("Invalid hero");
            }
            data.path=file;
            return data;
        }
        public Role Create(string name,uint job,uint sex)
        {
            if(string.IsNullOrWhiteSpace(name) || Heroes.Exists(h=>h.Role.Name==name) || job<1 || job>3 || sex<1 || sex>2)
                throw new ArgumentException("Invalid hero");
            var role=new Role {Id=(ulong)Heroes.Count+1, Name=name, Job=job, Sex=sex, Level=1};
            int old=Selected;
            Selected=Heroes.Count;
            Heroes.Add(new LocalHero {Role=role,X=100,Y=100,Hp=LocalHero.MaxHp});
            try { Write(); }
            catch { Heroes.RemoveAt(Selected); Selected=old; throw; }
            return role;
        }
        public void Write()
        {
            string temp=path+".tmp";
            using(var stream=File.Create(temp)) { Serializer.Serialize(stream,this); stream.Flush(true); }
            if(File.Exists(path)) File.Replace(temp,path,recovered ? path+".bad" : path+".bak");
            else File.Move(temp,path);
            recovered=false;
        }
    }
}
