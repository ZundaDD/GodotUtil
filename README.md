# 如何启用

请在主项目的csproj文件中加入以下代码以启用源生

```
  <ItemGroup>
	  <ProjectReference Include=".\addons\godotutil\CodeGen\CodeGen.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>

  <ItemGroup>
    <Compile Remove="addons\godotutil\CodeGen\**" />
    <EmbeddedResource Remove="addons\godotutil\CodeGen\**" />
  </ItemGroup>
```

然后将`addons/godotutil/CodeGen/CodeGen.csproj`添加到项目sln文件中，确保出现类似以下的配置：

```sln
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "CodeGen", "addons\godotutil\CodeGen\CodeGen.csproj", "{0CB6171A-22F3-4D03-B755-ABF4F835E1BA}"
```
