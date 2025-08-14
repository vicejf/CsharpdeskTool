# FloatingWindowDemo

## 简介

FloatingWindowDemo 是一个使用 WPF 开发的浮动窗口应用程序，具有以下特性：

- **可拖动：** 允许用户通过拖动窗口在屏幕上自由移动。
- **透明度调整：** 鼠标悬停时显示完整透明度，鼠标离开时降低透明度，提供更好的视觉体验。
- **切换桌面：** 快速切换到下一个桌面。
- **动画效果：** 窗口加载和透明度变化时具有平滑的动画效果。
- **关闭程序：** 右键单击窗口关闭程序。

## 功能特性

- **拖动功能：**
  - 按住鼠标左键可以在屏幕上拖动窗口。
  - 拖动时，光标会变为特定的拖动光标。

- **透明度调整：**
  - 鼠标进入窗口时，窗口透明度变为 100%。
  - 鼠标离开窗口时，窗口透明度降低到 50%。

- **切换桌面：**
  - 快速双击窗口可以切换到下一个桌面。

- **动画效果：**
  - 窗口加载时，具有淡入动画效果。
  - 透明度变化时，具有平滑的过渡动画效果。

## 使用方法

1.  **编译：** 使用 Visual Studio 打开项目并编译。
2.  **运行：** 运行编译后的可执行文件。
3.  **操作：**
    - 拖动：按住鼠标左键拖动窗口。
    - 切换桌面：快速双击窗口。
    - 关闭：右键单击窗口。

## 开发环境

-   **IDE：** Visual Studio 2022
-   **.NET 版本：** .NET 8
-   **编程语言：** C#
-   **WPF**

## 依赖项

-   System.Runtime.InteropServices
-   WindowsBase
-   PresentationFramework
-   PresentationCore

## 目录结构

````````markdown
FloatingWindowDemo/
├── FloatingWindowDemo.csproj       # 项目文件
├── MainWindow.xaml             # 主窗口 XAML 文件
├── MainWindow.xaml.cs          # 主窗口 C# 代码文件
├── App.xaml                    # 应用程序 XAML 文件
├── App.xaml.cs                 # 应用程序 C# 代码文件
├── Resources/                  # 资源文件夹
│   └── Cursor_drag_move.cur    # 自定义拖动光标
└── README.md                   # 说明文档
````````

## 注意事项

-   确保你的开发环境满足所需的依赖项。
-   如果切换桌面功能无法正常工作，请检查是否已启用虚拟桌面。

## 许可证

本项目使用 MIT 许可证。

## 贡献

欢迎提交 issue 和 pull request。