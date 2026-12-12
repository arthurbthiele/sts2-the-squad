using Godot;

namespace TheSquad;

// The node version of a spliced image, for things that are animated scenes rather than textures: a rectangle cut
// into vertical strips, each showing a different layer.
public static class SplicedControl
{
    private const float LAYOUT_TOLERANCE = 0.0005f;

    // Strip N shows the part of layer N that lies under it, as if the layers were stacked and each strip were a
    // window onto a different one. Every layer is stretched to the whole rectangle.
    public static Control CreateFromMatchingStrips(IReadOnlyList<Control> layers)
    {
        var root = CreateRoot();
        var stripWidth = 1f / layers.Count;

        for (var layerIndex = 0; layerIndex < layers.Count; layerIndex++)
        {
            var stripStart = stripWidth * layerIndex;
            var strip = AddStrip(root, layers[layerIndex]);
            SetHorizontalAnchors(strip, stripStart, stripStart + stripWidth);
            StretchAcrossWholeRectangle(layers[layerIndex], stripStart, stripWidth, 0f);
        }

        return root;
    }

    // Every strip shows the same part of its own layer: the part around focalPoint, a fraction of the width.
    // Layers keep the layout they were built with, inside a frame the size of the whole rectangle.
    //
    // The strips divide up the part of the rectangle that is on screen, not the rectangle itself. The game puts
    // character select backgrounds in a container much larger than the screen, and strips spread across all of
    // that would mostly be out of view.
    public static Control CreateFromFocalStrips(IReadOnlyList<Control> layers, float focalPoint)
    {
        var root = CreateRoot();
        var frames = layers.Select((layer) => AddFrame(layer)).ToList();
        var strips = frames.Select((frame) => AddStrip(root, frame)).ToList();
        var laidOutFor = (Start: float.NaN, End: float.NaN);

        void LayOutAcrossVisiblePart()
        {
            var visiblePart = GetVisiblePart(root);
            if (IsSameLayout(visiblePart, laidOutFor)) return;
            laidOutFor = visiblePart;

            var stripWidth = (visiblePart.End - visiblePart.Start) / strips.Count;
            for (var stripIndex = 0; stripIndex < strips.Count; stripIndex++)
            {
                var stripStart = visiblePart.Start + stripWidth * stripIndex;
                var stripCentre = stripStart + stripWidth / 2f;
                SetHorizontalAnchors(strips[stripIndex], stripStart, stripStart + stripWidth);
                StretchAcrossWholeRectangle(frames[stripIndex], stripStart, stripWidth, stripCentre - focalPoint);
            }
        }

        // Checked every frame because the container can move or be resized after the background is added.
        root.TreeEntered += () => root.GetTree().ProcessFrame += LayOutAcrossVisiblePart;
        root.TreeExiting += () => root.GetTree().ProcessFrame -= LayOutAcrossVisiblePart;

        return root;
    }

    private static Control CreateRoot()
    {
        var root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        return root;
    }

    private static Control AddFrame(Control layer)
    {
        var frame = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        frame.AddChild(layer);
        return frame;
    }

    private static Control AddStrip(Control root, Control content)
    {
        var strip = new Control { ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };
        strip.AddChild(content);
        root.AddChild(strip);
        return strip;
    }

    // The left and right edges of the screen, as fractions of the control's width.
    private static (float Start, float End) GetVisiblePart(Control control)
    {
        var transformToScreen = control.GetGlobalTransformWithCanvas();
        var widthOnScreenPx = control.Size.X * transformToScreen.Scale.X;
        if (widthOnScreenPx <= 0f) return (0f, 1f);

        var leftEdgeOnScreenPx = transformToScreen.Origin.X;
        var screenWidthPx = control.GetViewportRect().Size.X;
        return (-leftEdgeOnScreenPx / widthOnScreenPx, (screenWidthPx - leftEdgeOnScreenPx) / widthOnScreenPx);
    }

    private static bool IsSameLayout((float Start, float End) first, (float Start, float End) second)
    {
        return Mathf.Abs(first.Start - second.Start) < LAYOUT_TOLERANCE
            && Mathf.Abs(first.End - second.End) < LAYOUT_TOLERANCE;
    }

    // Anchors are fractions of the parent, and the parent here is a strip, so these undo the strip: the control
    // ends up the size of the whole rectangle the strip was cut from, moved sideways by shift (a fraction of that
    // rectangle's width). In strip units, the rectangle starts stripStart / stripWidth to the left of the strip
    // and is 1 / stripWidth strips wide.
    private static void StretchAcrossWholeRectangle(Control control, float stripStart, float stripWidth, float shift)
    {
        var left = (shift - stripStart) / stripWidth;
        SetHorizontalAnchors(control, left, left + 1f / stripWidth);
    }

    private static void SetHorizontalAnchors(Control control, float left, float right)
    {
        control.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        control.AnchorLeft = left;
        control.AnchorRight = right;
    }
}
