---
document_id: MS-MCP-STD-011A
title: Dependabot and Central Package Management
version: 1.0.0
status: normative
---

# 11a. Dependabot and Central Package Management (CPM)

## Required setup

- Define all package versions in Directory.Packages.props.
- Do not place Version attributes in PackageReference when CPM governs a project.
- Enable Dependabot updates for NuGet and GitHub Actions.

## Example Directory.Packages.props

```xml
<Project>
  <ItemGroup>
    <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
    <PackageVersion Include="Swashbuckle.AspNetCore" Version="7.0.0" />
    <PackageVersion Include="OpenTelemetry.Extensions.Hosting" Version="1.10.0" />
    <PackageVersion Include="xunit" Version="2.9.2" />
  </ItemGroup>
</Project>
```

## Example Dependabot config

```yaml
version: 2
updates:
  - package-ecosystem: nuget
    directory: "/"
    schedule:
      interval: weekly
    groups:
      microsoft:
        patterns:
          - "Microsoft.*"
          - "Azure.*"
      observability:
        patterns:
          - "OpenTelemetry*"
  - package-ecosystem: github-actions
    directory: "/"
    schedule:
      interval: weekly
```

