# Smart-Net-Data-Compatibility

[![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Data.Compatibility.svg)](https://www.nuget.org/packages/Usa.Smart.Data.Compatibility)

Compatibility bridge between [Smart.Data.Accessor](https://github.com/usausa/Smart-Net-Data-Accessor) and [Smart.Data.Mapper](https://github.com/usausa/Smart-Net-Data-Mapper).

Provides `AccessorPropertySelector`, which enables `Smart.Data.Mapper` to map rows using the `[Name]` and `[Ignore]` attributes of `Smart.Data.Accessor`.

Column names are matched case-insensitively, and `user_id` also matches `UserId`. `[Naming]` is not referenced, because it is specified on the accessor side.

## Usage

```csharp
// Set at startup before the first query
SqlMapperConfig.Default.PropertySelector = AccessorPropertySelector.Instance;
```

* `[Name]` of `Smart.Data.Mapper` is not referenced
* Only applies to result mapping, not to parameters and `Smart.Data.Mapper.Builders`
