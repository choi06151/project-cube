# 변경 파일과 SHA256 (T2 1회차, 2단계 최종)

## 게임 코드(Assets/02.Scripts/WorldSelect) — 변경 전 → 변경 후
```
DetailWorld.BiomeProps.cs  pre=4ce2087351a7e8e1 post=6c4802848b5ec9ad
DetailWorld.CaveDecor.cs  pre=97781b6ce4c4b6cf post=787f4093682bdbbc
DetailWorld.ChunkVoxels.cs  pre=bea18499bf2faaad post=2b2a3730d8d5a988
DetailWorld.Clumps.cs  pre=e543fc8de70d7217 post=95b9885a451f846f
DetailWorld.Collision.cs  pre=92e7b8d5e7f1d184 post=b1fdff862e8e3212
DetailWorld.Litter.cs  pre=9a395e61334b5d30 post=ee031ff142f85232
DetailWorld.PropShadow.cs  pre=90a7eb02d20f625b post=95c4ddf91745ad25
DetailWorld.SetPieces.cs  pre=0f48eaa56d85c374 post=23e51e77eec3878b
DetailWorld.Trees.cs  pre=82546a319c442c6a post=7f091fb510c33fee
DetailWorld.cs  pre=7855294033cdf08c post=a5ddc32d037c7bae
```

## 검증 도구·문서(Assets 밖)
```
f8dd24b2de7b14e6  tools/collectors/run-t2.ps1
b0d5d5e3d329d355  tools/collectors/t2-suite.cs
03d9d63647c3091c  tools/collectors/screen-collector-t2.cs
490434237e552963  tools/a2/rules/architecture-rules.json
730572c2248ada44  docs/architecture.md
e53ee3bee082e858  docs/harness/a2-checks.md
616e7e0018c0906f  production/evidence/20261217-2020-T2-r1/tools/eval-pre-post.js
2f2cea56008aaabe  production/evidence/20261217-2020-T2-r1/tools/cmp-v1-v2.js
```

## git diff --stat (Assets)
```
 .../WorldSelect/DetailWorld.BiomeProps.cs          |   8 +-
 .../WorldSelect/DetailWorld.CaveDecor.cs           |   5 -
 .../WorldSelect/DetailWorld.ChunkVoxels.cs         |   7 +-
 .../02.Scripts/WorldSelect/DetailWorld.Clumps.cs   |   2 +-
 .../WorldSelect/DetailWorld.Collision.cs           | 135 +++++++++++----------
 .../02.Scripts/WorldSelect/DetailWorld.Litter.cs   |   2 +-
 .../WorldSelect/DetailWorld.PropShadow.cs          |   2 +-
 .../WorldSelect/DetailWorld.SetPieces.cs           |  12 +-
 Assets/02.Scripts/WorldSelect/DetailWorld.Trees.cs |   6 +-
 Assets/02.Scripts/WorldSelect/DetailWorld.cs       | 109 +++++++++--------
 10 files changed, 148 insertions(+), 140 deletions(-)
```

## 2회차 추가(검증 도구만, `Assets/` 변경 없음)
- 수정: `tools/collectors/t2-suite.cs`(late 단계 마감 0), `tools/collectors/run-t2.ps1`(`-Modes`, `-SuiteFile`)
- 신규: `tools/collectors/{t2-suite2.cs,t2-move.cs,t2-move-pick.cs,helper-pick.cs,helper-shot.cs,helper-height.cs,run-t2-move.ps1}`, `tools/eval-{inter-valid,buf2,move,shots}.js`
- 증거: `r2-late/`, `r2-move/`, `r2-move-trial/`
