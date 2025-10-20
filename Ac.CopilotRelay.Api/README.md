# Ac.CopilotRelay.Api (.NET 8 + Direct Line)

## 1) 사전 준비
- Copilot Studio 에이전트 게시
- Direct Line 채널 활성화 후 Direct Line Secret 확보

## 2) 설정
```bash
cd Server/Ac.CopilotRelay.Api
# 개발환경: User Secrets에 Direct Line Secret 저장
# Windows PowerShell 예)
dotnet user-secrets init
dotnet user-secrets set "DirectLine:Secret" "<YOUR_DIRECT_LINE_SECRET>"
```

appsettings.json 기본값:
- DirectLine:Endpoint: https://directline.botframework.com
- DirectLine:UserIdPrefix: svc-

## 3) 실행
```bash
cd Server/Ac.CopilotRelay.Api
dotnet run
```
- Swagger: http://localhost:5086/swagger (또는 https 포트)
- Health: http://localhost:5086/health

## 4) 호출 예시
```bash
curl -X POST "http://localhost:5086/api/chat/messages" \
  -H "Content-Type: application/json" \
  -d '{
        "text": "안녕",
        "userId": "user-123",
        "locale": "ko-KR"
      }'
```
응답 예:
```json
{
  "conversationId": "<id>",
  "text": "안녕하세요!",
  "watermark": "1"
}
```

## 5) 배포 노트
- 비밀은 환경변수/Key Vault 권장
- CORS/인증(예: API Key) 필요 시 미들웨어 추가
- 타임아웃 15s, 폴링 1회 기본(필요 시 증가)

## 6) 문제해결
- 401/403: Direct Line Secret 확인
- 404: 에이전트 게시/채널 활성화 확인
- 응답 비어있음: 리치카드/첨부 응답 가능성(텍스트 없을 수 있음)
