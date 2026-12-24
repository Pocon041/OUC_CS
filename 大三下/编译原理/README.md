# 编译原理实验报告 Typst 模板

基于学校 Word 模板复刻的 Typst 版编译原理实验报告模板，排版更优雅，写作更高效。

## 文件结构

```
.
├── template.typ   # 模板文件（封面、目录、样式定义）
├── main.typ       # 报告正文（填写内容的地方）
└── README.md
```

## 快速开始

1. 安装 [Typst](https://typst.app/)（或使用在线编辑器 [typst.app](https://typst.app/)）
2. 修改 `main.typ` 中的报告参数：

```typst
#show: report.with(
  title: "编译原理实验报告",
  experiments: ("实验1：词法分析", "实验2：语法分析"),
  members: (("张三", "2024001"),),
  date: "2026年5月1日",
)
```

3. 编译：

```bash
typst compile main.typ
```

## 模板特性

- **封面**：标题居中，实验名左对齐，成员信息与日期右下角
- **自动目录**：样式统一，间距合理
- **正文排版**：首行缩进 2em，1.0em 行间距，宋体 + Times New Roman
- **代码块**：浅灰背景，圆角边框
- **三线表**：CVPR 风格，顶线/底线 1.5pt，表头分隔线 0.75pt
- **图表题注**：表题注在上方，图题注在下方，编号加粗，支持交叉引用

## 可用函数

### `exp-title(title)`

实验大标题，居中加粗，22pt。

```typst
#exp-title("实验1：词法分析")
```

### `exp-section(number, title)`

实验小节标题，带中文编号（一、二、三...），靠左，15pt。

```typst
#exp-section(1, "实验目的")
#exp-section(2, "实验内容")
```

### `three-line-table(columns, ..cells)`

CVPR 风格三线表，前 `columns` 个参数为表头行。

```typst
#figure(
  three-line-table(
    columns: 3,
    [列A], [列B], [列C],
    [数据1], [数据2], [数据3],
  ),
  caption: [表格标题],
) <tab:my-table>
```

### 插入图片

```typst
#figure(
  image("screenshot.png", width: 80%),
  caption: [运行结果截图],
) <fig:my-figure>
```

### 交叉引用

```typst
如 @tab:my-table 所示，结果见 @fig:my-figure。
```

## 页面参数

| 参数 | 值 |
|------|------|
| 纸张 | A4 |
| 上下页边距 | 2.5cm |
| 左右页边距 | 3.2cm |
| 正文字体 | 宋体 + Times New Roman |
| 行间距 | 1.0em |
| 首行缩进 | 2em |

## License

MIT
