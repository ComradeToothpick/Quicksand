using System;
using Vintagestory.API.Client;
using Vintagestory.API.MathTools;
using Vintagestory.Client.NoObf;

namespace Quicksand;

public class QuicksandOverlay : IRenderer
{
    internal float alpha = 0f;
    internal ICoreClientAPI capi;

    public QuicksandOverlay(ICoreClientAPI capi)
    {
        this.capi = capi;
    }
    
    private void RenderBlack()
    {
        RenderRectangle(capi, 0, 0, 500, capi.Render.FrameWidth, capi.Render.FrameHeight, ColorUtil.ToRgba((int)(alpha * 255), 0, 0, 0));
    }
    public void Dispose()
    {
        capi.Event.UnregisterRenderer(this, EnumRenderStage.Ortho);
    }

    public void OnRenderFrame(float deltaTime, EnumRenderStage stage)
    {
        if (alpha > 0)
        {
            RenderBlack();
            alpha -= 0.01f;
        }
    }
    
    private static void RenderRectangle(ICoreClientAPI capi, float posX, float posY, float posZ, float width, float height, int colour)
    {
        using var meshRef = capi.Render.UploadMesh(QuadMeshUtilExt.GetQuadModelData());
        Vec4f outVal = new Vec4f();
        ShaderProgramGui guiShader = (ShaderProgramGui)capi.Render.GetEngineShader(EnumShaderProgram.Gui);
        guiShader.RgbaIn = ColorUtil.ToRGBAVec4f(colour, ref outVal);
        guiShader.ExtraGlow = 0;
        guiShader.ApplyColor = 0;
        guiShader.Tex2d2D = 0;
        guiShader.NoTexture = 1f;
        guiShader.OverlayOpacity = 0f;

        capi.Render.GlPushMatrix();
        capi.Render.GlTranslate(posX, posY, posZ);
        capi.Render.GlScale(width, height, 0.0f);
        capi.Render.GlScale(0.5f, 0.5f, 0.0f);
        capi.Render.GlTranslate(1.0, 1.0, 0.0);
        capi.Render.GlToggleBlend(true, EnumBlendMode.Standard);
        guiShader.ProjectionMatrix = capi.Render.CurrentProjectionMatrix;
        guiShader.ModelViewMatrix = capi.Render.CurrentModelviewMatrix;
        capi.Render.RenderMesh(meshRef);
        capi.Render.GlPopMatrix();
        guiShader.NoTexture = 0f;
        meshRef.Dispose();
    }

    public double RenderOrder { get; } = 0.97;
    public int RenderRange { get; } = 9999;
}