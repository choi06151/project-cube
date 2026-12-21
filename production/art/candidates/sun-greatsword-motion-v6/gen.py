# 태양의 대검 3타 v6: v5 에서 화면 전체 연출(타격 컷·줌·암전·흔들림)을 뺀다. 무기와 동작만 남긴다. 실행: python gen.py
# 디렉터: "화면 전체의 변화는 빼고 무기 부분과 애니메이션에만 집중". PROVISIONAL(확정 아님).
import os

HERE = os.path.dirname(os.path.abspath(__file__))
V5_GEN = os.path.join(HERE, '..', 'sun-greatsword-motion-v5', 'gen.py')
with open(V5_GEN, encoding='utf-8') as handle:
    _source = handle.read()
_source = _source[:_source.index('\nimages = render(combo())')]


def _swap(old, new):
    global _source
    assert _source.count(old) == 1, old
    _source = _source.replace(old, new)


# 타격 멈춤: 화면 컷 대신 검만 희게 번쩍이고 그대로 멎는다.
_start = _source.index('        focus, scale = punch(0)')
_end = _source.index('    return images\n', _start)
_source = (_source[:_start] + '''        images.append(canvas)
        if index in film.freeze:
            flash = canvas.copy()
            flash.alpha_composite(glow(sword_layer(sword, white=WHITE), V2))
            images += [flash] * 2 + [canvas] * max(0, round(film.freeze[index] / STEP) - 2)
''' + _source[_end:])
# 모으는 동안의 발광은 암전 대신 'gather' 구간에서 켠다.
_swap("        if dim or s['trail']:\n", "        charging = any(e['kind'] == 'gather' and 0 <= t - e['t'] < e['length'] * 1000 + 300 for e in film.events)\n        if charging or s['trail']:\n")
_here = HERE
exec(_source)
HERE = _here

images_combo = combo


def combo():
    film = images_combo()
    film.events = [e for e in film.events if e['kind'] not in ('dim', 'shake')]
    return film


images = render(combo())
save_gif(os.path.join(HERE, 'attack.gif'), images, 3)
print(len(images) * STEP, 'ms')
keys = Image.new('RGBA', (W * 6, H * 3 + 8), INK)
for i in range(18):
    keys.paste(images[min(len(images) - 1, 40 + i * (len(images) - 100) // 17)], ((i % 6) * W, (i // 6) * (H + 4)))
keys.save(os.path.join(HERE, 'keyframes.png'))
