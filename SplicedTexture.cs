using Godot;
using MegaCrit.Sts2.Core.Models;

namespace TheSquad;

// One image cut into vertical strips, each strip taken from the matching part of a different character's image.
public static class SplicedTexture
{
    private static readonly Dictionary<string, ImageTexture> CACHED_TEXTURES = new();

    public static ImageTexture Get(string cacheKey, Func<CharacterModel, Texture2D> getCharacterTexture)
    {
        if (CACHED_TEXTURES.TryGetValue(cacheKey, out var cachedTexture)) return cachedTexture;

        var images = Squad.CombinedCharacters
            .Select((character) => GetEditableImage(getCharacterTexture(character)))
            .ToList();
        var texture = ImageTexture.CreateFromImage(Splice(images));
        CACHED_TEXTURES[cacheKey] = texture;
        return texture;
    }

    private static Image Splice(IReadOnlyList<Image> images)
    {
        var width = images[0].GetWidth();
        var height = images[0].GetHeight();
        var spliced = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);

        for (var stripIndex = 0; stripIndex < images.Count; stripIndex++)
        {
            var image = images[stripIndex];
            if (image.GetWidth() != width || image.GetHeight() != height)
            {
                image.Resize(width, height);
            }

            var stripStartPx = width * stripIndex / images.Count;
            var stripEndPx = width * (stripIndex + 1) / images.Count;
            var strip = new Rect2I(stripStartPx, 0, stripEndPx - stripStartPx, height);
            spliced.BlitRect(image, strip, new Vector2I(stripStartPx, 0));
        }

        return spliced;
    }

    private static Image GetEditableImage(Texture2D texture)
    {
        // Godot can't read one sprite out of a compressed atlas itself (it fails with "Cannot blit_rect in
        // compressed image formats"), so the atlas is decompressed first and the sprite cut out of that.
        if (texture is AtlasTexture sprite)
        {
            return GetEditableImage(sprite.Atlas).GetRegion((Rect2I)sprite.Region);
        }

        var image = texture.GetImage();
        if (image.IsCompressed()) image.Decompress();
        image.Convert(Image.Format.Rgba8);
        return image;
    }
}
