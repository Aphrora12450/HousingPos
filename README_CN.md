# HousingPos

> **本仓库是基于 [Bluefissure/HousingPos](https://github.com/Bluefissure/HousingPos) 修改的版本。**
> 原作者：Bluefissure；修改者：极光。
> 主要改动：适配国服/国际服 Dalamud API 15（15.0.4.3 / net10.0）；取消保存室内家具布局时的装修权限限制；新增 MakePlace 一键快速摆放联动；全界面汉化。详见 [提交记录](https://github.com/Aphrora12450/HousingPos/commits/master) 与 [Releases](https://github.com/Aphrora12450/HousingPos/releases)。

[![EN doc](https://img.shields.io/badge/doc-EN-brightgreen)](https://github.com/Aphrora12450/HousingPos/blob/master/README.md)

HousingPos 是一个可读取并保存FF14房屋家具位置预设的Dalamud插件。 
它可以保存当前的房屋家具放置预设并在之后应用他们。

![quicker_27a98420-c717-4735-b3d6-5c331655c59d.png](https://i.loli.net/2021/01/18/GS6HkexFmKjJn5v.png)

## 安装

### 从插件仓库安装（推荐）

在 Dalamud 的「设置 → 实验性功能 → 自定义插件仓库」中添加以下地址：

`https://raw.githubusercontent.com/Aphrora12450/HousingPos/master/pluginmaster.json`（国服构建）

国际服请改用：`https://raw.githubusercontent.com/Aphrora12450/HousingPos/master/pluginmaster-global.json`

保存后打开插件安装器，搜索 `HousingPos` 并安装即可。

### 手动安装

也可以从 [Releases](https://github.com/Aphrora12450/HousingPos/releases) 下载 zip，或通过开发者插件位置加载编译输出中的 `HousingPos.dll`。原版的插件仓库安装方式见[这个页面](https://github.com/Bluefissure/DalamudPlugins/tree/Bluefissure)。

在游戏中使用 `/xhouse` 命令来打开配置面板。

## 指示

请在进入房间前清空家具列表。之后只要进入房屋，家具列表就会自动完成读取（本修改版不再需要装修权限，也不需要打开 `布置家具` 页面）。

BDTH: 启用BDTH后，本插件将与 [BDTHPlugin](https://github.com/LeonBlade/BDTHPlugin) 整合。点击设置按钮将会自动调用BDTH的放置命令。 

### MakePlace 一键摆放

需要先安装并加载 [MakePlacePlugin](https://github.com/jawslouis/MakePlacePlugin)（本仓库的国服/国际服兼容构建）。

1. 回到自己房屋的室内，在「布置家具」中切换到旋转（Rotate）模式。
2. 打开 `/xhouse`，勾选 `MakePlace`，点击 `一键摆放（MakePlace）`。
3. MakePlace 会导入 HousingPos 的当前预设，并一次性快速摆放所有能匹配上的家具。

注意：只会移动房屋里已经摆好的同款家具，不会从背包或仓库取家具；MakePlace 的已选楼层和摆放间隔设置仍然生效。此联动目前只支持 HousingPos 的室内预设。

### 全屋导入/导出

复制：将家具列表复制到剪贴板。同时会获得提示：将？个物品复制到了剪贴板。仅用于采购家具，保存预设请使用导入/导出。  

导出：将家具位置预设导出到剪贴板。提示：将？个物品导出到了剪贴板。  

导入：将家具位置预设从剪贴板导入到插件。提示：从剪贴板导入了？个物品。   

### 创建/导出家具组合

分组：
- 点击 `分组` 按钮后进入分组模式，可添加家具到分组内，其中第一个家具会被当作基准，其余的通过相对坐标计算。
- 选择完成后再点击一下`分组中`按钮即可退出分组模式，刚刚分组的家具会被附加进第一个家具的数据中，此时使用单独导出即可将该家具组合导出。
- 勾选 `单独导出` 可以单独导出某个家具或分组。
- 应用分组是需要在XYZR处手动更改基准家具的坐标（和BDTH坐标保持一致），然后组内其余家具便会自动计算更新后的坐标。

### 屏幕绘制

屏幕绘制：在屏幕上绘制家具。 

### 通过云服务导出与导入

云导出/云导入：
- 类似于全屋导出/导入,可在点击后出现的界面中更改上传地址（需建立 [后端](https://github.com/lclichen/BackendForHousingPos)）。
- 推荐使用 [IMEPlugin](https://github.com/Bluefissure/IMEPlugin) 进行中文输入。
- 可选输入内容：位置（对全屋风格选择或许有用）、房屋类型（可用于区分房屋大小）、标签（可 `自订标签` ）、署名（可选 `匿名`）。


## 常见问题

- 我可以使用本工具获取别人的家具预设吗?

  原版只能读取你 **具有装修权限** 的房屋中的家具。本修改版取消了这一限制：进入房屋后即可读取当前加载的室内家具布局（仍只支持室内家具）。请只在获得房主同意的情况下导出或使用他人的装修方案。

## 致谢

- 原作者：[Bluefissure](https://github.com/Bluefissure)，原始仓库：[Bluefissure/HousingPos](https://github.com/Bluefissure/HousingPos)，以及所有为原项目做出贡献的人。
- 本仓库是基于原仓库的修改版，由 极光 维护。
