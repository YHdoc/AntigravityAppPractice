# Ac.CopilotRelay.Api

Microsoft Bot Framework Direct Line API를 활용한 채팅 릴레이 서비스입니다. 이 API는 클라이언트 애플리케이션과 Bot Framework 봇 간의 통신을 중계하는 역할을 합니다.

## 🚀 주요 기능

- **Direct Line API 통합**: Microsoft Bot Framework의 Direct Line API를 통해 봇과의 실시간 통신
- **RESTful API**: 간단한 HTTP POST 요청으로 채팅 메시지 전송 및 응답 수신
- **자동 대화 관리**: 토큰 생성, 대화 시작, 메시지 전송, 응답 수신을 자동으로 처리
- **Swagger UI**: 개발 환경에서 API 문서화 및 테스트 지원
- **Health Check**: 서비스 상태 모니터링을 위한 헬스 체크 엔드포인트

## 🏗️ 아키텍처

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   Client App    │───▶│  CopilotRelay    │───▶│  Bot Framework  │
│                 │    │      API         │    │   Direct Line   │
└─────────────────┘    └──────────────────┘    └─────────────────┘
```

## 📋 요구사항

- .NET 8.0
- Microsoft Bot Framework Direct Line Secret

## 🛠️ 설치 및 실행

### 1. 프로젝트 복제
```bash
git clone <repository-url>
cd AgentBuilder/Ac.CopilotRelay.Api
```

### 2. 의존성 설치
```bash
dotnet restore
```

### 3. 설정 구성
`appsettings.json` 파일에서 Direct Line 설정을 구성합니다:

```json
{
  "DirectLine": {
    "Endpoint": "https://directline.botframework.com",
    "Secret": "YOUR_DIRECT_LINE_SECRET",
    "UserIdPrefix": "svc-"
  }
}
```

### 4. 애플리케이션 실행
```bash
dotnet run
```

개발 환경에서는 Swagger UI가 자동으로 실행됩니다: `http://localhost:5086/swagger`

## 📡 API 사용법

### 메시지 전송

**엔드포인트**: `POST /api/chat/messages`

**요청 본문**:
```json
{
  "text": "안녕하세요!",
  "userId": "user123",
  "locale": "ko-KR"
}
```

**응답**:
```json
{
  "conversationId": "abc123",
  "text": "안녕하세요! 무엇을 도와드릴까요?",
  "watermark": "1"
}
```

### 요청 파라미터

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `text` | string | ✅ | 전송할 메시지 텍스트 (최대 4000자) |
| `userId` | string | ❌ | 사용자 ID (미제공시 자동 생성) |
| `locale` | string | ❌ | 언어 설정 (기본값: ko-KR) |

### 응답 필드

| 필드 | 타입 | 설명 |
|------|------|------|
| `conversationId` | string | 대화 세션 ID |
| `text` | string | 봇의 응답 메시지 |
| `watermark` | string | 메시지 순서 추적용 워터마크 |

## 🔧 설정 옵션

### DirectLineOptions

| 설정 | 타입 | 기본값 | 설명 |
|------|------|--------|------|
| `Endpoint` | string | `https://directline.botframework.com` | Direct Line API 엔드포인트 |
| `Secret` | string | - | Direct Line Secret (필수) |
| `UserIdPrefix` | string | `svc-` | 자동 생성되는 사용자 ID 접두사 |

## 🏥 헬스 체크

서비스 상태를 확인하려면 다음 엔드포인트를 사용하세요:

```
GET /health
```

## 📦 주요 의존성

- **Microsoft.Extensions.Http.Polly** (8.0.8): HTTP 클라이언트 재시도 정책
- **Polly** (8.4.0): 복원력 및 일시적 오류 처리
- **Swashbuckle.AspNetCore** (6.6.2): Swagger/OpenAPI 문서화

## 🔄 동작 흐름

1. **토큰 생성**: Direct Line Secret을 사용하여 임시 토큰 생성
2. **대화 시작**: 새로운 대화 세션 생성
3. **메시지 전송**: 사용자 메시지를 봇에게 전송
4. **응답 수신**: 봇의 응답 메시지를 수신하여 반환

## 🚨 오류 처리

- **400 Bad Request**: 메시지가 비어있거나 4000자를 초과하는 경우
- **HTTP 오류**: Direct Line API 호출 실패시 적절한 HTTP 상태 코드 반환

## 🔒 보안 고려사항

- Direct Line Secret은 환경 변수나 안전한 설정 저장소에 보관하세요
- 프로덕션 환경에서는 HTTPS를 사용하세요
- 사용자 ID는 개인정보를 포함하지 않도록 주의하세요

## 📝 로깅

애플리케이션은 다음 정보를 로깅합니다:
- 대화 ID와 응답 길이
- HTTP 요청/응답 정보
- 오류 및 예외 정보

