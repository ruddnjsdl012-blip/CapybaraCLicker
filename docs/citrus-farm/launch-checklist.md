# 제출까지 할 일

마감은 2026-12-24 15:00입니다. 위에서부터 차례로 합니다.

## 1. 데이터베이스 만들기
1. Supabase의 SQL Editor를 엽니다.
2. 서버 저장소의 `sql/citrus_farm.sql` 전체를 붙여넣고 Run을 누릅니다. `citrus_`로 시작하는 테이블만 만들고 기존 테이블은 건드리지 않습니다.
3. Authentication > Sign In / Providers > Email에서 **Confirm email**을 확인합니다. 켜져 있으면 가입한 뒤 메일의 링크를 눌러야 들어갈 수 있고, Supabase가 한 시간에 보내는 메일 수도 적습니다. 심사자가 바로 플레이하게 하려면 끕니다. 끄면 가짜 이메일로도 가입할 수 있습니다. 이 설정은 같은 Supabase 프로젝트를 쓰는 기존 게임에도 함께 적용됩니다.

## 2. 내 컴퓨터에서 확인하기
1. 서버 저장소에서 `portfolio/citrus-farm` 브랜치인지 봅니다.
2. `powershell -ExecutionPolicy Bypass -File scripts/run_citrus.ps1`로 서버를 켭니다. Supabase 주소와 키는 이미 있는 `.env`에서 읽습니다.
3. 다른 창에서 `uv run python scripts/smoke_citrus.py --email 받아볼수있는이메일`을 실행합니다. 「모두 성공했습니다」가 나와야 합니다.
4. Unity에서 `CitrusTitleScene`을 열고 플레이해 가입부터 저장까지 해 봅니다.

데이터베이스 없이 게임만 보려면 `powershell -ExecutionPolicy Bypass -File scripts/run_citrus_local.ps1`로 켭니다.

## 3. 서버 배포하기
브라우저에서 도는 게임은 https 주소의 서버가 필요합니다. 게임 서버를 Supabase Edge Function으로 올립니다. 새 계정이나 키 입력이 필요 없습니다.
1. Supabase의 Edge Functions에서 Deploy a new function > Via Editor를 누릅니다.
2. 서버 저장소의 `supabase/functions/citrus/index.ts` 전체를 붙여넣고, 함수 이름을 `citrus`로 한 뒤 배포합니다.
3. 함수 설정에서 **Verify JWT**를 끕니다. 가입과 기획 값은 로그인 전에 부르기 때문입니다. 로그인이 필요한 요청은 서버 코드가 직접 확인합니다.
4. `https://프로젝트.supabase.co/functions/v1/citrus/health`를 열어 `"status":"ok"`가 나오는지 봅니다.

## 4. 게임에 주소 넣기
`Assets/07_Data/CitrusFarm/ServerConfig.asset`을 고르고 「빌드에서 쓰는 주소」에 `https://프로젝트.supabase.co/functions/v1`을 적습니다. 끝에 `/`나 `/citrus`는 붙이지 않습니다.

## 5. Web 빌드
0. `Assets/01_Script/Core/Server/SupabaseApi.cs`의 주소와 키를 저장소에 있는 자리표시자로 바꿉니다. 기존 게임의 코드도 빌드에 함께 들어가므로, 실제 키가 있으면 누구나 꺼내 볼 수 있습니다. 빌드한 뒤 되돌립니다.
1. File > Build Profiles에서 `CitrusFarm Web`을 고르고 Switch Profile을 누릅니다. 이 프로필에는 귤 왕국 씬 두 개와 웹 설정이 들어 있습니다.
2. Build를 누릅니다.
3. 브라우저에서 가입, 소리, 저장, 새로고침 뒤 이어 하기를 확인합니다.

## 6. itch.io
1. 빌드 폴더의 내용을 zip으로 묶습니다. `index.html`이 zip의 맨 위에 있어야 합니다.
2. Kind of project를 HTML로 고르고 zip을 올린 뒤 「This file will be played in the browser」를 켭니다.
3. 화면 크기는 1280×770으로 합니다. 720이면 게임 아래의 전체 화면 버튼이 잘립니다. 주소(Project URL)는 영어로 적습니다.
4. 비공개 상태에서 한 번 플레이해 보고 공개합니다.

## 막혔을 때

| 보이는 것 | 볼 곳 |
| --- | --- |
| 「서버에 연결하지 못했어요」 | 배포 주소의 `/citrus/health`, `ServerConfig`의 주소 |
| 「보내 드린 메일을 확인한 뒤 로그인해 주세요」, 「가입 요청이 너무 많습니다」 | Supabase의 Confirm email 설정 |
| `/citrus/health`가 오류 | SQL을 실행했는지, 함수 이름이 `citrus`인지 |
| 모든 요청이 401 | 함수의 Verify JWT를 껐는지 |
