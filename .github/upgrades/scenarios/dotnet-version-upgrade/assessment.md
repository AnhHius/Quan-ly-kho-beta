# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 2 | 1 require upgrade |
| Total NuGet Packages | 40 | All compatible |
| Total Code Files | 18 |  |
| Total Code Files with Incidents | 5 |  |
| Total Lines of Code | 259 |  |
| Total Number of Issues | 16 |  |
| Proposed Target Framework | net10.0-windows |  |
| Estimated LOC to modify | 15+ | at least 5.8% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Test Coverage | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [Phan_mem_quan_ly_kho_hang\Phan_mem_quan_ly_kho_hang.csproj](assessment/projects/Phan_mem_quan_ly_kho_hang.md) | net8.0-windows | 🟢 Low | 🧪 Recommended | 0 | 15 | 0 | 15+ | Wpf, Sdk Style = True |
| [QuanLyKho.Api\QuanLyKho.Api.csproj](assessment/projects/QuanLyKho.Api.md) | net10.0 | ✅ None | — | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |

🧪 **Test Coverage** — projects risky enough to add behavior-locking tests before upgrading, to catch regressions the upgrade may introduce. Requires the **dotnet-test** plugin.

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 40 | 100.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***40*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 10 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 5 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 25 |  |
| ***Total APIs Analyzed*** | ***40*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| WPF (Windows Presentation Foundation) | 1 | 6.7% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Uri | 3 | 20.0% | Behavioral Change |
| M:System.Uri.#ctor(System.String,System.UriKind) | 2 | 13.3% | Behavioral Change |
| M:System.Windows.Window.#ctor | 2 | 13.3% | Binary Incompatible |
| T:System.Windows.Application | 2 | 13.3% | Binary Incompatible |
| M:System.Windows.Application.#ctor | 1 | 6.7% | Binary Incompatible |
| M:System.Windows.Application.LoadComponent(System.Object,System.Uri) | 1 | 6.7% | Binary Incompatible |
| M:System.Windows.Application.Run | 1 | 6.7% | Binary Incompatible |
| P:System.Windows.Application.StartupUri | 1 | 6.7% | Binary Incompatible |
| T:System.Windows.Markup.IComponentConnector | 1 | 6.7% | Binary Incompatible |
| T:System.Windows.Window | 1 | 6.7% | Binary Incompatible |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [Phan_mem_quan_ly_kho_hang\Phan_mem_quan_ly_kho_hang.csproj](assessment/projects/Phan_mem_quan_ly_kho_hang.md)
- [QuanLyKho.Api\QuanLyKho.Api.csproj](assessment/projects/QuanLyKho.Api.md)


