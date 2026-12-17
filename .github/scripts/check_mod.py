"""Checks a Northstar mod folder before it is packaged.

- mod.json parses and has the fields Northstar needs
- the version is MAJOR.MINOR.PATCH
- every script listed in mod.json exists and says where it runs
- every .nut file on disk is listed in mod.json, so none is silently left out

Usage: python check_mod.py [mod folder]   (default: mods/Rankfall)
"""

import json
import re
import sys
from pathlib import Path

REQUIRED_FIELDS = ("Name", "Description", "Version")


def check(mod_dir: Path) -> list[str]:
    try:
        manifest = json.loads((mod_dir / "mod.json").read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as exc:
        return [f"mod.json: {exc}"]

    errors = [f"mod.json: missing '{field}'" for field in REQUIRED_FIELDS if field not in manifest]

    version = str(manifest.get("Version", ""))
    if not re.fullmatch(r"\d+\.\d+\.\d+", version):
        errors.append(f"mod.json: Version '{version}' is not MAJOR.MINOR.PATCH")

    scripts_dir = mod_dir / "mod" / "scripts" / "vscripts"
    listed: set[str] = set()
    for index, script in enumerate(manifest.get("Scripts", [])):
        path = script.get("Path")
        if not path:
            errors.append(f"Scripts[{index}]: missing 'Path'")
            continue
        listed.add(path)
        if not script.get("RunOn"):
            errors.append(f"Scripts[{index}] ({path}): missing 'RunOn'")
        if not (scripts_dir / path).is_file():
            errors.append(f"Scripts[{index}]: {path} does not exist under {scripts_dir}")

    on_disk = (
        {p.relative_to(scripts_dir).as_posix() for p in scripts_dir.rglob("*.nut")}
        if scripts_dir.is_dir()
        else set()
    )
    errors += [f"{path} is not listed in mod.json Scripts" for path in sorted(on_disk - listed)]

    if not errors:
        print(f"{manifest['Name']} {version}: OK ({len(listed)} scripts)")
    return errors


def main() -> int:
    mod_dir = Path(sys.argv[1] if len(sys.argv) > 1 else "mods/Rankfall")
    errors = check(mod_dir)
    for error in errors:
        print(f"error: {error}")
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
