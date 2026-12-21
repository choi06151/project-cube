# 직검 VFX 시트를 게임용으로 정리해 Assets/03.Art/Resources/Fx 에 쓴다. (pixelfx 로 렌더한 시트가 입력)
#
# 입력(pixelfx 체크아웃 안에서 렌더):
#   node tools/render.mjs impacts/crit-hit --sheet --opts '{"palette":G}'
#   G = ["#332a45","#a8621f","#e0a83a","#ffe27a","#f4f1e4"]  (무기 팔레트 v1 의 금색 줄 + 먹색)
# 정리: 5색 중 가장 가까운 색으로 맞추고, 알파는 0/255 만 쓴다(FloatingWeaponSprite 셰이더가 0.5 컷아웃).
# 끝의 빈 프레임(점 몇 개 남은 것 포함)은 자른다. 값은 PROVISIONAL(확정 아님).
import json, os, sys
from PIL import Image

PALETTE = [(0x33, 0x2a, 0x45), (0xa8, 0x62, 0x1f), (0xe0, 0xa8, 0x3a), (0xff, 0xe2, 0x7a), (0xf4, 0xf1, 0xe4)]
OUT = os.path.join(os.path.dirname(__file__), '..', '..', '..', '..', 'Assets', '03.Art', 'Resources', 'Fx')
JOBS = [  # (pixelfx 기록 경로, 출력 이름, 남길 최소 불투명 픽셀 수)
    ('impacts/crit-hit/crit-hit', 'HitSparkGold', 10),
]


def snap(frame):
    px = frame.load()
    opaque = 0
    for y in range(frame.height):
        for x in range(frame.width):
            r, g, b, a = px[x, y]
            if a < 128:
                px[x, y] = (0, 0, 0, 0)
                continue
            px[x, y] = min(PALETTE, key=lambda p: (p[0] - r) ** 2 + (p[1] - g) ** 2 + (p[2] - b) ** 2) + (255,)
            opaque += 1
    return opaque


def main(records):
    os.makedirs(OUT, exist_ok=True)
    for rel, name, keep_min in JOBS:
        meta = json.load(open(os.path.join(records, rel + '.json')))
        info = meta['meta']['pixelfx']
        fw, fh = info['frameSize']
        sheet = Image.open(os.path.join(records, rel + '.png')).convert('RGBA')
        frames = []
        for f in meta['frames']:
            r = f['frame']
            fr = sheet.crop((r['x'], r['y'], r['x'] + fw, r['y'] + fh))
            frames.append((fr, snap(fr)))
        last = max((i for i, (_, n) in enumerate(frames) if n >= keep_min), default=0)
        keep = [f for f, _ in frames[:last + 1]]
        cols = 5
        out = Image.new('RGBA', (cols * fw, ((len(keep) + cols - 1) // cols) * fh), (0, 0, 0, 0))
        for i, f in enumerate(keep):
            out.paste(f, ((i % cols) * fw, (i // cols) * fh))
        out.save(os.path.join(OUT, name + '.png'))
        print(name, 'frame', fw, fh, 'count', len(keep), 'fps', info['fps'], 'pivot', info['pivot'], 'sheet', out.size)


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else 'C:/Users/choi0/orca/workspaces/project-cube/pixelfx/records')
