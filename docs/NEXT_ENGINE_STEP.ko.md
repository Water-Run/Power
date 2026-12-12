# 엔진 개발 재개 노트

[English](NEXT_ENGINE_STEP.md) · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · **한국어** · [Deutsch](NEXT_ENGINE_STEP.de.md) · [Español](NEXT_ENGINE_STEP.es.md) · [Italiano](NEXT_ENGINE_STEP.it.md) · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## 재개 지점

고정 노즐에서는 연료가 양방향으로 흐릅니다. 각 셀은 증기 질량과 양쪽 끝 중 하나로 유입된 뒤의 평균 체류 시간을 기록합니다. [가변 단면 노즐의 연료 체류 시간](RELAXING_FUEL_NOZZLE.ko.md)

`relaxing-fuel-nozzle`을 실행하고 내부 셀에서 초 단위의 `mean_residence_time`을 확인합니다. 초기 연료는 0부터, 유입 연료는 하위 시간 단계의 중간부터 시간을 잽니다. 순 질량 유속으로 계산한 질량 가중 평균이며 개별 액적은 추적하지 않습니다.

## 다음 개발

노즐 실측값으로 유량과 상변화 시간을 확인합니다. 분무 수송을 모델링하고 호환되는 연소실에 연결합니다.

## 수용

새 방정식에 맞는 독립 해석/극한 기준, 완전한 질량/에너지 수지와 시간 간격 수렴을 요구합니다. 배치 롤백, 취소, 분기, 안정 채널, 이식 재현과 이전 판독기를 보존합니다. 이후 점화, 흡기/배기, 기계 손실, 변속기 구동과 ECU/TCU 협조를 계속합니다.

상간 미끄럼, 분무, 이동 목과 임계 유량 예측은 검증되지 않았습니다. 매개변수는 `unverified`입니다.

[DEVELOPMENT_STATUS.ko.md](DEVELOPMENT_STATUS.ko.md) · [ROADMAP.ko.md](ROADMAP.ko.md) · [VALIDATION.ko.md](VALIDATION.ko.md)

[증기 질량분율 동결 연료 토출과 유한 수용실](FUEL_DISCHARGE.ko.md)
