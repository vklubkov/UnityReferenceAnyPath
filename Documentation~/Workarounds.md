# Workarounds

*Search for the title (e.g., `WORKAROUND #1`) to find where the workaround is applied.*

## WORKAROUND #1

I have to programmatically preserve the aspect ratio of an image when it is scaled during the parent UI window resize, until min width is reached (when the scaling stops).

In theory, this could work using styles only, but doesn't seem to be achievable.

## WORKAROUND #2

A direct call to `UnloadUnusedAssetsImmediate()` in `OnDetach` of a `VisualElement` results in a soft
lock (the UI becomes unresponsive but other code continues to execute) when
exiting the Editor. 

Was reproduced on Linux using Unity 6000.5.2f1.