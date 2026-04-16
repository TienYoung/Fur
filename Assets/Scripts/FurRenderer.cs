using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(SkinnedMeshRenderer))]
[ExecuteAlways]
public class FurRenderer : MonoBehaviour
{
    public Material sharedMaterial;
    [SerializeField] private SkinnedMeshRenderer skinnedMesh;
    public Matrix4x4 ModelMatrix => skinnedMesh.rootBone.localToWorldMatrix;
    private GraphicsBuffer _stream0Buffer;

    public GraphicsBuffer Stream0Buffer
    {
        get
        {
            _stream0Buffer?.Release();
            _stream0Buffer = skinnedMesh.GetVertexBuffer();
            return _stream0Buffer;
        }
    }

    public GraphicsBuffer Stream1Buffer { get; private set; }
    public GraphicsBuffer IndexBuffer { get; private set; }

    private void OnEnable()
    {
        skinnedMesh = GetComponent<SkinnedMeshRenderer>();
        skinnedMesh.vertexBufferTarget |= GraphicsBuffer.Target.Raw;
        Stream1Buffer =
            skinnedMesh.sharedMesh.GetVertexBuffer(
                skinnedMesh.sharedMesh.GetVertexAttributeStream(VertexAttribute.TexCoord0));
        IndexBuffer = skinnedMesh.sharedMesh.GetIndexBuffer();
        FurRendererRegistry.Register(this);
    }

    private void OnDisable()
    {
        skinnedMesh.vertexBufferTarget &= ~GraphicsBuffer.Target.Raw;
        skinnedMesh = null;
        _stream0Buffer?.Release();
        _stream0Buffer = null;
        Stream1Buffer?.Release();
        Stream1Buffer = null;
        IndexBuffer?.Release();
        IndexBuffer = null;
        FurRendererRegistry.Unregister(this);
    }
}

public static class FurRendererRegistry
{
    public static List<FurRenderer> RendererList { get; } = new();

    public static void Register(FurRenderer renderer)
    {
        RendererList.Add(renderer);
    }

    public static void Unregister(FurRenderer renderer)
    {
        RendererList.Remove(renderer);
    }
}