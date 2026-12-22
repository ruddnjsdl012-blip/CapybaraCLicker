---
name: citrus-balance
description: 카피바라 귤 왕국의 건물 가격, 생산량, 연구 비용, 한파, 황금 유자 같은 기획 값을 고치거나, 엔딩까지 걸리는 시간을 확인할 때 쓴다. "엔딩이 너무 오래 걸려", "초반이 지루해", "비행선 가격을 낮춰 줘" 같은 요청에 사용한다.
---

# 귤 왕국 밸런스 조정

기획 값은 게임이 아니라 서버 저장소(`capybara-server`)의 `src/citrus/data/*.json`에 있다. 목표는 처음 하는 사람이 30분 안팎에 엔딩을 보는 것이다.

## 순서

1. 고치기 전에 기준을 잰다. 세 명령은 서로 상관없으니 동시에 돌린다.
   - 보통: `uv run python scripts/simulate_citrus_balance.py`
   - 느긋함: `uv run python scripts/simulate_citrus_balance.py --clicks 1.5 --catch 0.3`
   - 환생 뒤: `uv run python scripts/simulate_citrus_balance.py --seeds 3`
2. 한 번에 한 가지 값만 고친다. 어느 장이 문제인지 출력의 「첫 번째 플레이의 흐름」에서 먼저 찾는다.
3. 같은 세 명령을 다시 돌려 전후를 표로 비교한다.
4. `uv run pytest -q tests/citrus/test_specs.py`를 돌린다.
5. `uv run python scripts/build_citrus_sql.py`로 `sql/citrus_farm.sql`을 다시 만든다.

## 지킬 것

- 여섯 판 중 한 판이라도 엔딩에 닿지 못하면 고친 것으로 보지 않는다.
- 보통 플레이의 평균은 25~35분, 환생 뒤는 그보다 짧아야 한다.
- 시뮬레이션은 가장 이득인 것을 골라 사는 사람이다. 아무거나 바로 사는 사람은 더 오래 걸린다고 함께 알린다.
- SQL을 Supabase에서 실행하는 일은 사람이 한다. 실제 데이터베이스가 바뀐다고 알리고 파일 위치만 전한다.

## 보고할 것

고친 값의 전과 후, 세 경우의 평균 시간, 테스트 결과, SQL을 다시 실행해야 하는지.
