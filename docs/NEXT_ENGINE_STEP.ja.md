# エンジン開発再開ノート

[English](NEXT_ENGINE_STEP.md) · [简体中文](NEXT_ENGINE_STEP.zh-CN.md) · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · **日本語** · [한국어](NEXT_ENGINE_STEP.ko.md) · [Deutsch](NEXT_ENGINE_STEP.de.md) · [Español](NEXT_ENGINE_STEP.es.md) · [Italiano](NEXT_ENGINE_STEP.it.md) · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## 再開位置

固定ノズルには両方向に燃料が流れます。各セルは蒸気質量と、どちらかの端から流入してからの平均滞留時間を記録します。 [可変断面ノズル内の燃料滞留時間](RELAXING_FUEL_NOZZLE.ja.md)

`relaxing-fuel-nozzle` を実行し、内部セルの `mean_residence_time` を秒単位で読み取ります。初期燃料は時刻ゼロから、流入燃料はサブステップの中点から計時します。正味質量流束を使った質量加重平均で、個々の液滴は追跡しません。

## 次の開発

ノズル実測値で流量と相変化時間を確認します。噴霧輸送をモデル化し、対応する燃焼室と結合します。

## 受け入れ

新方程式に適した独立解析/極限参照、完全な質量/エネルギー収支と刻み幅収束を求めます。全バッチのロールバック、取消、分岐、安定チャンネル、移植再生と旧リーダーを維持します。その後、点火、吸排気、機械損失、変速機駆動と ECU/TCU 協調を進めます。

相間滑り、噴霧、可動スロート、臨界流量予測は未検証です。パラメーターは `unverified` です。

[DEVELOPMENT_STATUS.ja.md](DEVELOPMENT_STATUS.ja.md) · [ROADMAP.ja.md](ROADMAP.ja.md) · [VALIDATION.ja.md](VALIDATION.ja.md)

[蒸気質量分率を凍結した燃料流出と有限受容室](FUEL_DISCHARGE.ja.md)
