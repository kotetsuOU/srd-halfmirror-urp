#pragma warning disable 0618, 0672

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
#endif

namespace SRD.Core
{
    /// <summary>
    /// URP 画面空間 2D 水平反転 (ScreenSpaceMirror) を適用する最小 ScriptableRendererFeature。
    /// </summary>
    public class MirrorRendererFeature : ScriptableRendererFeature
    {
        [System.Serializable]
        public class MirrorSettings
        {
            [Tooltip("鏡像反転用マテリアル (Shader: Hidden/SRD/ScreenSpaceMirror)")]
            public Material mirrorMaterial;

            [Tooltip("RenderPassの実行イベントタイミング")]
            public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
        }

        public MirrorSettings settings = new MirrorSettings();
        private MirrorRenderPass _mirrorPass;

        public override void Create()
        {
            if (settings.mirrorMaterial == null)
            {
                Shader shader = Shader.Find("Hidden/SRD/ScreenSpaceMirror");
                if (shader != null)
                {
                    settings.mirrorMaterial = CoreUtils.CreateEngineMaterial(shader);
                }
            }

            _mirrorPass = new MirrorRenderPass(settings);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (settings.mirrorMaterial == null) return;
            if (renderingData.cameraData.cameraType == CameraType.Preview) return;

            renderer.EnqueuePass(_mirrorPass);
        }

        protected override void Dispose(bool disposing)
        {
            _mirrorPass?.Dispose();
        }
    }

    public class MirrorRenderPass : ScriptableRenderPass
    {
        private readonly MirrorRendererFeature.MirrorSettings _settings;
        private RTHandle _tempTextureHandle;

        public MirrorRenderPass(MirrorRendererFeature.MirrorSettings settings)
        {
            _settings = settings;
            renderPassEvent = settings.renderPassEvent;
        }

#if UNITY_6000_0_OR_NEWER
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();

            if (_settings.mirrorMaterial == null || !resourceData.activeColorTexture.IsValid())
                return;

            TextureHandle activeColor = resourceData.activeColorTexture;

            TextureDesc desc = renderGraph.GetTextureDesc(activeColor);
            desc.name = "_MirrorTempTexture";
            desc.clearBuffer = false;
            desc.depthBufferBits = DepthBits.None;
            TextureHandle tempTex = renderGraph.CreateTexture(desc);

            var blitParams = new RenderGraphUtils.BlitMaterialParameters(activeColor, tempTex, _settings.mirrorMaterial, 0);
            RenderGraphUtils.AddBlitPass(renderGraph, blitParams, "MirrorPass_Shader");
            RenderGraphUtils.AddCopyPass(renderGraph, tempTex, activeColor, "MirrorPass_CopyBack");
        }
#endif

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
            descriptor.depthBufferBits = 0;

            RenderingUtils.ReAllocateHandleIfNeeded(ref _tempTextureHandle, descriptor, name: "_MirrorTempTexture");
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (_settings.mirrorMaterial == null) return;

            CommandBuffer cmd = CommandBufferPool.Get("MirrorRendererFeature");
            RTHandle cameraColorTarget = renderingData.cameraData.renderer.cameraColorTargetHandle;

            Blit(cmd, cameraColorTarget, _tempTextureHandle, _settings.mirrorMaterial, 0);
            Blit(cmd, _tempTextureHandle, cameraColorTarget);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public void Dispose()
        {
            _tempTextureHandle?.Release();
        }
    }
}

#pragma warning restore 0618, 0672
