"""무기 19종 시제품을 게임 자원으로 내보낸다. 실행: python export.py [이름 …] [--preview 폴더]

기획(docs/design/정예-주무기-상세기획.md §2~3)의 동작을 한 벌씩 먼저 만든 것이다. 이름이 없으면 모두, 여러 개면 나눠서 동시에 굽는다.
"""
import os
import subprocess
import sys

import weapons_a
import weapons_b
from engine import export, palette, preview_sheet

BUILD = {make.__name__: make for make in weapons_a.ALL + weapons_b.ALL}
WORKERS = 6


def bake(name, folder):
    made = BUILD[name]()
    palette(made.colour)
    sheets = export(made, preview='ES' if folder else None)
    if folder:
        preview_sheet(made, sheets, os.path.join(folder, f'{name}.png'))


def main():
    args = sys.argv[1:]
    folder = args[args.index('--preview') + 1] if '--preview' in args else None
    names = [a for a in args if a in BUILD] or list(BUILD)
    if len(names) == 1:
        bake(names[0], folder)
        return
    waiting, running, failed = list(names), [], []
    while waiting or running:
        while waiting and len(running) < WORKERS:
            name = waiting.pop(0)
            running.append((name, subprocess.Popen([sys.executable, os.path.abspath(__file__), name] + (['--preview', folder] if folder else []))))
        name, job = running.pop(0)
        if job.wait():
            failed.append(name)
    if failed:
        sys.exit('실패: ' + ', '.join(failed))


if __name__ == '__main__':
    main()
