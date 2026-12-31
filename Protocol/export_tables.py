from pathlib import Path
import csv, json

root = Path(__file__).resolve().parents[1] / 'Assets/ResourcesAB'
folder = root / 'NewCqData'
folder.mkdir(parents=True, exist_ok=True)


def records(kind):
    with (root / f'csvData/GameDBConfig/mydb_{kind}_tbl.csv').open(encoding='utf-8-sig', newline='') as src:
        for row in csv.reader(src):
            if row and row[0].isdigit():
                yield row


def numbers(row, **columns):
    return {key: int(row[index] or 0) for key, index in columns.items()}


def stats(row, attack, defense):
    def average(i):
        return (int(row[i] or 0) + int(row[i+1] or 0)) // 2
    return dict(attack=average(attack), defense=average(defense))


effects = {r[0]: r for r in records('effect_base') if r[1] == '0'}
buffs = {}
for r in records('magicbuff'):
    if r[1] == '0':
        buffs.setdefault((r[0], r[4]), r)
for kind in ('item_base', 'monster', 'magic', 'mapinfo', 'questdata'):
    result = []
    seen = set()
    for row in records(kind):
        if kind == 'magic' and row[1] == '1':
            continue
        idx = int(row[0])
        level = int(row[3]) if kind == 'magic' else 0
        if (idx, level) in seen:
            continue
        seen.add((idx, level))
        item = dict(id=idx, level=level, name=row[1 if kind == 'questdata' else 2], resource='')
        if kind == 'magic':
            item.update(numbers(row, required=7, job=12, minDamage=14, maxDamage=15, extraDamage=16,
                                monsterRate=17, mana=22, cdMs=24, targets=25, shape=26, range=27,
                                damageType=28, success=33, mode=34, intervalMs=48, monsterExtra=49,
                                priority=54, delayMs=64, selfOnly=67))
            buff = buffs.get((row[35], row[3])) or buffs.get((row[35], '1'))
            if buff:
                item.update(numbers(buff, buffType=3, buffValue=5, buffRate=6, buffMs=9, buffIntervalMs=10, buffDurability=23))
        elif kind == 'item_base':
            item['resource'] = row[26]
            if row[7] == '2':
                item.update(numbers(row, slot=13, appearance=25, sex=14, job=15, required=3, durability=29))
                effect = effects.get(row[18])
                if effect:
                    item.update(stats(effect, 5, 11))
        elif kind == 'monster':
            item.update(resource=row[5], mapName=row[1])
            if row[4] == '0':
                item.update(numbers(row, hp=9, required=8, intervalMs=38, range=37))
                item.update(stats(row, 12, 16))
        elif kind == 'mapinfo':
            item['resource'] = row[1]
        result.append(item)
    (folder / (kind + '.json')).write_text(json.dumps(dict(rows=result), ensure_ascii=False), encoding='utf8')
    print(kind, len(result))
