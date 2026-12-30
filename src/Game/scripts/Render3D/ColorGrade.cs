using Godot;
using Environment = Godot.Environment;

namespace LaUltimaLlama.Game.Render3D;

/// <summary>
/// Gradación de color (D-046): una tabla 3D (LUT) de 32³ hecha en código. Sombras frías verde azuladas, luces
/// cálidas de farol, un punto menos de saturación y contraste suave en curva S. Se aplica al final del render,
/// después del tonemapping.
/// </summary>
public static class ColorGrade
{
    public static void Apply(Environment env)
    {
        env.AdjustmentEnabled = true;
        env.AdjustmentBrightness = 1.02f;
        env.AdjustmentContrast = 1.08f;
        env.AdjustmentSaturation = 0.92f;
        env.AdjustmentColorCorrection = Lut();
    }

    private static ImageTexture3D Lut()
    {
        const int n = 32;
        var shadows = new Vector3(0.02f, 0.06f, 0.07f);   // verde azulado
        var highlights = new Vector3(0.08f, 0.03f, -0.04f); // ámbar
        var slices = new Godot.Collections.Array<Image>();
        for (var b = 0; b < n; b++)
        {
            var img = Image.CreateEmpty(n, n, false, Image.Format.Rgb8);
            for (var g = 0; g < n; g++)
            for (var r = 0; r < n; r++)
            {
                var c = new Vector3(r, g, b) / (n - 1);
                var luma = c.Dot(new Vector3(0.299f, 0.587f, 0.114f));
                var s = luma * luma * (3 - 2 * luma);           // curva S
                c += (s - luma) * 0.6f * Vector3.One;
                c += shadows * (1 - luma) * (1 - luma) + highlights * luma * luma;
                img.SetPixel(r, g, new Color(Mathf.Clamp(c.X, 0, 1), Mathf.Clamp(c.Y, 0, 1), Mathf.Clamp(c.Z, 0, 1)));
            }
            slices.Add(img);
        }
        var tex = new ImageTexture3D();
        tex.Create(Image.Format.Rgb8, n, n, n, false, slices);
        return tex;
    }
}
