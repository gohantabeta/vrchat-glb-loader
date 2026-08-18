# About

![rect66626](https://github.com/user-attachments/assets/91a1a71b-bc9b-412b-8b1d-8eee81eb0db1)

This 3D Model Loader can download and reconstruct 3D Models inside a VRChat World.
GLB and VRM are supported.

This reconstructs :
* Meshes
* Materials
* Textures (if pre-converted, see https://feedback.vrchat.com/udon/p/whitelist-imageconversionloadimage-in-udon )
* Scenes

The following are not supported yet :
* Bones ( See https://feedback.vrchat.com/udon/p/whitelist-unityengineboneweight-in-udon )
* Armatures
* Animations
* Blendshapes
* Camera
* Lights

## Download

[Download the latest release here](https://github.com/vr-voyage/vrchat-glb-loader/releases/latest)

## Demo video

### GLB (Using Blender)

[demo-vrchat-blender.webm](https://github.com/user-attachments/assets/7937a0db-808a-4735-b7de-033ae9986b31)

This uses the following add-on was used to preconvert the textures :
https://github.com/vr-voyage/blender-glb-extension-gpu-formats

### VRM (Using VRoid Studio)

[demo-vrchat-vrm-tex-converter.webm](https://github.com/user-attachments/assets/de6c966e-88fb-4f49-b5df-03273d016dea)

This uses the following software to preconvert the textures
https://github.com/vr-voyage/glb-textures-converter-rust

### Previous demo

[out.mp4](https://github.com/vr-voyage/vrchat-glb-loader/assets/84687350/d2b4e901-8e4d-4823-acd9-ce4d210acc25)

Showcased assets :
* **by__Rx**'s [Salty Snack | Firearm | Game Ready](https://sketchfab.com/3d-models/salty-snack-firearm-game-ready-702411980d904abc974efef9ba4e47d5)
* **carlcapu9**'s [Post Apocalyptic Office](https://sketchfab.com/3d-models/post-apocalyptic-office-ace3403d966d4201b1a376cfdcca7a5a)

## Test world

You can test the loader in the following world :

https://vrchat.com/home/launch?worldId=wrld_a74abb7d-a423-44bb-a7ea-3bc5e8281dde

## Limitations

### Textures need to be preconverted

https://feedback.vrchat.com/udon/p/whitelist-imageconversionloadimage-in-udon

The method LoadImage being unavailable through Udon, I need to preconvert the textures in advance to be able to use this

### Bones are not supported

https://feedback.vrchat.com/udon/p/whitelist-unityengineboneweight-in-udon

Udon prevents access to the members of the BoneWeight structure. Without this structure, it is impossible to represent the bones weight, making the whole armature support impossible through standard means.

vrc vcc package 更新 Unity画面上からVCCのパッケージ更新はUnityの画面上から直接行うことはできず、一度Unityを閉じてVCC（VRChat Creator Companion）のアプリから操作する必要があります。以下の手順でアップデートを実施してください。Unityを閉じる現在作業中のプロジェクトを開いている場合は、Unityを一度終了します。VCCを開くPCでVCC（VRChat Creator Companion）アプリを起動します。プロジェクトを選択左側のメニューから「Projects」を開き、更新したいプロジェクト名をクリックします。Packageの更新プロジェクト管理画面（Manage Project）の「Packages」一覧で、更新があるパッケージ（VRCSDKやModular Avatarなど）の右側に更新ボタン（矢印マークやUpdateボタン）が表示されるので、それをクリックします。Unityを開き直す更新が完了したら、同じ画面の「Open Project」からUnityを起動して完了です。また、非公式ツールとしてパッケージの一括アップデートが可能な ALCOM を導入している場合は、そちらを経由してアップデートを行うことも可能です。3 件のサイトVCCって何なの？ 導入方法から、VRChatへのアップロードTools. 「Tools」タブでは、VRChatコンテンツの作成とテストに役立つ外部アプリケーションが紹介されています...メタカル最前線VRChat用Unity改変の便利ツールと具体的な応用 - noteVCCの互換ツール、「ALCOM」. 動作が軽くて安定してて最高です。 入れたパッケージの一括アップデートや、新しくプロ...note『VRChat』にアバターをアップロードしよう！『Unity』や ...必要なツールをダウンロードしよう！ 今回はこの娘をアップロードしていきます。 さっそく、アバターをアップロードするために...バーチャルライフマガジンあなたが話した内容: Package自体の改造をしています。リポジトリのコードを直接参照するのではなく、VCCでPackageをON/OFFした際に生成更新されるVCCProjectName\Packages\io.github.userName.repoNameを参照しているようで、コードの改変のたびにUnityの再起動とPackageのON/OFFという時間がかかります。VCC（UPM）パッケージの開発時に、毎回Unityを再起動したりVCCでON/OFFしたりする必要はありません。Unityのパッケージ管理（UPM）の仕組みを利用し、Packageを「ローカル（Local）参照」に変更することで、コードの変更がUnityにリアルタイムで自動反映されるようになります。1. 開発用パッケージを「ローカル参照」にするUnityが自動生成する Packages/ フォルダ内のコードは、VCCが管理するキャッシュ（実体は AppData 内など）へのリンクやコピーであるため、直接編集すると同期が崩れます。これを防ぐために自分の開発リポジトリ（フォルダ）を直接Unityに登録します。Unityプロジェクトを開く画面上部メニューの Window ＞ Package Manager を開く左上の ＋ ボタン（プラスマーク）をクリックするAdd package from disk... を選択する開発しているパッケージ（リポジトリ）のフォルダ内にある package.json を選択して開くこれにより、Unityはリポジトリのコードを直接参照（シンボリックリンクのような状態）します。2. VCC側での競合を防ぐ（重要）Unity側でローカル登録を行ったら、VCCによる自動上書きを防ぐため、VCCのプロジェクト管理画面から該当パッケージを「Uninstall」または「OFF」にしてください。理由: Unityの Packages/manifest.json にローカルパスが書き込まれるため、VCC側でONにしたままだと競合やエラーの原因になります。3. コード改変時のワークフロー（爆速化）設定完了後は、以下の手順だけで開発が可能になります。VS Codeや Rider などの外部エディタで、リポジトリのコードを直接書き換えて保存するUnityの画面に戻る（フォーカスを合わせる）Unityが自動でコードの変更を検知し、数秒で再コンパイルが走る（Unityの再起動は不要）注意点：アセンブリ定義（Assembly Definition）の設定もしコードを変更してもUnityが検知しない（再コンパイルが走らない）場合は、パッケージ内に .asmdef（Assembly Definition）ファイルが正しく配置されているか確認してください。スクリプトと同じフォルダ（または親フォルダ）に .asmdef がないと、Unityがパッケージ内のコード変更を監視対象に含めない場合があります。次に進むために、以下の情報について教えていただけますか？パッケージ内に .asmdef ファイルは既に作成されていますか？開発中のパッケージは、他の人への配布（VCCリポジトリへの登録）を想定していますか？