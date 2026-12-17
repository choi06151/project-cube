# C7·G1·G2·G3 복합 판정표 (r3 수정 후)

| 사례 | C7 | G1 | G2.missing | G3.hash | 최종 |
|---|---|---|---|---|---|
| 0 정상(중복 없음) | - | pass | pass | pass | 0 |
| 1 C7만(반복 행 중복) | unattributed | pass | pass | pass | 2 |
| 1b C7만(반복 count=2) | unattributed | pass | pass | pass | 2 |
| 2 C7+독립 G1 불일치(공개 8) | unattributed | unattributed | pass | pass | 2 |
| 3 C7+counts 누락 | unattributed | unverified | pass | pass | 2 |
| 4 C7+정상 개수의 다른 구획 소실 | unattributed | pass | fail | pass | 1 |
| 5 C7+다른 구획 G3 불일치 | unattributed | pass | pass | fail | 1 |
| 6 C7+G1 불일치+독립 G3 | unattributed | unattributed | unattributed | fail | 1 |
| 7 반복에서만 중복+최초 기록 개수 불일치(외부 반례) | unattributed | unattributed | unattributed | pass | 2 |
| 7b 최초 기록 행 중복+유일 키 수와 일치 | unattributed | pass | pass | pass | 2 |
| 7c 최초 기록 행 중복+공개 10 | unattributed | unattributed | pass | pass | 2 |

# 수정 전(r2 구현) 같은 입력

| 사례 | C7 | G1 | G2.missing | G3.hash | 최종 |
|---|---|---|---|---|---|
| 0 정상(중복 없음) | - | pass | pass | pass | 0 |
| 1 C7만(반복 행 중복) | - | pass | pass | pass | 0 |
| 1b C7만(반복 count=2) | unattributed | pass | pass | pass | 2 |
| 2 C7+독립 G1 불일치(공개 8) | - | unattributed | pass | pass | 2 |
| 3 C7+counts 누락 | - | unverified | pass | pass | 2 |
| 4 C7+정상 개수의 다른 구획 소실 | - | pass | fail | pass | 1 |
| 5 C7+다른 구획 G3 불일치 | - | pass | pass | fail | 1 |
| 6 C7+G1 불일치+독립 G3 | - | unattributed | unattributed | fail | 1 |
| 7 반복에서만 중복+최초 기록 개수 불일치(외부 반례) | unattributed | pass | fail | pass | 1 |
| 7b 최초 기록 행 중복+유일 키 수와 일치 | unattributed | pass | pass | pass | 2 |
| 7c 최초 기록 행 중복+공개 10 | unattributed | pass | pass | pass | 2 |
