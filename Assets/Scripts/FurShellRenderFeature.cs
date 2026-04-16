using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class FurShellRenderFeature : ScriptableRendererFeature
{
    public Material FurShellMaterial;
    [Range(0, 64)]
    public int LayerNumber;

    class FurShellRenderPass : ScriptableRenderPass
    {
        //private List<ShaderTagId> m_ShaderTagId = new List<ShaderTagId>(new ShaderTagId[] {new ShaderTagId("Fur1"), new ShaderTagId("Fur2") });
        private ShaderTagId m_ShaderTagId = new ShaderTagId("UniversalForward");

        private FilteringSettings m_FilteringSettings = new FilteringSettings(RenderQueueRange.all, LayerMask.GetMask("Fur"));

        public Material FurShellMaterial;
        public int LayerNumber;

        private class PassData
        {
            
        }

        // Here you can implement the rendering logic.
        // Use <c>ScriptableRenderContext</c> to issue drawing commands or execute command buffers
        // https://docs.unity3d.com/ScriptReference/Rendering.ScriptableRenderContext.html
        // You don't have to call ScriptableRenderContext.submit, the render pipeline will call it at specific points in the pipeline.
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            using var builder = renderGraph.AddRasterRenderPass<PassData>("Fur Shell Render Pass", out var passData);
            builder.SetRenderFunc<PassData>((data, context) =>
            {
                SortingCriteria sortingCriteria = SortingCriteria.CommonTransparent;
                
                for (int i = 0; i < LayerNumber; i++)
                {
                    // Material furMat = new Material(FurShellMaterial.shader);
                    // furMat.CopyPropertiesFromMaterial(FurShellMaterial);
                    // furMat.SetInt("_LayerNumber", LayerNumber);
                    // furMat.SetInt("_Layer", i);
                    // Light mainlight = Light.GetLights(LightType.Directional, 0)[renderingData.lightData.mainLightIndex];
                    //
                    // furMat.SetVector("_LightDir", -mainlight.transform.forward);
                    //
                    // DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagId, ref renderingData, sortingCriteria);
                    // drawingSettings.overrideMaterial = furMat;
                    //
                    // context.cmd.DrawRendererList(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings);
                }
            });
        }

        // Cleanup any allocated resources that were created during the execution of this render pass.
        public override void OnCameraCleanup(CommandBuffer cmd)
        {
        }
    }

    FurShellRenderPass m_ScriptablePass;

    /// <inheritdoc/>
    public override void Create()
    {
        m_ScriptablePass = new FurShellRenderPass();

        // Configures where the render pass should be injected.
        m_ScriptablePass.renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
        m_ScriptablePass.FurShellMaterial = FurShellMaterial;
        m_ScriptablePass.LayerNumber = LayerNumber;
    }

    // Here you can inject one or multiple render passes in the renderer.
    // This method is called when setting up the renderer once per-camera.
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(m_ScriptablePass);
    }
}


