"""Desktop entry point for the restored game. The legacy launcher is archived in tools."""
from pathlib import Path
import subprocess, sys
if __name__=="__main__":
    game=Path(__file__).resolve().parent/'Этерия'
    raise SystemExit(subprocess.call([str(game/'runtime'/'python.exe'),'-B','-X','utf8',str(game/'main.py'),*sys.argv[1:]],cwd=game))
