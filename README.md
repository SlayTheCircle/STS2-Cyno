# STS2-Cyno · 赛诺

[English](README.en.md)

赛诺围绕时机、正法和凭依构筑。把握出牌时机可触发额外效果。首发包含 86 张主卡、5 件遗物和 3 种药水。

游戏支持仅跟随官方稳定版与 Beta 分支各自的最新版，不为旧版本提供 LTS 或持续兼容维护。支持政策见[版本与兼容约定](docs/dev/versioning.md)。

## 获取与安装

工坊订阅入口：[角色模组](https://steamcommunity.com/sharedfiles/filedetails/?id=3849033636) · [必需依赖 RitsuLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295)。

先安装 [RitsuLib 0.6.16 或更高版本](https://github.com/BAKAOLC/STS2-RitsuLib/releases)。关闭游戏，从 [GitHub Release](https://github.com/SlayTheCircle/STS2-Cyno/releases/tag/v0.1.0) 下载对应分支的安装包，将压缩包内的 `STS2-Cyno/` 放入游戏的 `mods/` 目录。正式版 0.111.1 选 `game-0.111.1.zip`，Beta 0.114.0 选 `game-0.114.0.zip`。已有旧版时，先将旧目录移出 `mods/`。

## 开发

前置:Bash、Python 3.11+、由 `global.json` 选择的 .NET SDK。完整素材构建还需要 Godot 4.5.1 标准版及本地美术。游戏引用来自贡献者自己安装的对应游戏分支;RitsuLib 需要完整的 `compat/`、`shared/` 和 `RitsuLib.References.props`。

```bash
cp .local-dev.env.example .local-dev.env   # 在本机配置中填写依赖和工具位置
./scripts/check.sh                 # 源码检查,不要求游戏 DLL 或美术
./scripts/restore-refs.sh          # 从 GAME_DIR 复制对应分支编译引用
./scripts/build.sh --dll-only      # 只编译 DLL
./scripts/check.sh --full          # 完整素材、编译、PCK 检查
```

详细配置、平台范围和构建步骤见[贡献指南](CONTRIBUTING.md)及[构建管线](docs/dev/pipeline.md)。本地开发工作区存在时,先阅读私有入口 `local_dev/README.md`。

## 文档

- [文档导航](docs/README.md) · [开发规范](docs/dev/README.md) · [设计资料](docs/design/README.md) · [技术历史](docs/history/README.md) · [变更记录](CHANGELOG.md) · [路线图](docs/roadmap.md)
- 社区文件:[行为准则](CODE_OF_CONDUCT.md)、[安全策略](SECURITY.md)、[获取帮助](SUPPORT.md)、[贡献署名](CREDITS.md)。

## 许可与素材

原创软件采用 [MIT](LICENSE),具体范围见[许可说明](LICENSING.md)和[第三方说明](THIRD_PARTY_NOTICES.md)。美术母版由本 Mod 自行提供并确认授权范围，可使用自己的本地目录或私有美术仓,不随源码仓公开,也不使用 Git LFS。

本仓库由 [STS2-Template](https://github.com/SlayTheCircle/STS2-Template) 派生。
