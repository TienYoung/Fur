using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class GPUFur : ScriptableRendererFeature
{
    private class GPUFurRenderPass : ScriptableRenderPass
    {
        private class PassData
        {
            public GraphicsBuffer IndexBuffer;
            public Matrix4x4 Matrix;
            public Material FurMat;
            public int InstanceCount;
        }

        private static void ExecutePass(PassData data, RasterGraphContext context)
        {
            context.cmd.DrawProcedural(data.IndexBuffer, data.Matrix, data.FurMat, 1, MeshTopology.Triangles,
                data.IndexBuffer.count, data.InstanceCount);
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameContext)
        {
            foreach (var renderer in FurRendererRegistry.RendererList)
            {
                using var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out var passData);
                var deformedDataBuffer = renderer.Stream0Buffer;
                var staticDataBuffer = renderer.Stream1Buffer;
                //m_SkinningDataBuffer = Renderer.sharedMesh.GetVertexBuffer(Renderer.sharedMesh.GetVertexAttributeStream(VertexAttribute.BlendWeight));

                passData.IndexBuffer = renderer.IndexBuffer;

                if (renderer.sharedMaterial == null)
                    return;

                passData.FurMat = renderer.sharedMaterial;
                passData.FurMat.SetBuffer("_DeformedData", deformedDataBuffer);
                passData.FurMat.SetBuffer("_StaticData", staticDataBuffer);

                passData.Matrix = renderer.ModelMatrix;
                passData.InstanceCount = renderer.sharedMaterial.GetInt("_LayerCount");

                var resourceData = frameContext.Get<UniversalResourceData>();
                builder.SetRenderAttachment(resourceData.activeColorTexture, 0);
                builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Write);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => ExecutePass(data, context));
            }
        }
    }

    private GPUFurRenderPass _furPass;

    /// <inheritdoc/>
    public override void Create()
    {
        _furPass = new GPUFurRenderPass
        {
            renderPassEvent = RenderPassEvent.BeforeRenderingTransparents
        };
    }

    // Here you can inject one or multiple render passes in the renderer.
    // This method is called when setting up the renderer once per-camera.
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (renderingData.cameraData.cameraType is CameraType.SceneView or CameraType.Game)
        {
            renderer.EnqueuePass(_furPass);
        }
    }
}


