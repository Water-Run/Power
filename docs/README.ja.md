# ドキュメント

[English](README.md) · [简体中文](README.zh-CN.md) · [Français](README.fr.md) · [Русский](README.ru.md) · **日本語** · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt-BR.md)

これらのページの原文は英語です。各ファイルには、プロジェクト README と同じ九つの翻訳があります。`zh-CN`、`fr`、`ru`、`ja`、`ko`、`de`、`es`、`it`、`pt-BR` です。翻訳は英語ファイルの隣に `NAME.<locale>.md` として置きます。識別子、数値、単位、日付、パス、エビデンスの値は、どの言語でも同じです。

```mermaid
flowchart LR
    ARCH[アーキテクチャ] --> API[エージェント API]
    API --> ASSET[アセット形式]
    ARCH --> ENG[エンジンと燃料]
    ARCH --> TR[トランスミッション]
    ARCH --> HY[油圧]
    ENG --> VAL[検証記録]
    TR --> VAL
    HY --> VAL
```

## プロジェクト

| ドキュメント | 内容 |
|---|---|
| [アーキテクチャ](ARCHITECTURE.ja.md) | アセンブリ、依存関係、モデルのコンパイル方法 |
| [ロードマップ](ROADMAP.ja.md) | パワートレインの目標と、まだ必要な作業 |
| [開発ステータス](DEVELOPMENT_STATUS.ja.md) | 実装済みのものと、まだ開いている受け入れ |
| [検証記録](VALIDATION.ja.md) | 日付付きチェックポイント、件数、エビデンスファイル |
| [エンジン再開ノート](NEXT_ENGINE_STEP.ja.md) | 次のエンジン増分。完成の主張とは分けて置く |

## インターフェース

| ドキュメント | 内容 |
|---|---|
| [エージェント API](AGENT_API.ja.md) | MCP ツール、リビジョン、エラー、操作シーケンス |
| [アセット形式](ASSET_FORMAT.ja.md) | `.powerasset` v42 と、v1 から v41 までのリーダー |
| [蒸気質量分率を凍結した燃料流出と有限受容室](FUEL_DISCHARGE.ja.md) | 凍結蒸気分率のチョーク、有限液体排除、物理ポンプ/ニードル燃焼 |
| [有限液体燃料管路の運動量](FUEL_INERTIAL_PIPE.ja.md) | 有限液体在庫、動的流量、熱混合、保存的管路仕事 |
| [圧縮性平衡燃料ダクト](EQUILIBRIUM_FUEL_DUCT.ja.md) | 保存形の圧縮性二相輸送と平衡音響 |
| [軸駆動の圧縮性燃料室](COMPRESSIBLE_FUEL_CHAMBER.ja.md) | 軸の圧力仕事と圧縮性燃料輸送の結合 |
| [相分率を凍結した圧縮性燃料ノズル](COMPRESSIBLE_FUEL_NOZZLE.ja.md) | 凍結圧縮性チョーク、有限排出、実ニードル制御 |
| [燃料ノズルの平衡相変化輸送](EQUILIBRIUM_FUEL_NOZZLE.ja.md) | 平衡フラッシュ、大域臨界流束包絡と実ニードル |
| [有限速度の燃料相変化緩和](RELAXING_FUEL.ja.md) | 独立蒸気分率、有限速度相変化、保存型輸送 |
| [相変化緩和燃料ポンプと凍結相計量](RELAXING_FUEL_BOUNDARIES.ja.md) | 有限緩和貯槽、可逆軸仕事、保存型凍結蒸気計量 |
| [可変断面ノズル内の燃料滞留時間](RELAXING_FUEL_NOZZLE.ja.md) | 固定ノズルには両方向に燃料が流れます。各セルは蒸気質量と、どちらかの端から流入してからの平均滞留時間を記録します。 |
| [液体入口の運動量参照](LIQUID_COLUMN.ja.md) | 単相入口慣性、摩擦熱、独立検証した二次運動量 |
| [ネイティブ Zig 境界](NATIVE_ZIG.ja.md) | 保管された Zig プロトタイプと、バージョン付き ABI |

## エンジンと燃料

| ドキュメント | 内容 |
|---|---|
| [密閉気筒](SEALED_CYLINDER.ja.md) | クランク圧力仕事を伴う断熱圧縮と膨張 |
| [ガス交換](GAS_EXCHANGE.ja.md) | 理想気体の状態、有限の質量とエネルギー、圧縮性オリフィス |
| [ガスネットワーク](GAS_NETWORK.ja.md) | コンパイル済みのガス容積、絞り、リザーバー、壁面熱 |
| [可動気筒](MOVING_CYLINDER.ja.md) | 容積がスライダークランクに従うガス室 |
| [バルブタイミング](VALVE_TIMING.ja.md) | クランク同期の 360° と 720° の開弁プロファイル |
| [予混合燃焼](PREMIXED_COMBUSTION.ja.md) | 燃料・空気・生成物の収支を伴う規定 Wiebe 燃焼 |
| [燃料計量](FUEL_METERING.ja.md) | 有限の気体レールと、サイクルドーズの導入 |
| [燃料フィルム](FUEL_FILM.ja.md) | 有限な液体在庫、壁面支払い蒸発、蒸気のみの反応 |
| [液体噴射](LIQUID_FUEL_INJECTION.ja.md) | フィルムへ供給する、有限で柔軟な液体レール |
| [ニードル駆動](NEEDLE_ACTUATION.ja.md) | 位置依存ソレノイド、ニードル質量、閉じ遅れ、反発 |
| [クロージャ予測](CLOSURE_PREDICTION.ja.md) | 電圧除去を計画する、有界なプラントリプレイ |
| [タンク形状と有限ヘッドスペース](TANK_HEADSPACE.ja.md) | 剛体容量、有限気体の圧力仕事と明示的通気 |
| [燃料の相平衡と液体供給の境界](FUEL_PHASE_EQUILIBRIUM.ja.md) | 可逆蒸発/凝縮、飽和圧力と液体供給の境界 |
| [有限体積燃料タンクの相平衡](TANK_PHASE_EQUILIBRIUM.ja.md) | 有限液体押しのけ、圧力補正蒸発/凝縮と蒸気通気 |
| [弾性燃料容積の参照モデル](COMPLIANT_FUEL_VOLUME.ja.md) | 液体・蒸気平衡、弾性蓄積、保存的な有限熱浴との熱交換 |
| [相平衡燃料輸送ネットワーク](EQUILIBRIUM_FUEL_NETWORK.ja.md) | 均質二相エンタルピー輸送、有限壁熱交換、完全な台帳 |
| [軸駆動の相変化燃料ポンプ](FUEL_CHAMBER_PUMP.ja.md) | 有限室充填、相変化、保存的な軸圧力仕事 |

## トランスミッション

| ドキュメント | 内容 |
|---|---|
| [クラッチ物理](CLUTCH_PHYSICS.ja.md) | 不変のドライクラッチ則と、厳密なペア参照 |
| [クラッチネットワーク](CLUTCH_NETWORK.ja.md) | 連成クラッチコンポーネント、容量、熱、イベント |
| [理想歯車](IDEAL_GEARS.ja.md) | 一定負荷の歯車と遊星の参照 |
| [歯車ネットワーク](GEAR_NETWORK.ja.md) | 連成した理想歯車と遊星拘束 |
| [コンバーター](CONVERTER_NETWORK.ja.md) | 準定常トルクコンバーターとロックアップ |
| [デュアルクラッチトランスミッション](DUAL_CLUTCH_TRANSMISSION.ja.md) | 7 つの前進経路、リバース、3 つのファイナルドライブ |
| [DCT 制御](DCT_CONTROL.ja.md) | サンプリング同期と、段階的な駆動引き継ぎ |
| [Ravigneaux トランスミッション](RAVIGNEAUX_TRANSMISSION.ja.md) | 4 つの前進レンジ、ニュートラル、リバース、コンバーター実験 |
| [分解遊星](RESOLVED_PLANETS.ja.md) | Ravigneaux グラフ上の遊星自転と軌道慣性 |
| [AT 駆動](AT_HYDRAULIC_ACTUATION.ja.md) | 5 つのレンジ要素とロックアップへの、ポンプ供給ピストン |

## 油圧

| ドキュメント | 内容 |
|---|---|
| [油圧ネットワーク](HYDRAULIC_NETWORK.ja.md) | 柔軟な容積、絞り、圧力で作動するクラッチ |
| [ポンプ](HYDRAULIC_PUMP.ja.md) | 容積式ポンプ、漏れ、粘性抵抗、リリーフ、電気駆動 |
| [ピストン](HYDRAULIC_PISTON.ja.md) | 並進質量、室、ばね、接触クラッチ |
| [スプール](HYDRAULIC_SPOOL.ja.md) | ピストン位置で計量され、開度指令を持たないスプール |
| [ガスアキュムレーター](GAS_PISTON.ja.md) | 油圧ピストンと同じ質量上にあるガス室 |
