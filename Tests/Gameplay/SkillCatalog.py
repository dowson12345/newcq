"""Build a Mono test fixture without initializing Unity's AssetMgr."""
import json
import sys
from pathlib import Path

catalog = Path('Assets/Scripts/Game/Logic/NewCq/Catalog.cs').read_text(encoding='utf-8-sig')
header = catalog[:catalog.index('[Serializable] class Table')]
rows = json.loads(Path('Assets/ResourcesAB/NewCqData/magic.json').read_text(encoding='utf-8'))['rows']
with Path(sys.argv[1]).open('w', encoding='utf-8') as out:
    print(header, 'static readonly Row[] rows = {', file=out)
    for row in rows:
        if row['level'] == 1 and 1000 <= row['id'] < 4000:
            values = ', '.join(f'{key}={json.dumps(value)}' for key, value in row.items())
            print('new Row {', values, '},', file=out)
    print('''};
        public static IEnumerable<Row> All(string table) => rows;
        public static Row Find(string table, uint id, int level=0) =>
            Array.Find(rows, r => r.id == id && r.level == level);
    }
}''', file=out)
