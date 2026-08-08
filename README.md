# Spatial Reality Display Unity Plugin (Half-Mirror Extended)

Sony's "Spatial Reality Display" technology is showcased in a glasses-free desktop volumetric monitor.

The Spatial Reality Display plugin for Unity (SRDisplayUnityPlugin) allows for the creation of applications that can be viewed stereoscopically on the Spatial Reality Display.
For more information please visit the developer’s site: https://www.sony.net/dev-srd


## Prerequisites

In order to run Spatial Reality Display applications you must also install **Spatial Reality Display Settings**.

See the developer’s site for more details: https://www.sony.net/dev-srd


## Supported Unity versions

Unity 6 (recommended), 2022.3, and Unity 6.3


## URP Half-Mirror Support (ハーフミラー拡張機能)

Sony Spatial Reality Display (SRDisplay) の前面にハーフミラー（Half-Mirror）を設置して対面表示を行う際のアイトラッキング運動視差補正・ポリゴンカリング同期・画面水平反転機能を提供します。

### 構成ファイル
- **`SRDMirrorCamera.cs`**: 実カメラの View Matrix (Case B Mirrored Basis) および `cullingMatrix` / `GL.invertCulling` を自動補正する最小コンポーネント。
- **`SRDMirrorCullingFeature.cs`**: URP Culling ステージ前で `cullingMatrix` を同期する ScriptableRendererFeature。
- **`MirrorRendererFeature.cs`**: 画面空間の描画結果を 2D 水平反転する URP RenderFeature。
- **`ScreenSpaceMirror.shader`**: 画面反転用 Blit シェーダー (`Hidden/SRD/ScreenSpaceMirror`)。

### クイックセットアップ手順
1. シーン内の `SRDManager` またはそのカメラオブジェクトに `SRDMirrorCamera` をアタッチします (`enableMirror = true`)。
2. プロジェクトの `UniversalRendererData` (URP Settings) アセットを開き、`Renderer Features` に `MirrorRendererFeature` と `SRDMirrorCullingFeature` を追加します。


## Sample scenes

Some sample scenes are included with the SDK `SRDisplayUnityPlugin > Samples`.
These sample scenes are for URP.

### 0 - SRDisplaySampleHome

Open this first. It uses numbers 1-6 on your keyboard to select each of the sample scenes.

### 1 - SRDisplaySample

This is the simplest sample scene. A floating, rotating cube.

### 2 - SRDisplayLookAtSample

In the sample, the character "primitive stick guy" follows you as you move.

This is an example of tracking a user's eyes position in an application.

### 3 - SRDisplayUISample

In the sample, you can press the Button, toggle the checkbox, move the slider and select the dropdown menu.

This is an example of a 3D interface in an application.

### 4 - SRDisplayPostProcessingSample

This is an example of post processing effects.

### 5 - SRDisplay3DRaycastSample

This is an example using mouse raycasting in an application.

### 6 - SRDisplay2DViewUISample

In this sample, a window with an interactable UI will be displayed on your second monitor.

This is an example of a dual-screen application.
