"""Check ItemCatalog.cs against the installed game's four inventory filter buttons.

Run with the gallery's UnityPy-enabled Python and pass the game's installation
directory. Use --emit to print the regenerated C# catalog rows in catalog order.
"""
import argparse
from collections import Counter
from pathlib import Path
import re

import UnityPy


BUTTONS = {1: "攻击", 12: "远程攻击", 4: "格挡", 2: "回复"}
ROW = re.compile(r'( *new CatalogEntry\("([^"]+)","[^"]*","[^"]*",-?\d+,-?\d+)((?:,"[^"]+")*)\),')
CATALOG = Path(__file__).resolve().parents[1] / "ItemCatalog.cs"


def bundle(directory, pattern):
    path, = directory.glob(pattern)
    return UnityPy.load(str(path))


def indexed_records(rows, field):
    by_key = {}
    for row in rows:
        key = row[field]
        if key:
            by_key.setdefault(key, []).append(row)
    return by_key


def check_buttons(directory):
    for pattern in ("startupuiinitialdependencies_assets_all_*.bundle", "defaultlocalgroup_assets__*.bundle"):
        instances = 0
        for obj in bundle(directory, pattern).objects:
            if obj.type.name != "MonoBehaviour" or not obj.serialized_type.node:
                continue
            fields = {node.m_Name for node in obj.serialized_type.node.m_Children}
            for field in fields.intersection({"actionFilters", "actionFilterOptions"}):
                buttons = [b["actionType"] for b in obj.read_typetree()[field]]
                if buttons != list(BUTTONS):
                    raise ValueError(f"Filter button definitions changed in {pattern}: {buttons}")
                instances += 1
        if not instances:
            raise ValueError(f"No inventory filter buttons in {pattern}")


def item_filters(item, action_sets):
    inline = item["battleActionSetData"]
    if item["actions"] or inline["actionNames"] or inline["exEffects"]:
        raise ValueError(f'Additional inline actions require review: {item["resourceName"]}')
    if not item["battleActionSet"]:
        return []
    actions, = action_sets[item["battleActionSet"]]
    action_ids = set(actions["actionNames"])
    effect_rows = zip(actions["exEffects"], actions["exEffectOptions"], actions["exConditions"], strict=True)
    gains_block = any(name == "gainState" and option.strip().lower() == "block" and condition != 45
                      for name, option, condition in effect_rows)
    # ItemCardSearchUtility groups blockOrder with block and
    # regeneration with heal. Its gainState option comparison uses the whole value.
    if 41 in action_ids or gains_block:
        action_ids.add(4)
    if 32 in action_ids:
        action_ids.add(2)
    return [label for button, label in BUTTONS.items() if button in action_ids]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game_root", type=Path)
    parser.add_argument("--emit", action="store_true", help="print regenerated catalog rows")
    args = parser.parse_args()
    directory = args.game_root / "Annihilated_Data/StreamingAssets/aa/StandaloneWindows64"
    check_buttons(directory)
    tables = bundle(directory, "startupdata_assets_all_*.bundle").container
    items = indexed_records(tables["Assets/Scripts/Data/ItemDataBase.asset"].read_typetree()["datas"], "resourceName")
    sets = indexed_records(tables["Assets/Scripts/Data/ActionSetDataBase.asset"].read_typetree()["datas"], "name")
    catalog = list(ROW.finditer(CATALOG.read_text(encoding="utf-8-sig")))
    resources = {row[2] for row in catalog}
    if len(catalog) != len(resources) or resources != set(items):
        raise ValueError(f"Catalog resource names differ from the game: {resources.symmetric_difference(items)}")
    stats = Counter()
    different = []
    for row in catalog:
        item, = items[row[2]]
        filters = item_filters(item, sets)
        stats.update(filters or ["其他"])
        if len(filters) > 1:
            stats["多分类"] += 1
        generated = row[1] + "".join(f',"{label}"' for label in filters) + "),"
        if args.emit:
            print(generated)
        elif generated != row[0]:
            different.append(row[2])
    if not args.emit:
        if different:
            raise ValueError("Category mismatch: " + ", ".join(different))
        print(f"全部 {len(catalog)}", *(f"{k} {stats[k]}" for k in [*BUTTONS.values(), "其他", "多分类"]))


if __name__ == "__main__":
    main()
