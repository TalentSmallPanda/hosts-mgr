# Hosts Manager - Windows Hosts 文件管理器

一个用 C# WinForms 开发的 Windows Hosts 文件管理工具，支持多配置文件快速切换，提供直观的图形界面和迷你小部件功能。**仅支持 Windows 系统。**

## 🚀 主要功能

### 📝 配置管理
- **多配置支持**: 创建和管理多个 Hosts 配置文件（免费版限制5个）
- **即时编辑**: 实时编辑配置名称和内容
- **一键保存**: 快速保存所有配置更改

### 🎯 双界面模式
- **主界面**: 完整的配置编辑器，支持新建、删除、编辑配置
- **Mini 模式**: 紧凑的悬浮窗口，快速切换激活状态
- **一键切换**: 主界面和 Mini 模式无缝切换

### 🔧 系统集成
- **管理员权限**: 自动检测并请求管理员权限
- **单例运行**: 防止多实例同时运行
- **系统托盘**: 最小化到系统托盘，支持右键菜单
- **DNS 刷新**: 自动刷新 DNS 缓存使更改生效

### 🎨 界面特性
- **现代化 UI**: 使用 Microsoft YaHei 字体，支持 emoji 图标
- **拖拽移动**: Mini 窗口支持鼠标拖拽
- **圆角设计**: Mini 窗口采用圆角设计
- **状态指示**: 清晰显示配置激活状态

## 📁 项目结构

```
hosts-mgr/
├── Program.cs          # 程序入口点，权限检查和单例控制
├── HostsMgr.cs         # 主要业务逻辑和UI实现
└── README.md           # 项目文档
```

## 🛠️ 开发环境

### 必装插件
- **C# Dev Kit** (Microsoft 官方出品) ⭐⭐⭐⭐⭐
  
  必装！这是一个"全家桶"。装了它，会自动安装 C# 基础插件、.NET 运行时工具。
  它能让你的 VS Code 拥有类似 Solution Explorer（解决方案资源管理器）的功能。

- **IntelliCode for C# Dev Kit** (Microsoft 官方)

### 必装环境
VS Code 只是个编辑器，它本身不能运行 C#。你需要去微软官网下载：
- **.NET 8 SDK** (或者 .NET 6 SDK)
- 下载地址: https://dotnet.microsoft.com/zh-cn/download/dotnet/thank-you/sdk-8.0.201-windows-x64-installer

装完后，打开 cmd 输入 `dotnet --version`，有显示版本号就算成功。

## 🚀 快速开始

### 初始化 WinForms 项目
```bash
dotnet new winforms -n hosts-mgr
```

### 运行项目
```bash
dotnet run
```
### 热更新
```bash
dotnet watch run --no-hot-reload
```

## 📦 打包部署

### 方式一：现代化 .NET 项目打包

#### 1. 推荐：单文件打包 (最清爽)
生成一个单独的 `.exe` 文件。
*(前提：对方电脑需要有 .NET 运行环境，Win10/11 通常都有)*

```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

#### 2. 普通打包 (散装文件)
生成一个 .exe 和一堆 .dll 文件。调试方便，但文件夹很乱。
```bash
dotnet publish -c Release -r win-x64 --self-contained false
```

### 方式二：传统单文件编译 (复古方式)

项目还提供了一个完整的单文件版本 `Backups/HostsMg.cs`，可以直接用 C# 编译器打包：

#### 准备工作
1. 将 `Backups/HostsMg.cs` 复制到桌面
2. （可选）准备一个图标文件 `app.ico` 放在桌面（用于程序图标）

#### 编译命令

**有图标版本**：
```bash
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /win32icon:$env:userprofile\Desktop\app.ico /out:$env:userprofile\Desktop\HostsMg.exe $env:userprofile\Desktop\HostsMg.cs
```

**无图标版本**（如果不想准备图标文件，使用默认图标）：
```bash
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:$env:userprofile\Desktop\HostsMg.exe $env:userprofile\Desktop\HostsMg.cs
```
*📦 极致精简：生成的 exe 文件不到 30KB*

#### 优势
- **零依赖**: 不需要 .NET SDK，只要有 .NET Framework 运行时即可
- **单文件**: 整个项目就是一个 cs 文件
- **便携**: 复制文件到任何地方都能编译
- **复古**: 体验传统 C# 开发方式

### 参数解释
- `-c Release`: 发布模式 (优化代码，去调试信息，跑得快)
- `-r win-x64`: 目标系统 (Windows 64位)
- `--self-contained false`: 不内置环境 (体积小，几百KB；设为 true 则内置环境，体积大，几百MB)
- `-p:PublishSingleFile=true`: 单文件 (把 dll 全吸进 exe 里)

### 输出路径
打包好的文件通常在：
- `\bin\Release\net8.0-windows\win-x64\publish\`

## 💡 使用说明

### 首次运行
1. 程序会自动检测管理员权限，如需要会弹出 UAC 提示
2. 配置文件保存在 `C:\Users\用户名\.hostsmgr\profiles.xml`
3. 首次运行配置目录会自动创建并设置为隐藏

### 主界面操作
- **新建配置**: 点击工具栏的 "➕ 新建" 按钮
- **删除配置**: 选中配置后点击 "❌ 删除" 按钮
- **保存配置**: 点击 "💾 保存" 按钮保存当前更改
- **切换 Mini 模式**: 点击 "🚀 Mini 模式" 按钮
- **重命名配置**: 双击列表中的配置项

### Mini 模式操作
- **切换激活状态**: 勾选/取消勾选配置复选框
- **返回主界面**: 右键菜单选择 "显示主界面"
- **拖拽移动**: 按住标题栏拖拽窗口位置
- **退出程序**: 右键菜单选择 "退出程序"

### 系统托盘
- **显示主界面**: 双击托盘图标或右键菜单选择
- **退出程序**: 右键菜单选择 "退出程序"

## 🔒 安全说明

- 程序需要管理员权限才能修改 `C:\Windows\System32\drivers\etc\hosts` 文件
- 所有 Hosts 文件修改都会添加特殊标记，便于识别和管理
- 程序会自动备份原始 Hosts 内容，避免数据丢失

## 📝 技术实现

### 核心技术栈
- **.NET 8 WinForms**: 图形界面框架
- **XML 序列化**: 配置数据持久化
- **Windows API**: 系统权限检测和文件操作
- **Mutex**: 单例程序控制

### 关键特性
- **权限管理**: 自动检测和请求管理员权限
- **配置隔离**: 用户配置与系统 Hosts 文件分离管理
- **实时生效**: 修改后自动刷新 DNS 缓存
- **状态同步**: 主界面和 Mini 模式状态实时同步

## 🐛 注意事项

1. **管理员权限**: 程序必须以管理员身份运行
2. **防病毒软件**: 某些防病毒软件可能会误报，请添加信任
3. **系统兼容性**: 仅支持 Windows 系统
4. **配置限制**: 最多支持 10 个配置文件（如有需要可以自己去改源码，参照上面单文件打包的说明）
