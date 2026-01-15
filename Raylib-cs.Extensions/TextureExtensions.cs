using System.Numerics;

namespace Raylib_cs.Extensions;

public static class TextureExtensions
{
    public static bool IsValid(this Texture2D texture)
    {
        return Raylib.IsTextureValid(texture);
    }

    public static void Unload(this Texture2D texture)
    {
        Raylib.UnloadTexture(texture);
    }

    public static void SetFilter(this Texture2D texture, TextureFilter filter)
    {
        Raylib.SetTextureFilter(texture, filter);
    }

    public static void SetWrap(this Texture2D texture, TextureWrap wrap)
    {
        Raylib.SetTextureWrap(texture, wrap);
    }

    public static void Draw(this Texture2D texture, int posX, int posY, Color tint)
    {
        Raylib.DrawTexture(texture, posX, posY, tint);
    }

    public static void Draw(this Texture2D texture, Vector2 position, Color tint)
    {
        Raylib.DrawTextureV(texture, position, tint);
    }

    public static void DrawEx(this Texture2D texture, Vector2 position, float rotation, float scale, Color tint)
    {
        Raylib.DrawTextureEx(texture, position, rotation, scale, tint);
    }

    public static void DrawPro(this Texture2D texture, Rectangle source, Rectangle dest, Vector2 origin, float rotation, Color tint)
    {
        Raylib.DrawTexturePro(texture, source, dest, origin, rotation, tint);
    }

    public static void DrawNPatch(this Texture2D texture, NPatchInfo patchInfo, Rectangle dest, Vector2 origin, float rotation, Color tint)
    {
        Raylib.DrawTextureNPatch(texture, patchInfo, dest, origin, rotation, tint);
    }
}
