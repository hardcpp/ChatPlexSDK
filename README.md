# ChatPlex SDK

Game-agnostic Unity modding SDK. It provides generic components and
utilities for building mods, plus the module system and services that
host plugins use to manage them.

- Repository: <https://github.com/hardcpp/ChatPlexSDK>
- License: MIT (see [LICENSE](LICENSE))

This repository contains only the game-agnostic `CP_SDK` namespace.
Game-specific code lives in a separate layer — for example
`CP_SDK_BS` in
[ChatPlexSDK_BS](https://github.com/hardcpp/ChatPlexSDK_BS), used by
Beat Saber mods.

## Host integration

A host plugin configures the SDK once, then drives its lifecycle:

```csharp
CP_SDK.ChatPlexSDK.Configure(logger, "MyGame", "./", CP_SDK.ERenderPipeline.BuiltIn);
CP_SDK.ChatPlexSDK.OnAssemblyLoaded();
CP_SDK.ChatPlexSDK.OnUnityReady();   // #if CP_SDK_UNITY
CP_SDK.ChatPlexSDK.InitModules();
```

`ChatPlexSDK` (`CP_SDK/ChatPlexSDK.cs`) exposes the shared state
(`Logger`, `ProductName`, `ProductVersion`, `BasePath`,
`RenderPipeline`, `ActiveGenericScene`, embedded asset bundle), fires
generic scene events (`Fire_OnGenericMenuSceneLoaded`,
`Fire_OnGenericPlayingScene`, …), and tears everything down through
`OnUnityExit()` / `OnAssemblyExit()`.

`ChatPlexService` links the host to `https://api.chatplex.org/` over
JSON-RPC and exposes the resulting `Token`, `State`,
`ActiveSubscription`, and `UnlockedFeatures` (see
`OnTokenReady(Action)`). It is started and stopped internally by
`ChatPlexSDK.OnUnityReady()` / `OnUnityExit()`.

## Modules

Mods declare a module by deriving from `ModuleBase<T>` (or
implementing `IModuleBase` directly). `ChatPlexSDK.InitModules()`
scans every loaded assembly for concrete `IModuleBase` types,
instantiates and sorts them by `FancyName`, then activates the ones
whose `ActivationType` matches.

```csharp
internal class MyModule : CP_SDK.ModuleBase<MyModule>
{
    public override CP_SDK.EIModuleBaseType            Type            => CP_SDK.EIModuleBaseType.Integrated;
    public override string                             Name            => "My Module";
    public override string                             Description     => "…";
    public override bool                               UseChatFeatures => false;
    public override bool                               IsEnabled       { get; set; }
    public override CP_SDK.EIModuleBaseActivationType  ActivationType  => CP_SDK.EIModuleBaseActivationType.OnStart;

    protected override void OnEnable()  { /* subscribe / start */ }
    protected override void OnDisable() { /* unsubscribe / stop */ }
}
```

| Member                                                    | Purpose                                                                                                                 |
|-----------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------|
| `Type`                                                    | `Integrated` (shown in the SDK menu, with an enable/disable toggle) or `External` (activated without menu integration). |
| `Name` / `FancyName` / `Description` / `DocumentationURL` | Identity shown in the SDK UI. `FancyName` and `DocumentationURL` default to `Name` and `string.Empty`.                  |
| `UseChatFeatures`                                         | Whether the module needs the chat services.                                                                             |
| `IsEnabled`                                               | Enable state; the module persists it (e.g. in its own config).                                                          |
| `ActivationType`                                          | `Never`, `OnStart`, or `OnMenuSceneLoaded`.                                                                             |
| `GetSettingsViewControllersImplementation()`              | Optional settings UI, returned as a `(left, main, right)` tuple of `UI.IViewController`s.                               |

## Components

| Namespace            | Contents                                                                                                                                                                                                                                                                                                                                                                                                    |
|----------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `CP_SDK`             | `ChatPlexSDK`, `ChatPlexService`, `ModuleBase<T>` / `IModuleBase`, `CPConfig`.                                                                                                                                                                                                                                                                                                                              |
| `CP_SDK.Animation`   | Animated-image loading and playback: GIF, APNG, and WEBP decoders, `AnimationLoader`, and `AnimationControllerManager`.                                                                                                                                                                                                                                                                                     |
| `CP_SDK.Chat`        | Platform-agnostic chat: `IChatService`, `IChatMessage`, `IChatUser`, `IChatChannel`, emotes/badges and other resource providers. `Chat.Service` multiplexes the built-in and externally registered services; `RegisterExternalService(IChatService)` adds a new platform. The built-in implementation is Twitch (`Chat/Services/Twitch`, Helix/EventSub, badges, cheermotes, 7TV/BTTV/FFZ emote providers). |
| `CP_SDK.Config`      | `JsonConfig<T>` JSON configuration base class and `JsonConverters` for `Color`, `Color32`, `Quaternion`, `Vector2`, and `Vector3`.                                                                                                                                                                                                                                                                          |
| `CP_SDK.Extensions`  | `StringU` string helpers.                                                                                                                                                                                                                                                                                                                                                                                   |
| `CP_SDK.Logging`     | `ILogger` abstraction with Console, IPA, MelonLoader, and Unity adapters.                                                                                                                                                                                                                                                                                                                                   |
| `CP_SDK.Misc`        | `Base64`, `CRC`, `FastCancellationToken`, embedded `Resources` loading, `RingBuffer`, `Time`, and vendored SharpZipLib (renamed `BSP_ICSharpCode.SharpZipLib`).                                                                                                                                                                                                                                             |
| `CP_SDK.Network`     | `IWebClient` / `WebClientCore` / `WebClientUnity`, `JsonRPCClient`, `WebSocketClient`, `RateLimitInfo`, and vendored LiteNetLib / websocket-sharp (renamed `CP_SDK_LiteNetLib` / `CP_SDK_WebSocketSharp`).                                                                                                                                                                                                  |
| `CP_SDK.OBS`         | OBS Studio WebSocket service (`OBS.Service`): scenes, transitions, studio mode, streaming, recording, and source/mute control.                                                                                                                                                                                                                                                                              |
| `CP_SDK.Pool`        | `ObjectPool<T>` / `CollectionPool<T>` / `ListPool<T>` plus thread-safe `MT*` variants.                                                                                                                                                                                                                                                                                                                      |
| `CP_SDK.Security`    | `SHA1`, `SHA256`, and `CryptoRandom`.                                                                                                                                                                                                                                                                                                                                                                       |
| `CP_SDK.UI`          | `UISystem`, `ViewController`, `FlowCoordinator`, `ScreenSystem`, `ModMenu` / `ModButton`, `LoadingProgressBar`, `Tooltip`, default components/factories, and the main/settings views.                                                                                                                                                                                                                       |
| `CP_SDK.Unity`       | `FontManager`, `Texture2DU`, `SpriteU`, `TextMeshProU`, enhanced-image particle providers, `MTThreadInvoker` / `MTMainThreadInvoker` / `MTCoroutineStarter` thread helpers, `PersistentSingleton`, and OpenType font parsing.                                                                                                                                                                               |
| `CP_SDK.VoiceAttack` | TCP client for VoiceAttack: reference-counted `Service` with an `OnCommandExecuted` event.                                                                                                                                                                                                                                                                                                                  |
| `CP_SDK.XRInput`     | `XRInputSystem`, `XRController`, `XRLaserPointer`, and `XRGraphicRaycaster`.                                                                                                                                                                                                                                                                                                                                |
| `CP_SDK.XUI`         | Tree-like, declarative UI builder on top of `CP_SDK.UI`: H/V/grid layouts, buttons, text, toggles, sliders, dropdowns, tab/segmented controls, color input, scroll views, spacers, and `Templates`.                                                                                                                                                                                                         |

Embedded resources under `_Resources/` include UI sprites, the
`libwebp` / `libwebpdemux` native codecs (installed to `Libs/Natives/`
at startup), and per-render-pipeline / Unity-version asset bundles
(`CP_SDK.{BuiltIn,URP}.u{year}.bundle`) loaded by `OnUnityReady()`.

