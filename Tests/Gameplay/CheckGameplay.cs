using System;
using System.IO;
using NewCq;
using NewCq.Gameplay;
using ProtoBuf;

class CheckGameplay
{
    static int count;
    static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        count++;
    }
    static void CheckSkillArea()
    {
        byte[] walk = new byte[25];
        for (int i = 0; i < walk.Length; i++)
        {
            walk[i] = 1;
        }
        Grid grid = new Grid(5, 5, walk);
        SkillArea area = new SkillArea(grid);
        Catalog.Row row = new Catalog.Row();
        row.shape = 1;
        row.range = 2;
        SkillConfig ray = new SkillConfig(row);
        bool hit = area.Contains(12, 13, 14, ray);
        Check(hit, "ray reaches range boundary");
        hit = area.Contains(12, 13, 11, ray);
        Check(!hit, "ray excludes rear targets");
        walk[13] = 0;
        hit = area.Contains(12, 13, 14, ray);
        Check(!hit, "ray blocked by wall");
        row.shape = 8;
        row.targets = 5;
        SkillConfig cross = new SkillConfig(row);
        hit = area.Contains(0, 12, 17, cross);
        Check(hit, "cross includes adjacent cell");
        hit = area.Contains(0, 12, 18, cross);
        Check(!hit, "cross excludes diagonal cell");
    }

    static void CheckMonsterState()
    {
        Catalog.Row source = new Catalog.Row();
        source.hp = 50;
        source.intervalMs = 500;
        MonsterConfig template = new MonsterConfig(source);
        MonsterStats first = new MonsterStats(template);
        MonsterStats second = new MonsterStats(template);
        first.Spawn();
        second.Summon(0);
        first.StartAttack(1);
        Check(first.NextHit == 1.5f && second.NextHit == .2f, "independent monster cooldowns");
        first.TakeDamage(15, 1);
        Check(first.Life == 35 && second.Life == 50, "shared config, separate life");
        Catalog.Row effect = new Catalog.Row();
        effect.buffMs = 2000;
        effect.buffIntervalMs = 1000;
        SkillConfig poison = new SkillConfig(effect);
        first.Poison(poison, 1);
        SkillConfig tick = first.TickPoison(1.9f);
        Check(tick == null, "no early poison tick");
        tick = first.TickPoison(2);
        Check(tick == poison, "first poison tick");
        tick = first.TickPoison(3);
        Check(tick == poison, "last poison tick inclusive");
        tick = first.TickPoison(4);
        Check(tick == null, "poison expires");
        first.Poison(poison, 5);
        first.Stun(poison, 5);
        first.TakeDamage(long.MaxValue, 5);
        Check(first.Life == 0, "monster lethal damage");
        first.Spawn();
        tick = first.TickPoison(6);
        Check(tick == null && first.Life == 50 && first.Stunned == 0 && first.NextHit == 0, "spawn clears combat state");
    }

    static void CheckSkillRules()
    {
        SkillConfig fire = SkillConfig.Find(2007);
        SkillConfig drain = SkillConfig.Find(3015);
        SkillConfig cure = SkillConfig.Find(3016);
        SkillConfig summon = SkillConfig.Find(3012);
        SkillConfig alternate = SkillConfig.Find(3013);
        Check(fire.groundFire && drain.drain && cure.cure, "legacy combat behaviors");
        Check(summon.summonId == 9960010 && alternate.summonId == 9960005, "summon mapping");
        Catalog.Row source = new Catalog.Row();
        source.id = 1010;
        SkillConfig shield = new SkillConfig(source);
        Check(shield.shieldHits == 3, "default shield hits");
        source.buffDurability = 8;
        SkillConfig upgraded = new SkillConfig(source);
        Check(upgraded.shieldHits == 8 && shield.shieldHits == 3, "configured durability takes priority");
    }

    static bool Push<T>(T p) where T : class
    {
        using (var pb = new MemoryStream())
        {
            pb.WriteByte(255);
            Serializer.Serialize(pb, p);
            pb.Position = 1;
            bool result = Business.Receive(typeof(T).Name, pb);
            if (!pb.CanRead || pb.Position != pb.Length) throw new Exception("stream ownership/position");
            return result;
        }
    }
    static ItemState Item(ulong id, uint slot = 0)
    {
        return new ItemState { Id=id, Count=1, TemplateId=99, EquipSlot=slot };
    }
    static void CheckMap()
    {
        var grid = new Grid(2, 2, new byte[] { 1, 0, 0, 1 });
        Check(!grid.Free(-1, 0) && !grid.Free(2, 0), "outside grid");
        Check(grid.Path(0, 3).Count == 0, "blocked diagonal");
        var bounds = new MapBounds();
        var size = new UnityEngine.Vector2(2048, 2048);
        var tiles = bounds.Follow(size, size, 1100, 720);
        Check(tiles.xMax == 2 && tiles.yMax == 2, "last tile exclusive");
        Check(bounds.ScreenToMap(new UnityEngine.Vector2(1100, 0)) == size, "bottom right clamp");
        tiles = bounds.Follow(UnityEngine.Vector2.zero, size, 2200, 1440);
        Check(bounds.Origin == UnityEngine.Vector2.zero && bounds.Scale == 2, "top left clamp and resize");
        tiles = bounds.Follow(size, new UnityEngine.Vector2(480, 320), 1100, 720);
        Check(tiles.width == 1 && tiles.height == 1 && tiles.x == 0 && tiles.y == 0, "small map clipping");
        Check(bounds.ScreenToMap(new UnityEngine.Vector2(550, 360)) == new UnityEngine.Vector2(240, 160), "small map center");

        tiles = bounds.Follow(UnityEngine.Vector2.zero, size, 1024, 720);
        Check(tiles.xMax == 1, "exact tile boundary");
        tiles = bounds.Follow(new UnityEngine.Vector2(513, 0), size, 1024, 720);
        Check(tiles.xMax == 2, "one pixel across tile boundary");
        tiles = bounds.Follow(size, new UnityEngine.Vector2(480, 2048), 1024, 720);
        Check(bounds.Origin == new UnityEngine.Vector2(-272, 1328) && tiles.width == 1, "center only short axis");
        bounds.Follow(UnityEngine.Vector2.zero, size, 400, 300);
        Check(bounds.Scale == 0.5f && bounds.ScreenToMap(new UnityEngine.Vector2(400, 0)) == new UnityEngine.Vector2(800, 600), "minimum scale after resize");
    }

    static void Main()
    {
        CheckMap();
        Business.Reset();
        Check(!Push(new InventoryPush { Revision=1 }), "need baseline");
        Check(Push(new InventoryPush { Revision=3, Full=true, Items={Item(1),Item(2,4)} }), "inventory");
        Check(Business.Bag[1].Count==1 && Business.Equipment[4].Id==2, "indexes");
        Check(!Push(new InventoryPush { Revision=4, Items={Item(1,4)} }), "slot collision");
        Check(Business.Inventory.Revision==3 && Business.Bag.ContainsKey(1), "rollback");
        Check(Push(new InventoryPush { Revision=4, Items={Item(1,4),Item(2)} }), "swap");
        Check(Business.Bag[2].Id==2 && Business.Equipment[4].Id==1, "swap indexes");
        Check(!Push(new InventoryPush { Revision=4, Full=true }), "stale");
        Check(!Push(new InventoryPush { Revision=6, Removed={2} }), "gap");
        Check(!Push(new InventoryPush { Revision=5, Removed={2}, Items={Item(3),Item(3)} }), "duplicate");
        Check(Business.Bag.Count==1 && Business.Bag.ContainsKey(2), "no partial remove");
        Check(Push(new InventoryPush { Revision=5, Removed={2} }) && Business.Bag.Count==0, "remove");
        Check(Push(new InventoryPush { Revision=9, Full=true }) && Business.Equipment.Count==0, "resync");
        Check(Push(new TaskPush { Revision=1, Full=true, Tasks={new TaskState { Id=4, Status=2 }} }), "task");
        Check(Push(new TaskPush { Revision=2, Tasks={new TaskState { Id=4, Status=3, Progress=5, Goal=5 }} }) && Business.Tasks.Rows[4].Progress==5, "progress");
        Check(Push(new DropPush { Revision=1, Full=true, Drops={new DropState { Id=7, MapId=1, Count=3, TemplateId=2 }} }) && Business.Drops.Rows[7].Count==3, "drop");
        // Proto3 packed repeated uint64, independent of local serializer.
        Check(Business.Receive("DropPush", new MemoryStream(new byte[]{8,2,34,1,7})) && Business.Drops.Rows.Count==0, "pickup");
        Check(Push(new SkillPush { Revision=1, Full=true, Skills={new SkillState { Id=3, Level=1, ReadyMs=9000000000 }} }) && Business.Skills.Rows[3].ReadyMs==9000000000, "skill");
        double clock = 8999999.999;
        var bar = new OnlineSkills(() => clock);
        bar.Bind(Business.Skills.Rows);
        Check(bar.Check(1)!=null, "server cooldown active");
        clock = 9000000;
        Check(bar.Check(1)==null, "server cooldown boundary");
        Check(Push(new SkillPush { Revision=2, Removed={3}, Skills={
            new SkillState { Id=2016, Level=1 }, new SkillState { Id=2000, Level=1 },
            new SkillState { Id=2002, Level=1 } } }), "skill delta");
        bar.Bind(Business.Skills.Rows);
        Check(bar.Id(1)==2002 && bar.Id(2)==2016 && bar.Check(1)==null, "sorted non-basic skills");
        Check(Push(new SkillPush { Revision=3, Removed={2002,2016} }), "remove skills");
        bar.Bind(Business.Skills.Rows);
        Check(bar.Check(0)==null && bar.Check(1)!=null && bar.Id(2)==0, "clear slots");
        CheckMonsterState();
        CheckSkillArea();
        CheckSkillRules();
        var hero = new PlayerStats(100, 20);
        Check(hero.TakeDamage(500, false)==99 && hero.Alive, "nonlethal poison");
        Check(hero.Heal(150)==99 && hero.Hp==100, "heal cap");
        Check(hero.TakeDamage(long.MaxValue)==100 && !hero.Alive, "lethal damage");
        hero.Revive();
        Check(hero.Alive && hero.Mp==20 && !hero.SpendMana(21) && hero.Mp==20, "revive and mana guard");
        hero.Sync(new VitalState { Hp=12, MaxHp=80, Mp=8, MaxMp=10 });
        Check(hero.Hp==12 && hero.MaxHp==80 && hero.Mp==8 && hero.MaxMp==10, "sync vitals");
        int[] counts = { 0, 12, 11, 16 };
        for (uint job=1; job<=3; job++)
        {
            var stats = new PlayerStats(100, 20000);
            var actor = new OfflineSkills(job, stats, () => 10);
            Check(actor.Id(0)==job*1000, "normal attack");
            for (int i=0; i<SkillBar.Capacity; i++)
            {
                var row = actor.Row(i);
                Check((row!=null)==(i<counts[job]), "skill count " + job);
                if (row==null) continue;
                Check(actor.Passive(i)==(row.id==1006), "passive " + row.id);
                if (actor.Passive(i)) continue;
                stats.Revive();
                Check(stats.SpendMana(stats.MaxMp - row.mana), "setup mana");
                if (row.mana > 0)
                {
                    stats.SpendMana(1);
                    Check(actor.Check(i)!=null && !actor.Commit(i) && actor.Remaining(i)==0, "insufficient mana " + row.id);
                    stats.RegenMana(1);
                }
                Check(actor.Check(i)==null && actor.Commit(i) && stats.Mp==0, "commit " + row.id);
                Check(Math.Abs(actor.Remaining(i)-row.cdMs/1000d)<.0001, "cooldown " + row.id);
                if (row.buffType==28 || row.buffType==18)
                    Check(SkillDamage.Periodic(row,5).Amount>0, "periodic " + row.id);
                if (row.buffType==36 || row.buffType==12)
                {
                    Catalog.Row source = new Catalog.Row();
                    source.attack = 20;
                    MonsterConfig monster = new MonsterConfig(source);
                    SkillDamage blocked = actor.Receive(monster, row, 0);
                    Check(blocked.Amount < 20, "shield " + row.id);
                }
                if (row.id==3017) Check(i==15 && actor.NeedsTarget(i), "last skill");
            }
        }
        var damage=SkillDamage.FromServer(new Hit { SkillId=3015, Damage=long.MaxValue, Critical=true });
        Check(damage.Amount==long.MaxValue && damage.Critical && damage.SkillId==3015, "server damage not recalculated");
        Check(Push(new MovePush { Revision=1, Full=true, Actors={new PositionState { Id=8, MapId=2, X=-45 }} }) && Business.Positions.Rows[8].X==-45, "move");
        Check(!Push(new MovePush { Revision=2, Actors={new PositionState { Id=8, MapId=2, Direction=8 }} }) && Business.Positions.Rows[8].X==-45, "bad direction");
        Check(Push(new CombatPush { Revision=1, Full=true, Actors={new VitalState { Id=8, Hp=20, MaxHp=30 }} }), "vitals");
        Check(!Push(new CombatPush { Revision=2, Actors={new VitalState { Id=8, Hp=31, MaxHp=30 }} }) && Business.Vitals.Rows[8].Hp==20, "invalid hp");
        Check(Push(new CombatPush { Revision=2, Actors={new VitalState { Id=8, MaxHp=30 }}, Hit=new Hit { TargetId=8, Damage=20 } }) && Business.LastHit.Damage==20 && Business.Vitals.Rows[8].Hp==0, "death");
        Check(Push(new ActionRsp { Seq=6, Code=-2 }) && Business.LastResponse.Code==-2, "server rejection");
        var unknown = new MemoryStream(new byte[]{8,2});
        Check(!Business.Receive("LoginRsp",unknown) && unknown.Position==0, "unknown");
        Check(!Business.Receive("TaskPush",new MemoryStream(new byte[]{8,3,26,4,8})) && Business.Tasks.Revision==2, "truncated");
        Check(!Business.Receive("MovePush",new MemoryStream(new byte[131073])), "size");
        Business.Reset();
        Check(Business.Tasks.Revision==0 && Business.Positions.Rows.Count==0 && Business.LastHit==null && Business.LastResponse==null, "reset");
        Console.WriteLine("PASS: " + count + " gameplay checks");
    }
}
