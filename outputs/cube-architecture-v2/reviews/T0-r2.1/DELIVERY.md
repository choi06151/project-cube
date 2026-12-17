# T0 r2.1 전달본 안내
- 요약 보고서: `review.md`(완료 조건 판정 §0, 지적별 해결 §1, 근거 §2~§9).
- 핵심 결함 수정 확인: `selftest/logs/selftest-FAIL-legacy-r2.txt`(r2 논리 FAIL 15) → `selftest/logs/selftest-PASS-r21.txt`(r2.1 PASS 36), 분석기 `scripts/h7-align.js`, r2 수치 재현 `out/legacy-repro-*.json`, 마커별 정렬 검증 `out/alignment-*.json`, 보정 전후 비교 `compare.json`·`out/compare-stats-*.md`.
- 원본 증거(복사하지 않음): `production/evidence/20261217-094105-T0-r2/raw/r2p1-h7.json`, `r2p2-h7.json`, `r2b-*-before.json`. 해시 `raw-ref/r2-source-hashes.txt`. 재실행하려면 저장소 루트 기준 증거 폴더 `production/evidence/20261217-104014-T0-r2.1/`에서 README의 명령을 쓴다(이 전달본의 scripts는 읽기용 사본이며 상대 경로가 원본 증거 폴더 구조를 가정한다).
- 큰 파일: `out/h7-r21-*.json`(청크별 근사 값 포함, 각 약 1MB).
