# Reference Any Path for Unity

![Logo](.github/logo.png)

Reference any file or folder from Unity Inspector, whether it's inside or outside your Unity project, and then retrieve the file path in your code.


### Features

- **Reference any OS path in the Inspector for use in Editor code.** You can type the path in manually, use drag and drop, or use the open dialogs. You can restrict the path to be File or Folder, or to have a particular extension. Optional symlink, `~` (including on Windows), environment variables, and short paths (Windows-only) expansion is supported. When accessing the referenced path from code, you can get the absolute path, the relative path, the asset path, the asset reference, the package path (including non-asset package paths), and the extension for it.


- **Reference any asset path for use in Editor, and any runtime asset path for use in Runtime.** The reference can be restricted to resource, streaming asset, scene, runtime asset (which can hold any of the above), or to any asset (which is for Editor use). Similar to the path reference, you can restrict the asset to be File or Folder, or to have a particular extension. When accessing the referenced asset from code, you can get the absolute path, the relative path, the asset path, the asset reference, the package path (which in this case is always the same as the asset path), and the extension for the referenced asset. For runtime assets, you can  additionally get the runtime path. Resource, streaming assets and scene references also expose the basic loading methods for use in runtime. For scene assets, you can get the short path, the scene name and the build index, which you can use for loading the scene. Note that in runtime, **no asset reference is stored**, so no asset metadata is preloaded by Unity secretely, you only get the runtime path (and addtional settings, if any). When building the project, errors for runtime references are reported, in which case the build is aborted (this behaviour can be changed in settings).


- **Reference any `*.raw` heightmap as OS path (Editor), asset (Editor), runtime asset, resource, or streaming asset.** This comes with additional settings for flip, bits, byte order, and dimensions. Raw heightmap references also include basic loading methods.


- **Extend the package with your own custom references.** A sample named `Extension Example` is provded. You can install it through the Unity Package Manager to see how this can be done.


## Installation

1. Press the green button with the `<> Code`label above.
2. From there, copy the HTTPS URL of this repository (the one that you would use for cloning the repo).
3. In Unity, open the Package Manager.
4. Click the `+` button and select `Install package from git URL...`
5. Paste the URL and install the package.

## Gettings started

### Code
```csharp
using UnityEngine;
using ReferenceAnyPath;

class GettingStarted : MonoBehaviour {
    [SerializeField] AnyPath _anyPath;
    [SerializeField] AnyResource _anyResource;
}
```
### Inspector

## API

### Editor

#### Paths

Path-based . Only the input field string is stored, and the other paths are calculated when used. May access the disk when processed.

#### Assets

### Runtime

#### Runtime Assets

#### Resources

#### Streaming Assets

#### Scenes


## Known Issues and Limitations

### Nested generics

Nested generics
```csharp
[SerializeField] List<AnyResource<Material>> _resources;
```
are not supported in the built application.

This is a Unity limitation related to the use of conditional serialization (`#if UNITY_EDITOR` around serialized fields), which **Reference Any Path** utilizes internally, with generic classes.

Please don't get blinded by the fact that it works in Editor. In the built application, the results are undefined. You build your project, and it seems to work normally. You build the project one more time, and now the application still runs but the error is output to the console. You build once more - and the application crashes every time you run it.

Yes, Unity announced the overhaul of their serialization system, alongside the transition to Core CLR, but I am not sure whether this is going to be fixed.

I am not actively tracking this issue, so this section may not be up-to-date. I can only advice that you either check it yourself in your Unity version, or simply follow the suggested workarounds, until it is known to be fixed.

#### Suggested workarounds

Either use non-generic classes:
```csharp
[SerializeField] List<AnyResource> _resources;
```
Or subclass the generic ones:
```csharp
public class MaterialResource : AnyResource<Material> { }
[SerializeField] List<MaterialResource> _resources;
```

###

## AI use disclosure

- The logo image was created by AI.
- Some naming and architectural decisions were proposed by AI.
- Some code was generated with AI, then reworked manually.
- Some tooltips, comments, and few parts of this readme were improved by AI.
- AI autocompletion was enabled in the IDE.

## LICENSE

---

[MIT](LICENSE.md)

```
MIT License

Copyright (c) 2024-2026 Vladimir Klubkov

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

[Third Party Notices](Third%20Party%20Notices.md)

This package was originally inspired by (and thus may contain some similarities to) [UnityResourceReference](https://github.com/paulhayes/UnityResourceReference) by Paul Hayes, distributed under MIT license:

```
The MIT License (MIT)

Copyright (c) 2014 Paul Hayes

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```