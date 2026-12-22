<div align="center">
  <h1 align="center">
    <img src="src/MIDITap.App/Assets/appIcon.png" width="128" alt="icon"/>
    <br/>
    MIDITap
  </h1> 
  
  <p>
    <a href="https://learn.microsoft.com/windows/apps/winui/">WinUI 3</a> と <a href="https://dotnet.microsoft.com/languages/csharp">C#</a> で構築された、MIDI 入力をリアルタイムでキーボード操作にマッピングする軽量ツール
  </p>

<!-- Badges -->

[![.NET 10.0 / C#](https://img.shields.io/badge/.NET%2010.0-C%23-239120?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/languages/csharp)
[![License](https://img.shields.io/badge/License-Apache%202.0-orange?style=for-the-badge)](LICENSE)
<br>
![Platform](https://img.shields.io/badge/Platform-Windows-blue?style=for-the-badge)
![GitHub Release](https://img.shields.io/github/v/release/MarchSnow-1/MIDITap?style=for-the-badge)
![GitHub Repo stars](https://img.shields.io/github/stars/MarchSnow-1/MIDITap?style=for-the-badge)
![GitHub Last Commit](https://img.shields.io/github/last-commit/MarchSnow-1/MIDITap?style=for-the-badge)
[![Total Download](https://img.shields.io/github/downloads/MarchSnow-1/MIDITap/total?style=for-the-badge)](https://github.com/MarchSnow-1/MIDITap/releases)

[English](README.md) | [简体中文](README_zh-Hans.md) | [繁體中文](README_zh-Hant.md) | [日本語](README_ja-JP.md)

</div>

---

<div align="center">
  <img src="assets/en-US.png" height="600" alt="MIDITap 画面プレビュー" />
</div>

## 📖 はじめに

MIDITap は、Windows ネイティブ API を呼び出す低遅延の MIDI → キーボードマッピングツールです（C# + WinUI 3 製）

不具合や問題を見つけた場合は、[Issues](../../issues) からお気軽にフィードバックをお寄せください

## ✨ 主な機能

- 🎹 **ネイティブマッピング**：Windows API（`SendInput`）を呼び出し、MIDI 入力をリアルタイムでキーボードイベントに変換
- 🎵 **サステイン対応**：MIDI ノートを押している間はキーも押下状態を維持し、離すと解除される自然な操作感
- 🔑 **幅広いキーに対応**：英数字、ファンクションキー、矢印キー、テンキー、メディアキーなどに対応
- 🖥️ **使いやすい UI**：WinUI 3 の洗練されたネイティブ UI で、視覚的かつワンクリックで割り当て可能
- 🎛️ **リモート演奏（オプション）**：アプリ内から [MIDIBridge Client](https://github.com/MarchSnow-1/midibridge-client) をダウンロードし、リモートの `midibridge-server` からの MIDI を入力ソースとして利用可能（詳細は下の拡張機能セクションを参照）

## 🛠️ 動作要件

- Windows 10 1809+ または Windows 11 全バージョン（x64）
- MIDI デバイス

## 🚀 クイックスタート

1. [Releases](../../releases) ページから最新バージョンをダウンロード

2. インストーラーをダブルクリックしてインストール

3. MIDITap を起動して使用開始

- 参考またはそのまま利用できる[プリセット設定](/preset-configs/README_ja-JP.md)も用意されています

## 📚 画面ガイド

### GUI インターフェース

アプリはサイドバーナビゲーションを採用しており、**ホーム**、**キーマッピング**、**ログ**、**設定** の 4 ページで構成されています

#### ホーム — デバイス選択と監視

1. **MIDI デバイス** ドロップダウンからデバイスを選択するだけです
   デバイス一覧はリアルタイムに更新され、デバイスが利用可能になると自動的に監視が開始されます
   デバイスを切り替えたり取り外したりすると監視を停止し、押されたままのすべてのキーを解放します
2. MIDI 鍵盤を押すと対応するキーボード入力が発生し、ホーム画面にアクティブなノートがリアルタイムで強調表示されます
3. いずれかのノートをクリックすると、そのマッピング編集ダイアログが直接開きます

#### キーマッピング — マッピング管理

- **設定**：設定ファイルを切り替え、選択したファイルを読み込みます
- **更新**：設定ファイル一覧を再読み込みします
- **フォルダーを開く**：設定ファイルが保存されているフォルダーを開きます
- **名前を変更**：設定ファイルの名前を変更します
- **マッピングを追加**：
  - **MIDI ノート**：**ノートを取得** をクリックして MIDI デバイスを鳴らすとノート番号が自動入力されます（キーボードで直接入力することも可能です）
  - **出力キー**：キャプチャモードを選択します
    - **単一キー**：入力欄にフォーカスしてキーを 1 つ（`a` / `enter` / `f1` など）押すと自動入力されます
    - **同時押しキー**：入力欄にフォーカスしてキーを順に押す（例：`ctrl`、`shift`、`escape`）と同時押しキーを作成できます
  - 完了したら **追加** をクリックします
- **現在のマッピング**：現在の設定内のすべてのマッピングを表示します。ゴミ箱アイコンをクリックすると削除できます

#### ログページ

アクティビティログの全画面ビューです

#### 設定 — 環境設定

- **言語**：UI の言語をリアルタイムで切り替えます
- **外観**：アプリのテーマカラーを選択します
- **設定フォルダー**：マッピング設定ファイルを保存しているフォルダーを開きます
- **アクティビティログ**：すべてのアクティビティログ項目をローカルファイルに書き込みます
  問題を報告する際は、ログページから今回の実行ログをエクスポートし、生成されたアーカイブを添付できます
  このため、本機能は **既定でオフ** です
- **更新**：「起動時に更新を確認」のオン/オフを切り替えます。新しいバージョンが見つかると通知されます
  手動で更新をクリックすると、アプリ自身が更新して再起動します
- **プロキシ**：更新チェックおよびダウンロードに **のみ** 使用されます。空欄にすると Windows のシステムプロキシに従います
  HTTP または Socks5 プロキシを指定できます（例：`http://127.0.0.1:8080` や `socks5://127.0.0.1:1080`）
  スキームプレフィックスは必須です。無効なアドレスは UI に表示され、システムプロキシにフォールバックします
- **リモート演奏**：オプションの拡張機能です。次のセクションを参照してください

## 🎛️ 拡張機能: MIDIBridge

### 概要

MIDITap は [MIDIBridge Client](https://github.com/MarchSnow-1/midibridge-client) に対応しており、別のマシンに接続された MIDI デバイスをネットワーク経由で MIDITap の入力ソースとして利用できます

MIDIBridge 本体は MIDITap のインストーラーや更新パッケージには **同梱されていません**。アプリ内から必要に応じて [MIDIBridge Client](https://github.com/MarchSnow-1/midibridge-client) リポジトリから直接ダウンロードできます。MIDITap はプログラムの再配布を行いません

ホーム画面のデバイスドロップダウンの最下部には、常に MIDIBridge の項目が表示されます

未インストールの状態でこれを選択すると、ダウンロードとインストールを案内するダイアログが開きます

設定ページでは現在の実行状態、バージョン、プロトコルバージョンが表示され、MIDITap 内から MIDIBridge の更新を確認できます

MIDIBridge の更新チェックは、MIDITap 本体が最新バージョンの場合のみ実行されます。より新しい MIDITap が存在する場合は確認できないため、先に MIDITap を更新してから再試行してください

更新が見つかるとアプリ本体の更新と同じウィンドウが開き、新旧のバージョンとリリースノートが表示されます。確認後にのみダウンロードが開始されます

> [!NOTE]
> MIDITap が提供するのは MIDIBridge Client 側の連携対応のみです
>
> MIDIBridge を使用するには、対応する MIDIBridge Server を別途ご自身で起動する必要があります
>
> 概要やセットアップ手順については [MIDIBridge](https://github.com/MarchSnow-1/midibridge) を参照してください

## ✏️ 設定ファイルを手動で作成する

設定ファイルは JSON5 形式で、`MIDITap.exe` と同じ階層の `config/` ディレクトリに保存されます（コメントおよび末尾カンマが使用可能です）

GUI を使わずにマッピング一式を手動で作成したい場合は、[preset-configs](/preset-configs/README_ja-JP.md#️-設定ファイルを手動で作成する) の形式リファレンスと **完全なキー名一覧** を参照してください

## 📦 ソースコードからビルドする

> [!TIP]
> コードのコントリビュートをお考えですか？
> 開発ワークフローは英語版のみ提供しています。[docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) をご覧ください

### 前提条件

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- Windows 10 1809+ / Windows 11
- Git

### 手順

```bash
# 1. リポジトリをクローン
git clone https://github.com/MarchSnow-1/MIDITap.git
cd MIDITap

# 2. ユニットテストを実行
dotnet test MIDITap.sln

# 3. デバッグモードでアプリを実行（自動でビルドされます）
dotnet run --project src/MIDITap.App/MIDITap.App.csproj -c Debug
```

実行中のアプリは `MIDITap.exe` をロックするため、再ビルド前にアプリを終了してください

## ⚠️ 免責事項

- **本ソフトウェアは「現状のまま」提供され、作者およびコントリビューターは明示・黙示を問わずいかなる保証も行いません**
- 本ツールは AutoHotkey などのユーティリティと同様にキーボード入力をシミュレートする仕組みで動作します
- MIDITap は汎用的な MIDI → キー入力マッピングを目的として設計されており、ゲーム用途に特化して開発されたものではありません
- 現時点で本ツールの使用によるゲームアカウント停止の報告例はありませんが、厳格なアンチチートシステムはサードパーティ製の入力ソフトに反応する場合があります
- そのため、**ご利用前に対象ソフトウェアの利用規約をご確認いただき、本ソフトウェアをダウンロードした時点で、すべてのリスクをご自身で負担することに同意したものとみなします**
