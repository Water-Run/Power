# 개발 상태

[English](DEVELOPMENT_STATUS.md) · [简体中文](DEVELOPMENT_STATUS.zh-CN.md) · [Français](DEVELOPMENT_STATUS.fr.md) · [Русский](DEVELOPMENT_STATUS.ru.md) · [日本語](DEVELOPMENT_STATUS.ja.md) · **한국어** · [Deutsch](DEVELOPMENT_STATUS.de.md) · [Español](DEVELOPMENT_STATUS.es.md) · [Italiano](DEVELOPMENT_STATUS.it.md) · [Português](DEVELOPMENT_STATUS.pt-BR.md)

Power!에는 관리형 시뮬레이션 코어, 공유 모델 문서와 이식 가능한 자산, 헤드리스 CLI, MCP 에이전트 서비스, 준비된 Unity 스튜디오가 있습니다. 합성 실험실은 엔진, 변속기, 유압, 전기 거동을 실행합니다. 완전한 파워트레인, 조율된 ECU/TCU 제어, 실측 교정, 수용된 Unity 데스크톱 응용 프로그램은 아직 끝나지 않았습니다.

## 현재 구현

| 분야 | 구현됨 | 남은 수용 |
|---|---|---|
| 코어 | 명시 단위와 안정 ID, 불변 컴파일, 유계 정수 시간, 관측 가능한 장부, 리플레이, 취소, 독립 분기, 배치 전체 롤백 | 장기 실행과 완전한 파워트레인 증거 |
| 엔진 | 밀폐/개방 실린더, 슬라이더-크랭크 압력 일, 양방향 가스 흐름, 크랭크 타이밍 밸브, 벽 열, 규정 예혼합 연소 | 상세 흡기/배기, 점화, 기계 손실, 더 풍부한 열화학, 실측 엔진 거동 |
| 연료 | 사이클 계량, 펌프 공급 유연 레일, 유한 탱크, 보존적 릴리프 반환, 막 증발, 물리 니들과 유계 폐쇄 예측; [탱크 형상과 유한 헤드스페이스](TANK_HEADSPACE.ko.md); [연료 상평형과 액체 공급 경계](FUEL_PHASE_EQUILIBRIUM.ko.md); [유한 체적 연료 탱크 상평형](TANK_PHASE_EQUILIBRIUM.ko.md); [축 구동 상변화 연료 펌프](FUEL_CHAMBER_PUMP.ko.md); [증기 질량분율 동결 연료 토출과 유한 수용실](FUEL_DISCHARGE.ko.md); [압축성 평형 연료 덕트](EQUILIBRIUM_FUEL_DUCT.ko.md); [축 구동 압축성 연료 챔버](COMPRESSIBLE_FUEL_CHAMBER.ko.md); [상분율을 동결한 압축성 연료 노즐](COMPRESSIBLE_FUEL_NOZZLE.ko.md); [연료 노즐의 평형 상변화 수송](EQUILIBRIUM_FUEL_NOZZLE.ko.md); [유한 속도 연료 상변화 완화](RELAXING_FUEL.ko.md); [상변화 완화 연료 펌프와 동결 상 계량](RELAXING_FUEL_BOUNDARIES.ko.md) · [가변 단면 노즐의 연료 체류 시간](RELAXING_FUEL_NOZZLE.ko.md) | 노즐 실측값으로 유량과 상변화 시간을 확인합니다. 분무 수송을 모델링하고 호환되는 연소실에 연결합니다. |
| 변속기 | 정지/슬립 클러치, 접촉 구동, 부호 있는 기어/유성, 맵 기반 컨버터/록업, 그리고 분해된 유성 자전/궤도 관성을 갖춘 일곱 전진/후진 DCT와 네 전진/후진 Ravigneaux 경로 | 물림 컴플라이언스/손실과 하중 분담, DCT 구동, 완전한 AT 압력/변속 제어와 실측 유로, 조율된 변속, 실측 손실, 더 풍부한 컨버터 거동 |
| 유압 | 컴플라이언트 체적, 유동 제한, 명시적 누출/항력이 있는 펌프, 릴리프, 동적 피스톤, 계량 스풀, 유한 에너지 가스 어큐뮬레이터 | 실측 밸브/어큐뮬레이터/펌프 맵, 씰 마찰, 캐비테이션, 완전한 변속기 유압 |
| 전기 | RL 모터, 상반 가변 인덕턴스 솔레노이드, 유한 충전량 배터리, 저항/RC 분극, 평균 듀티 변환, 보기 | 실측 화학/열 거동, BMS, 전류 제어, 완전한 공급 통합 |
| 제어 | 샘플 압력 PI, 니들 용량/폐쇄 제어, 단계별 DCT 인계와 물리 잠금 확인을 통한 압력 피드백 AT 변속 | ECU/TCU 토크 조율, 센서, 액추에이터, 결함 처리 |
| 문서와 자산 | 69개 JSON/CLI 실험, 68개 MCP 예제, 자산 v42 및 v1-v41 읽기 | 워크벤치 편집/저장 및 보정 모델 모음 |
| 에이전트 | 스키마가 정의된 MCP 도구 12개, 간결한 증거, 개정 검사, 실행 가능한 진단 | 남은 물리/제어 범위를 위한 완전한 작업 흐름 |
| Unity | 모델 가져오기, 정확한 틱 재생, 개략 3D 컴포넌트, 컨트롤, 재설정, 준비된 수명 주기 테스트 · 채널 선택형 그래프 | Editor / Play / Player / IL2CPP · 모델 그래프 편집 및 저장 |
| 네이티브 아카이브 | Zig 0.15.2 연구 프로토타입, 보존된 ABI, 원래 소스 출처 | 역사적 참고. 관리형 이식은 전체 기능과 별개로 남습니다 |

코어와 Assets는 `net10.0`과 `netstandard2.1`을 모두 대상으로 합니다. 코어에는 Unity, 전송, 모델 공급자, 제3자 의존성이 없습니다. Unity Assets 스크립트는 C# 9를 사용합니다. Unity는 외부 SDK가 빌드한 Standard 어셈블리를 로드합니다. .NET 10/C# 14 소스를 컴파일하지는 않습니다.

고정 노즐에서는 연료가 양방향으로 흐릅니다. 각 셀은 증기 질량과 양쪽 끝 중 하나로 유입된 뒤의 평균 체류 시간을 기록합니다. [가변 단면 노즐의 연료 체류 시간](RELAXING_FUEL_NOZZLE.ko.md)

`relaxing-fuel-nozzle`을 실행하고 내부 셀에서 초 단위의 `mean_residence_time`을 확인합니다. 초기 연료는 0부터, 유입 연료는 하위 시간 단계의 중간부터 시간을 잽니다. 순 질량 유속으로 계산한 질량 가중 평균이며 개별 액적은 추적하지 않습니다.

[액체 입구 운동량 기준 모델](LIQUID_COLUMN.ko.md) · [유한 액체 연료 관로 운동량](FUEL_INERTIAL_PIPE.ko.md)

## 증거와 한계

필수 직렬 명령 `dotnet run --file tools/Build.cs -- verify`는 두 어셈블리 대상, 실제 MCP 프로세스, 모든 실험실, Zig 보관 코드와 C# ABI를 검사합니다. 수치, 결과와 로그 경로는 [VALIDATION.md](VALIDATION.md)에 있습니다. .NET 10에서 실행한 Standard 어셈블리 검사는 Unity 런타임 인수를 입증하지 않습니다.

연료 공급에는 [유한 탱크](LIQUID_FUEL_TANK.ko.md)와 [추적 가능한 릴리프 반환](LIQUID_FUEL_RETURN.ko.md)이 포함되며 질량, 열/화학 에너지와 압력 일 수지를 보존합니다. [유압 AT 제어기](AT_CONTROL.ko.md)는 액추에이터 압력을 조절하고 실제 기어/록업을 확인합니다. 독립 참조와 전체 트랜잭션이 연구 모델을 뒷받침합니다. 전체 ECU/TCU 조정과 실측 하드웨어 동작은 아직 미완성입니다.

현재 환경에서 `POWER_UNITY_EDITOR`는 설정되지 않았습니다. Studio 가져오기, 재현과 준비된 테스트는 실제 Editor/Play, 렌더링과 Player/IL2CPP 증거가 필요합니다.

모든 매개변수는 계속 `unverified`입니다. EA211 DJS + DQ200과 PSA EC5 + AT8은 [assets/samples](../assets/samples)에 전체 경계와 증거 목록을 유지합니다. 누락된 OEM 측정값은 누락 상태로 둡니다. 라이선스와 역사적 소스 출처는 보존됩니다.

CLI `list-labs`, MCP 예제 검색과 직렬 검증은 [하나의 실험실 목록](../assets/labs/catalog.json)을 공유합니다. 검증은 모든 실험실 소스가 포함되는지 검사합니다.

## 차량 근거 자료

두 구성은 모두 잠정적입니다. 표는 두 출처 목록의 항목 수를 보여 줍니다. 확인된 값마다 적용 범위가 있습니다. 보정을 위해 대상 차량, 엔진 맵, 변속기 데이터를 대조해야 합니다.

| `source_manifest.toml` | `sources` | `confirmed_parameters` | `needs_verification` | `provisional_assumptions` |
|---|---:|---:|---:|---:|
| [EA211 DJS + DQ200](../assets/samples/ea211_djs_dq200/source_manifest.toml) | 7 | 21 | 11 | 4 |
| [PSA EC5 + AT8 4AT](../assets/samples/psa_ec5_at8_4at/source_manifest.toml) | 7 | 15 | 12 | 4 |

먼저 대상 차량의 식별 정보와 엔진 맵을 확인합니다. DQ200은 종감속비와 클러치 데이터, 4단 AT8은 토크 컨버터, 록업, 유압 데이터를 확인합니다.

## 다음 개발 순서

1. 노즐 실측값으로 유량과 상변화 시간을 확인합니다. 분무 수송을 모델링하고 호환되는 연소실에 연결합니다.
2. 점화 제어, 흡기/배기 동역학, 기계 손실, 더 풍부한 열화학으로 엔진을 확장합니다. 완전한 엔진 목표를 유지합니다.
3. DCT 구동과 실측 유성기어/AT 유압을 확장한 다음 기존 샘플 DCT 및 AT 제어기로 ECU/TCU 토크 요청과 변속을 조정합니다. 실측 센서, 액추에이터와 복구 가능한 결함을 추가합니다.
4. `unity-test`로 편집기에서 채널 선택과 재생을 확인한 뒤 Player/IL2CPP를 검증합니다. 그래프 편집과 저장은 아직 구현되지 않았습니다.
5. 교정된 샘플이나 릴리스 준비를 선언하기 전에, 두 목표 파워트레인에 대한 실측 맵, OEM 데이터, 불확실성 예산을 얻습니다.
