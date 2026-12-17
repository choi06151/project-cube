# T1 전 기준선 평가 (20261217-1520-T1-pre-baseline)

## 1. P0 수집기 자체 검증 B1~B8 (판정기: tools/a2/lib/collision.js judgeCollisionBaseline)
### 기준점 A · 세션 K1 (기준 실행=cycle1, 반복=cycle2~4) → 종료 코드 0
| B | 판정 | 근거 검사 |
|---|---|---|
| B1 접근 경로 해석 | PASS | B1.access:pass(접근 경로(읽기 전용 리플렉션) 해석) |
| B2 인자=게임 강제 경로 | PASS | B2.args:pass(수집 인자 = 게임 강제 경로 인자(underground=_covered, budget=64, ms=0)) |
| B3 대상 월드·면 | PASS | B3.world:pass(대상 월드·면 일치) |
| B4 Clear 직후 개수 0 | PASS | B4.clearPost:pass(Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)) |
| B5 UpdateCollision 정상 반환 | PASS | B5.updateReturned:pass(UpdateCollision 이 예외 없이 반환) |
| B6 키 집합·개수 일치 | PASS | B6.formula:pass(관찰 키 = 산식 키)<br>B6.counts:pass(키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수)<br>B6.expectedKeys:pass(예상 키 집합·개수 필드 유효)<br>B6.duplicateKeys:pass(복합 키 유일) |
| B7 객체·Collider·메시·증거 | PASS | B0.collector:pass(수집기 식별(sha))<br>B7.objects:pass(구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0(인덱스%3=0))<br>B7.evidence:pass(meshLocalHash·localToWorld·G7 인자(full·low=정수·undergroundArg)·정점/인덱스 수 유효)<br>B7.g7Reachable:pass(빌드 인자가 실제 생성 경로(지상 -1/지하 ≥0)와 일치) |
| B8 3회 결정성 | PASS | B8.determinism:pass(같은 HEAD 3회 키·meshLocalHash·localToWorld 동일)<br>B8.collectorSha:pass(기준 실행·반복 모두 같은 수집기 SHA-256)<br>B8.repeat[0]:pass<br>B8.repeat[1]:pass<br>B8.repeat[2]:pass |

### 기준점 A · 세션 K2 (기준 실행=cycle1, 반복=cycle2~4) → 종료 코드 0
| B | 판정 | 근거 검사 |
|---|---|---|
| B1 접근 경로 해석 | PASS | B1.access:pass(접근 경로(읽기 전용 리플렉션) 해석) |
| B2 인자=게임 강제 경로 | PASS | B2.args:pass(수집 인자 = 게임 강제 경로 인자(underground=_covered, budget=64, ms=0)) |
| B3 대상 월드·면 | PASS | B3.world:pass(대상 월드·면 일치) |
| B4 Clear 직후 개수 0 | PASS | B4.clearPost:pass(Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)) |
| B5 UpdateCollision 정상 반환 | PASS | B5.updateReturned:pass(UpdateCollision 이 예외 없이 반환) |
| B6 키 집합·개수 일치 | PASS | B6.formula:pass(관찰 키 = 산식 키)<br>B6.counts:pass(키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수)<br>B6.expectedKeys:pass(예상 키 집합·개수 필드 유효)<br>B6.duplicateKeys:pass(복합 키 유일) |
| B7 객체·Collider·메시·증거 | PASS | B0.collector:pass(수집기 식별(sha))<br>B7.objects:pass(구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0(인덱스%3=0))<br>B7.evidence:pass(meshLocalHash·localToWorld·G7 인자(full·low=정수·undergroundArg)·정점/인덱스 수 유효)<br>B7.g7Reachable:pass(빌드 인자가 실제 생성 경로(지상 -1/지하 ≥0)와 일치) |
| B8 3회 결정성 | PASS | B8.determinism:pass(같은 HEAD 3회 키·meshLocalHash·localToWorld 동일)<br>B8.collectorSha:pass(기준 실행·반복 모두 같은 수집기 SHA-256)<br>B8.repeat[0]:pass<br>B8.repeat[1]:pass<br>B8.repeat[2]:pass |

### 기준점 B · 세션 K1 (기준 실행=cycle1, 반복=cycle2~4) → 종료 코드 0
| B | 판정 | 근거 검사 |
|---|---|---|
| B1 접근 경로 해석 | PASS | B1.access:pass(접근 경로(읽기 전용 리플렉션) 해석) |
| B2 인자=게임 강제 경로 | PASS | B2.args:pass(수집 인자 = 게임 강제 경로 인자(underground=_covered, budget=64, ms=0)) |
| B3 대상 월드·면 | PASS | B3.world:pass(대상 월드·면 일치) |
| B4 Clear 직후 개수 0 | PASS | B4.clearPost:pass(Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)) |
| B5 UpdateCollision 정상 반환 | PASS | B5.updateReturned:pass(UpdateCollision 이 예외 없이 반환) |
| B6 키 집합·개수 일치 | PASS | B6.formula:pass(관찰 키 = 산식 키)<br>B6.counts:pass(키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수)<br>B6.expectedKeys:pass(예상 키 집합·개수 필드 유효)<br>B6.duplicateKeys:pass(복합 키 유일) |
| B7 객체·Collider·메시·증거 | PASS | B0.collector:pass(수집기 식별(sha))<br>B7.objects:pass(구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0(인덱스%3=0))<br>B7.evidence:pass(meshLocalHash·localToWorld·G7 인자(full·low=정수·undergroundArg)·정점/인덱스 수 유효)<br>B7.g7Reachable:pass(빌드 인자가 실제 생성 경로(지상 -1/지하 ≥0)와 일치) |
| B8 3회 결정성 | PASS | B8.determinism:pass(같은 HEAD 3회 키·meshLocalHash·localToWorld 동일)<br>B8.collectorSha:pass(기준 실행·반복 모두 같은 수집기 SHA-256)<br>B8.repeat[0]:pass<br>B8.repeat[1]:pass<br>B8.repeat[2]:pass |

### 기준점 B · 세션 K2 (기준 실행=cycle1, 반복=cycle2~4) → 종료 코드 0
| B | 판정 | 근거 검사 |
|---|---|---|
| B1 접근 경로 해석 | PASS | B1.access:pass(접근 경로(읽기 전용 리플렉션) 해석) |
| B2 인자=게임 강제 경로 | PASS | B2.args:pass(수집 인자 = 게임 강제 경로 인자(underground=_covered, budget=64, ms=0)) |
| B3 대상 월드·면 | PASS | B3.world:pass(대상 월드·면 일치) |
| B4 Clear 직후 개수 0 | PASS | B4.clearPost:pass(Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)) |
| B5 UpdateCollision 정상 반환 | PASS | B5.updateReturned:pass(UpdateCollision 이 예외 없이 반환) |
| B6 키 집합·개수 일치 | PASS | B6.formula:pass(관찰 키 = 산식 키)<br>B6.counts:pass(키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수)<br>B6.expectedKeys:pass(예상 키 집합·개수 필드 유효)<br>B6.duplicateKeys:pass(복합 키 유일) |
| B7 객체·Collider·메시·증거 | PASS | B0.collector:pass(수집기 식별(sha))<br>B7.objects:pass(구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0(인덱스%3=0))<br>B7.evidence:pass(meshLocalHash·localToWorld·G7 인자(full·low=정수·undergroundArg)·정점/인덱스 수 유효)<br>B7.g7Reachable:pass(빌드 인자가 실제 생성 경로(지상 -1/지하 ≥0)와 일치) |
| B8 3회 결정성 | PASS | B8.determinism:pass(같은 HEAD 3회 키·meshLocalHash·localToWorld 동일)<br>B8.collectorSha:pass(기준 실행·반복 모두 같은 수집기 SHA-256)<br>B8.repeat[0]:pass<br>B8.repeat[1]:pass<br>B8.repeat[2]:pass |

### 기준점 C · 세션 K1 (기준 실행=cycle1, 반복=cycle2~4) → 종료 코드 0
| B | 판정 | 근거 검사 |
|---|---|---|
| B1 접근 경로 해석 | PASS | B1.access:pass(접근 경로(읽기 전용 리플렉션) 해석) |
| B2 인자=게임 강제 경로 | PASS | B2.args:pass(수집 인자 = 게임 강제 경로 인자(underground=_covered, budget=64, ms=0)) |
| B3 대상 월드·면 | PASS | B3.world:pass(대상 월드·면 일치) |
| B4 Clear 직후 개수 0 | PASS | B4.clearPost:pass(Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)) |
| B5 UpdateCollision 정상 반환 | PASS | B5.updateReturned:pass(UpdateCollision 이 예외 없이 반환) |
| B6 키 집합·개수 일치 | PASS | B6.formula:pass(관찰 키 = 산식 키)<br>B6.counts:pass(키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수)<br>B6.expectedKeys:pass(예상 키 집합·개수 필드 유효)<br>B6.duplicateKeys:pass(복합 키 유일) |
| B7 객체·Collider·메시·증거 | PASS | B0.collector:pass(수집기 식별(sha))<br>B7.objects:pass(구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0(인덱스%3=0))<br>B7.evidence:pass(meshLocalHash·localToWorld·G7 인자(full·low=정수·undergroundArg)·정점/인덱스 수 유효)<br>B7.g7Reachable:pass(빌드 인자가 실제 생성 경로(지상 -1/지하 ≥0)와 일치) |
| B8 3회 결정성 | PASS | B8.determinism:pass(같은 HEAD 3회 키·meshLocalHash·localToWorld 동일)<br>B8.collectorSha:pass(기준 실행·반복 모두 같은 수집기 SHA-256)<br>B8.repeat[0]:pass<br>B8.repeat[1]:pass<br>B8.repeat[2]:pass |

### 기준점 C · 세션 K2 (기준 실행=cycle1, 반복=cycle2~4) → 종료 코드 0
| B | 판정 | 근거 검사 |
|---|---|---|
| B1 접근 경로 해석 | PASS | B1.access:pass(접근 경로(읽기 전용 리플렉션) 해석) |
| B2 인자=게임 강제 경로 | PASS | B2.args:pass(수집 인자 = 게임 강제 경로 인자(underground=_covered, budget=64, ms=0)) |
| B3 대상 월드·면 | PASS | B3.world:pass(대상 월드·면 일치) |
| B4 Clear 직후 개수 0 | PASS | B4.clearPost:pass(Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)) |
| B5 UpdateCollision 정상 반환 | PASS | B5.updateReturned:pass(UpdateCollision 이 예외 없이 반환) |
| B6 키 집합·개수 일치 | PASS | B6.formula:pass(관찰 키 = 산식 키)<br>B6.counts:pass(키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수)<br>B6.expectedKeys:pass(예상 키 집합·개수 필드 유효)<br>B6.duplicateKeys:pass(복합 키 유일) |
| B7 객체·Collider·메시·증거 | PASS | B0.collector:pass(수집기 식별(sha))<br>B7.objects:pass(구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0(인덱스%3=0))<br>B7.evidence:pass(meshLocalHash·localToWorld·G7 인자(full·low=정수·undergroundArg)·정점/인덱스 수 유효)<br>B7.g7Reachable:pass(빌드 인자가 실제 생성 경로(지상 -1/지하 ≥0)와 일치) |
| B8 3회 결정성 | PASS | B8.determinism:pass(같은 HEAD 3회 키·meshLocalHash·localToWorld 동일)<br>B8.collectorSha:pass(기준 실행·반복 모두 같은 수집기 SHA-256)<br>B8.repeat[0]:pass<br>B8.repeat[1]:pass<br>B8.repeat[2]:pass |

## 2. 결정성(전 필드 비교: 세션 내 4회 · 세션 간 K1↔K2 · 자연 상태↔강제 수집)
| 기준점 | K1 4회 | K2 4회 | K1↔K2 | 자연(K1 수집 전)↔강제 | 자연(K2)↔강제 | 키 수 | covered |
|---|---|---|---|---|---|---|---|
| A | 동일 | 동일 | 동일 | 동일 | 동일 | 9 | true |
| B | 동일 | 동일 | 동일 | 동일 | 동일 | 9 | true |
| C | 동일 | 동일 | 동일 | 동일 | 동일 | 9 | true |

(자연↔강제 비교에서 undergroundArg 는 자연 관찰에 호출 인자가 없어 강제 수집 값으로 맞춰 비교했다.)

### 2.1 자연 충돌 상태의 세션 간 동일성(N1·N2·K1·K2 의 강제 수집 전 읽기 전용 관찰)과 low 의 게임 소스 산식 대조
| 기준점 | 자연 상태 4세션 | 키 수 | 자연 키 = 산식 키 | rows.low 전부 = 소스 산식(wantedLow) | low 값 | 게임 상수(읽기) |
|---|---|---|---|---|---|---|
| A | 동일 | 9 | 일치 | 일치 | 2288 | {"CaveCollisionDepth":28,"CaveCollisionBucket":16,"SurfaceCollisionRadius":2,"CaveCollisionRadius":1,"ChunkSize":16,"Refine":2} |
| B | 동일 | 9 | 일치 | 일치 | 2288 | {"CaveCollisionDepth":28,"CaveCollisionBucket":16,"SurfaceCollisionRadius":2,"CaveCollisionRadius":1,"ChunkSize":16,"Refine":2} |
| C | 동일 | 9 | 일치 | 일치 | 2272 | {"CaveCollisionDepth":28,"CaveCollisionBucket":16,"SurfaceCollisionRadius":2,"CaveCollisionRadius":1,"ChunkSize":16,"Refine":2} |

## 3. meshLocalHash 교차 검증(Unity C# 수집기 값 ↔ 덤프한 정점·인덱스를 JS 기준 구현 hash.js 로 재계산)
| 기준점 | 덤프 청크 수 | 일치 | 불일치 |
|---|---|---|---|
| A | 9 | 9 | 0 |
| B | 9 | 9 | 0 |
| C | 9 | 9 | 0 |

## 4. 실제 기준선 자기 비교(P1 judgeCollisionChanged: 기준=K1 cycle1, 변경 후 자리=K2 cycle1 + 반복 기록)
| 기준점 | 종료 코드 | FAIL·미검증 검사 | 실행된 검사 |
|---|---|---|---|
| A | 0 | - | 11 |
| B | 0 | - | 11 |
| C | 0 | - | 11 |

## 5. 실제 데이터 기반 충돌 반례(원본 기준선 복사본에 단일 필드 변조; 원본 불변)
| ID | 반례 | 기준점 | 기대 코드 | 실제 | 필수 검사 | 결과 |
|---|---|---|---|---|---|---|
| CX01 | meshLocalHash 1자리 변경 | A | 1 | 1 | G3.meshLocalHash:fail | OK |
| CX01 | meshLocalHash 1자리 변경 | B | 1 | 1 | G3.meshLocalHash:fail | OK |
| CX01 | meshLocalHash 1자리 변경 | C | 1 | 1 | G3.meshLocalHash:fail | OK |
| CX02 | localToWorld 회전 성분 1개 변경 | A | 1 | 1 | G3.localToWorld:fail | OK |
| CX02 | localToWorld 회전 성분 1개 변경 | B | 1 | 1 | G3.localToWorld:fail | OK |
| CX02 | localToWorld 회전 성분 1개 변경 | C | 1 | 1 | G3.localToWorld:fail | OK |
| CX03 | localToWorld 이동 성분(m03) 변경 | A | 1 | 1 | G3.localToWorld:fail | OK |
| CX03 | localToWorld 이동 성분(m03) 변경 | B | 1 | 1 | G3.localToWorld:fail | OK |
| CX03 | localToWorld 이동 성분(m03) 변경 | C | 1 | 1 | G3.localToWorld:fail | OK |
| CX04 | full 반전 | A | 1 | 1 | G3.full:fail | OK |
| CX04 | full 반전 | B | 1 | 1 | G3.full:fail | OK |
| CX04 | full 반전 | C | 1 | 1 | G3.full:fail | OK |
| CX05 | low +16 | A | 1 | 1 | G3.low:fail | OK |
| CX05 | low +16 | B | 1 | 1 | G3.low:fail | OK |
| CX05 | low +16 | C | 1 | 1 | G3.low:fail | OK |
| CX06 | undergroundArg 반전 | A | 1 | 1 | G3.undergroundArg:fail | OK |
| CX06 | undergroundArg 반전 | B | 1 | 1 | G3.undergroundArg:fail | OK |
| CX06 | undergroundArg 반전 | C | 1 | 1 | G3.undergroundArg:fail | OK |
| CX07 | vertexCount +1 | A | 1 | 1 | G3.vertexCount:fail | OK |
| CX07 | vertexCount +1 | B | 1 | 1 | G3.vertexCount:fail | OK |
| CX07 | vertexCount +1 | C | 1 | 1 | G3.vertexCount:fail | OK |
| CX08 | indexCount +3 | A | 1 | 1 | G3.indexCount:fail | OK |
| CX08 | indexCount +3 | B | 1 | 1 | G3.indexCount:fail | OK |
| CX08 | indexCount +3 | C | 1 | 1 | G3.indexCount:fail | OK |
| CX09 | 구획 1개 소실(개수 필드도 일관되게 감소) | A | 1 | 1 | G2.missingKeys:fail | OK |
| CX09 | 구획 1개 소실(개수 필드도 일관되게 감소) | B | 1 | 1 | G2.missingKeys:fail | OK |
| CX09 | 구획 1개 소실(개수 필드도 일관되게 감소) | C | 1 | 1 | G2.missingKeys:fail | OK |
| CX10 | 구획 1개만 소실(개수 필드는 그대로: 불일치) | A | 2 | 2 | G1.countConsistency:unattributed | OK |
| CX10 | 구획 1개만 소실(개수 필드는 그대로: 불일치) | B | 2 | 2 | G1.countConsistency:unattributed | OK |
| CX10 | 구획 1개만 소실(개수 필드는 그대로: 불일치) | C | 2 | 2 | G1.countConsistency:unattributed | OK |
| CX11 | 추가 구획(개수 일관) | A | 1 | 1 | G2.extraKeys:fail | OK |
| CX11 | 추가 구획(개수 일관) | B | 1 | 1 | G2.extraKeys:fail | OK |
| CX11 | 추가 구획(개수 일관) | C | 1 | 1 | G2.extraKeys:fail | OK |
| CX12 | MeshCollider 없음(hasCollider=false) | A | 1 | 1 | G3.meshCollider:fail | OK |
| CX12 | MeshCollider 없음(hasCollider=false) | B | 1 | 1 | G3.meshCollider:fail | OK |
| CX12 | MeshCollider 없음(hasCollider=false) | C | 1 | 1 | G3.meshCollider:fail | OK |
| CX13 | sharedMesh=null | A | 1 | 1 | G3.sharedMesh:fail | OK |
| CX13 | sharedMesh=null | B | 1 | 1 | G3.sharedMesh:fail | OK |
| CX13 | sharedMesh=null | C | 1 | 1 | G3.sharedMesh:fail | OK |
| CX14 | 빈 메시(정점·인덱스 0) | A | 1 | 1 | G3.emptyMesh:fail | OK |
| CX14 | 빈 메시(정점·인덱스 0) | B | 1 | 1 | G3.emptyMesh:fail | OK |
| CX14 | 빈 메시(정점·인덱스 0) | C | 1 | 1 | G3.emptyMesh:fail | OK |
| CX15 | 같은 키 행 중복(C7) | A | 2 | 2 | C7.duplicateAfterFilter:unattributed | OK |
| CX15 | 같은 키 행 중복(C7) | B | 2 | 2 | C7.duplicateAfterFilter:unattributed | OK |
| CX15 | 같은 키 행 중복(C7) | C | 2 | 2 | C7.duplicateAfterFilter:unattributed | OK |
| CX16 | 수집기 SHA-256 다름(유효 형식) | A | 2 | 2 | C1.collectorSha:unverified<br>G.*:notrun | OK |
| CX16 | 수집기 SHA-256 다름(유효 형식) | B | 2 | 2 | C1.collectorSha:unverified<br>G.*:notrun | OK |
| CX16 | 수집기 SHA-256 다름(유효 형식) | C | 2 | 2 | C1.collectorSha:unverified<br>G.*:notrun | OK |
| CX17 | 수집 인자 budget=32 | A | 2 | 2 | C3.args:unverified | OK |
| CX17 | 수집 인자 budget=32 | B | 2 | 2 | C3.args:unverified | OK |
| CX17 | 수집 인자 budget=32 | C | 2 | 2 | C3.args:unverified | OK |
| CX18 | updateReturned=false | A | 2 | 2 | C5.updateReturned:untriggered | OK |
| CX18 | updateReturned=false | B | 2 | 2 | C5.updateReturned:untriggered | OK |
| CX18 | updateReturned=false | C | 2 | 2 | C5.updateReturned:untriggered | OK |
| CX19 | 대상 월드·면 불일치 | A | 2 | 2 | C4.world:unverified | OK |
| CX19 | 대상 월드·면 불일치 | B | 2 | 2 | C4.world:unverified | OK |
| CX19 | 대상 월드·면 불일치 | C | 2 | 2 | C4.world:unverified | OK |
| CX20 | 메시 읽기 불가(readable=false) | A | 2 | 2 | C6.readable:unverified | OK |
| CX20 | 메시 읽기 불가(readable=false) | B | 2 | 2 | C6.readable:unverified | OK |
| CX20 | 메시 읽기 불가(readable=false) | C | 2 | 2 | C6.readable:unverified | OK |
| CX21 | 필수 증거 누락(meshLocalHash 필드 삭제) | A | 2 | 2 | C8.rowEvidence:unverified | OK |
| CX21 | 필수 증거 누락(meshLocalHash 필드 삭제) | B | 2 | 2 | C8.rowEvidence:unverified | OK |
| CX21 | 필수 증거 누락(meshLocalHash 필드 삭제) | C | 2 | 2 | C8.rowEvidence:unverified | OK |
| CX22 | 필수 증거 누락 + 다른 구획 독립 회귀 동시(localToWorld) | A | 1 | 1 | C8.rowEvidence:unverified<br>G3.localToWorld:fail | OK |
| CX22 | 필수 증거 누락 + 다른 구획 독립 회귀 동시(localToWorld) | B | 1 | 1 | C8.rowEvidence:unverified<br>G3.localToWorld:fail | OK |
| CX22 | 필수 증거 누락 + 다른 구획 독립 회귀 동시(localToWorld) | C | 1 | 1 | C8.rowEvidence:unverified<br>G3.localToWorld:fail | OK |
| CX23 | 필수 증거 누락 + 다른 구획 meshLocalHash 변경 동시 | A | 1 | 1 | C8.rowEvidence:unverified<br>G3.meshLocalHash:fail | OK |
| CX23 | 필수 증거 누락 + 다른 구획 meshLocalHash 변경 동시 | B | 1 | 1 | C8.rowEvidence:unverified<br>G3.meshLocalHash:fail | OK |
| CX23 | 필수 증거 누락 + 다른 구획 meshLocalHash 변경 동시 | C | 1 | 1 | C8.rowEvidence:unverified<br>G3.meshLocalHash:fail | OK |
| CX24 | Clear 직후 개수≠0 | A | 1 | 1 | G0.clearPost:fail | OK |
| CX24 | Clear 직후 개수≠0 | B | 1 | 1 | G0.clearPost:fail | OK |
| CX24 | Clear 직후 개수≠0 | C | 1 | 1 | G0.clearPost:fail | OK |
| CX25 | 필수 증거 누락 + 독립 회귀가 같은 키(해시 필드 삭제 vs 해시 변경은 한 필드에서 공존 불가: 누락이 우선) | A | 1 | 1 | C8.rowEvidence:unverified<br>G3.meshLocalHash:fail | OK |
| CX25 | 필수 증거 누락 + 독립 회귀가 같은 키(해시 필드 삭제 vs 해시 변경은 한 필드에서 공존 불가: 누락이 우선) | B | 1 | 1 | C8.rowEvidence:unverified<br>G3.meshLocalHash:fail | OK |
| CX25 | 필수 증거 누락 + 독립 회귀가 같은 키(해시 필드 삭제 vs 해시 변경은 한 필드에서 공존 불가: 누락이 우선) | C | 1 | 1 | C8.rowEvidence:unverified<br>G3.meshLocalHash:fail | OK |
| PX01 | P0: 반복 3회차 meshLocalHash 변경(결정성 위반) | A | 2 | 2 | B8.determinism:unverified | OK |
| PX01 | P0: 반복 3회차 meshLocalHash 변경(결정성 위반) | B | 2 | 2 | B8.determinism:unverified | OK |
| PX01 | P0: 반복 3회차 meshLocalHash 변경(결정성 위반) | C | 2 | 2 | B8.determinism:unverified | OK |
| PX02 | P0: 반복 2회차 수집기 SHA 다름 | A | 2 | 2 | B8.collectorSha:unverified | OK |
| PX02 | P0: 반복 2회차 수집기 SHA 다름 | B | 2 | 2 | B8.collectorSha:unverified | OK |
| PX02 | P0: 반복 2회차 수집기 SHA 다름 | C | 2 | 2 | B8.collectorSha:unverified | OK |
| PX03 | P0: 공개 개수 불일치(buildsDelta -1) | A | 2 | 2 | B6.counts:unverified | OK |
| PX03 | P0: 공개 개수 불일치(buildsDelta -1) | B | 2 | 2 | B6.counts:unverified | OK |
| PX03 | P0: 공개 개수 불일치(buildsDelta -1) | C | 2 | 2 | B6.counts:unverified | OK |
| PX04 | P0: Clear 직후 개수 1 | A | 2 | 2 | B4.clearPost:unverified | OK |
| PX04 | P0: Clear 직후 개수 1 | B | 2 | 2 | B4.clearPost:unverified | OK |
| PX04 | P0: Clear 직후 개수 1 | C | 2 | 2 | B4.clearPost:unverified | OK |
| PX05 | P0: 산식 키 1개 누락 | A | 2 | 2 | B6.formula:unverified | OK |
| PX05 | P0: 산식 키 1개 누락 | B | 2 | 2 | B6.formula:unverified | OK |
| PX05 | P0: 산식 키 1개 누락 | C | 2 | 2 | B6.formula:unverified | OK |
| PX06 | P0: low=1(게임 생성식으로 도달 불가) | A | 2 | 2 | B7.g7Reachable:unverified | OK |
| PX06 | P0: low=1(게임 생성식으로 도달 불가) | B | 2 | 2 | B7.g7Reachable:unverified | OK |
| PX06 | P0: low=1(게임 생성식으로 도달 불가) | C | 2 | 2 | B7.g7Reachable:unverified | OK |
| PX07 | P0: 같은 키 행 중복 | A | 2 | 2 | B6.duplicateKeys:unverified | OK |
| PX07 | P0: 같은 키 행 중복 | B | 2 | 2 | B6.duplicateKeys:unverified | OK |
| PX07 | P0: 같은 키 행 중복 | C | 2 | 2 | B6.duplicateKeys:unverified | OK |
| PX08 | P0: 반복 2회만 | A | 2 | 2 | B8.determinism:unverified | OK |
| PX08 | P0: 반복 2회만 | B | 2 | 2 | B8.determinism:unverified | OK |
| PX08 | P0: 반복 2회만 | C | 2 | 2 | B8.determinism:unverified | OK |
| PX09 | P0: 수집 인자 underground 반전 | A | 2 | 2 | B2.args:unverified | OK |
| PX09 | P0: 수집 인자 underground 반전 | B | 2 | 2 | B2.args:unverified | OK |
| PX09 | P0: 수집 인자 underground 반전 | C | 2 | 2 | B2.args:unverified | OK |
| PX10 | P0: UpdateCollision 반환 미확인 | A | 2 | 2 | B5.updateReturned:unverified | OK |
| PX10 | P0: UpdateCollision 반환 미확인 | B | 2 | 2 | B5.updateReturned:unverified | OK |
| PX10 | P0: UpdateCollision 반환 미확인 | C | 2 | 2 | B5.updateReturned:unverified | OK |

## 6. 화면 수집기 확장(localToWorld·subMeshRangesHash)
| 기준점 | 청크 수 | 세션 내 3회 동일 | N1↔N2 동일 | observation/1 검증 | 자기 비교(6쌍) 종료 코드 | localToWorld 서로 다른 값 수 | subMeshRangesHash 서로 다른 값 수 |
|---|---|---|---|---|---|---|---|
| A | 144 | 동일 | 동일 | 통과 | 청크 0/0/0/0/0 · 표본 0/0/0/0/0 | 1 | 144 |
| B | 144 | 동일 | 동일 | 통과 | 청크 0/0/0/0/0 · 표본 0/0/0/0/0 | 1 | 144 |
| C | 144 | 동일 | 동일 | 통과 | 청크 0/0/0/0/0 · 표본 0/0/0/0/0 | 1 | 144 |

### 6.1 기존 화면 관찰 의미 보존: T0 r2 원본(변환) ↔ 확장 수집기 같은 상태(compareObservations)
| 기준점 | T0 상태 | 청크 비교(chunksT0) | 표본 비교(samples) | 불일치 필드 | 비고 |
|---|---|---|---|---|---|
| A | A-entrance-natural | 0 | 0 | - | 기준: T0 r2 A-entrance-natural-before.json |
| B | B0-natural-on | 0 | 0 | - | 기준: T0 r2 B0-natural-on-before.json |
| C | C0-natural-on | 0 | 0 | - | 기준: T0 r2 C0-natural-on-before.json |

### 6.2 화면 반례(원본 기준선 관찰의 복사본에 단일 변경)
| ID | 반례 | 기준점 | 기대 | 실제 | 필수 검사 | 결과 |
|---|---|---|---|---|---|---|
| SX01 | 청크 localToWorld 이동 성분 변경 | A | 1 | 1 | S7.values.mismatch:fail | OK |
| SX01 | 청크 localToWorld 이동 성분 변경 | B | 1 | 1 | S7.values.mismatch:fail | OK |
| SX01 | 청크 localToWorld 이동 성분 변경 | C | 1 | 1 | S7.values.mismatch:fail | OK |
| SX02 | 청크 localToWorld 회전 성분 변경(1e-3) | A | 1 | 1 | S7.values.mismatch:fail | OK |
| SX02 | 청크 localToWorld 회전 성분 변경(1e-3) | B | 1 | 1 | S7.values.mismatch:fail | OK |
| SX02 | 청크 localToWorld 회전 성분 변경(1e-3) | C | 1 | 1 | S7.values.mismatch:fail | OK |
| SX03 | 청크 subMeshRangesHash 변경 | A | 1 | 1 | S7.values.mismatch:fail | OK |
| SX03 | 청크 subMeshRangesHash 변경 | B | 1 | 1 | S7.values.mismatch:fail | OK |
| SX03 | 청크 subMeshRangesHash 변경 | C | 1 | 1 | S7.values.mismatch:fail | OK |
| SX04 | fullHash 변경 | A | 1 | 1 | S7.values.mismatch:fail | OK |
| SX04 | fullHash 변경 | B | 1 | 1 | S7.values.mismatch:fail | OK |
| SX04 | fullHash 변경 | C | 1 | 1 | S7.values.mismatch:fail | OK |
| SX05 | vhash 만 변경(나머지 동등 4요소 동일: 수집기 모순) | A | 2 | 2 | S7.vhashContradiction:unverified | OK |
| SX05 | vhash 만 변경(나머지 동등 4요소 동일: 수집기 모순) | B | 2 | 2 | S7.vhashContradiction:unverified | OK |
| SX05 | vhash 만 변경(나머지 동등 4요소 동일: 수집기 모순) | C | 2 | 2 | S7.vhashContradiction:unverified | OK |
| SX06 | localToWorld 명시 미수집 마커 | A | 2 | 2 | S7.values.fieldIncomparable:incomparable | OK |
| SX06 | localToWorld 명시 미수집 마커 | B | 2 | 2 | S7.values.fieldIncomparable:incomparable | OK |
| SX06 | localToWorld 명시 미수집 마커 | C | 2 | 2 | S7.values.fieldIncomparable:incomparable | OK |
| SX07 | subMeshRangesHash 필드 삭제(수집기 계약 위반) | A | 2 | 2 | S2.chg.fieldMissing:unverified | OK |
| SX07 | subMeshRangesHash 필드 삭제(수집기 계약 위반) | B | 2 | 2 | S2.chg.fieldMissing:unverified | OK |
| SX07 | subMeshRangesHash 필드 삭제(수집기 계약 위반) | C | 2 | 2 | S2.chg.fieldMissing:unverified | OK |
| SX08 | localToWorld 에 비유한 값("NaN") | A | 1 | 1 | S2.chg.nonFinite:fail | OK |
| SX08 | localToWorld 에 비유한 값("NaN") | B | 1 | 1 | S2.chg.nonFinite:fail | OK |
| SX08 | localToWorld 에 비유한 값("NaN") | C | 1 | 1 | S2.chg.nonFinite:fail | OK |
| SX09 | 청크 소실 | A | 1 | 1 | S5.lost:fail | OK |
| SX09 | 청크 소실 | B | 1 | 1 | S5.lost:fail | OK |
| SX09 | 청크 소실 | C | 1 | 1 | S5.lost:fail | OK |
| SX10 | 필수 증거 누락 + 독립 회귀 동시(한 청크 subMeshRangesHash 삭제 + 다른 청크 localToWorld 변경) | A | 1 | 1 | S2.chg.fieldMissing:unverified<br>S7.values.mismatch:fail | OK |
| SX10 | 필수 증거 누락 + 독립 회귀 동시(한 청크 subMeshRangesHash 삭제 + 다른 청크 localToWorld 변경) | B | 1 | 1 | S2.chg.fieldMissing:unverified<br>S7.values.mismatch:fail | OK |
| SX10 | 필수 증거 누락 + 독립 회귀 동시(한 청크 subMeshRangesHash 삭제 + 다른 청크 localToWorld 변경) | C | 1 | 1 | S2.chg.fieldMissing:unverified<br>S7.values.mismatch:fail | OK |
| SX11 | 서브메시 구성(subMeshCount) 변경 | A | 1 | 1 | S7.values.mismatch:fail | OK |
| SX11 | 서브메시 구성(subMeshCount) 변경 | B | 1 | 1 | S7.values.mismatch:fail | OK |
| SX11 | 서브메시 구성(subMeshCount) 변경 | C | 1 | 1 | S7.values.mismatch:fail | OK |

## 6.3 세션별 Unity 콘솔(각 세션 종료 시점, 누적 개수)
| 세션 | error | warn | log | compilationFailed |
|---|---|---|---|---|
| A-N1 | 0 | 2 | 0 | false |
| A-K1 | 0 | 2 | 0 | false |
| A-K2 | 0 | 2 | 0 | false |
| A-N2 | 0 | 2 | 0 | false |
| B-N1 | 0 | 2 | 1 | false |
| B-K1 | 0 | 2 | 1 | false |
| B-K2 | 0 | 2 | 2 | false |
| B-N2 | 0 | 2 | 1 | false |
| C-N1 | 0 | 2 | 1 | false |
| C-K1 | 0 | 2 | 1 | false |
| C-K2 | 0 | 2 | 1 | false |
| C-N2 | 0 | 2 | 1 | false |

## 6.4 기록된 수집기 SHA-256 ↔ 현재 수집기 파일(실행된 바이트)
- 수집 원본 54개 중 SHA 불일치 0개. collision-collector.cs = 60a92f5357dfde2dec6310988cb2dd698fb8c023dd8d1def5f7b73ed4dc4eaa6, screen-collector.cs = 54906d32a42b03097063eea85072dfb1baa963a9cbc15b5c432c26d9062f5eab

## 7. 요약
- 평가기 기대와 다른 결과(issues): 0건
