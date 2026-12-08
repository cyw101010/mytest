/*--------------------------------------------------------------------------------------------------------------------
 *  Sourced from - http://forum.unity3d.com/threads/free-script-particle-systems-in-ui-screen-space-overlay.406862/
 *  解决问题：
 *  1、粒子超出mask区域后不可见
 *  2、粒子与UI的层级遮挡
 *  3、粒子的分辨率适配
 * -------------------------------------------------------------------------------------------------------------------*/

using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(CanvasRenderer), typeof(ParticleSystem))]
public class UIParticleSystem : MaskableGraphic
{
    public                 bool fixedTime        = true;
    [Range(1, 100)] public int  maxParticleCount = 15;

    private Transform                                  _transform;
    private ParticleSystem                             _pSystem;
    private ParticleSystem.Particle[]                  _particles;
    private UIVertex[]                                 _quad    = new UIVertex[4];
    private Vector4                                    _imageUV = Vector4.zero;
    private ParticleSystem.TextureSheetAnimationModule _textureSheetAnimationModule;
    private int                                        _textureSheetAnimationFrames;
    private Vector2                                    _textureSheetAnimationFrameSize;
    private ParticleSystemRenderer                     _pRenderer;

    private Material _currentMaterial;

    private Texture _currentTexture;

    private ParticleSystem.MainModule _mainModule;

    public override Texture mainTexture
    {
        get { return _currentTexture; }
    }

    protected bool Initialize()
    {
        // initialize members
        if (_transform == null) _transform = transform;

        if (_pSystem == null)
        {
            _pSystem = GetComponent<ParticleSystem>();

            if (_pSystem == null)
            {
                return false;
            }

            _mainModule = _pSystem.main;
            //最大存活粒子数限制为15，不要太大，影响效率
            if (_pSystem.main.maxParticles > maxParticleCount)
            {
                _mainModule.maxParticles = maxParticleCount;
            }

            _pRenderer = _pSystem.GetComponent<ParticleSystemRenderer>();
            if (_pRenderer != null)
            {
                _pRenderer.material = null;
                _pRenderer.enabled = false;
            }

            _currentMaterial = material;
            if (_currentMaterial && _currentMaterial.HasProperty("_MainTex"))
            {
                _currentTexture = _currentMaterial.mainTexture;
                if (_currentTexture == null)
                    _currentTexture = Texture2D.whiteTexture;
            }

            material = _currentMaterial;
            _mainModule.scalingMode = ParticleSystemScalingMode.Hierarchy;

            _particles = null;
        }

        if (_particles == null) _particles = new ParticleSystem.Particle[_pSystem.main.maxParticles];

        _imageUV = new Vector4(0, 0, 1, 1);

        // prepare texture sheet animation
        _textureSheetAnimationModule = _pSystem.textureSheetAnimation;
        _textureSheetAnimationFrames = 0;
        _textureSheetAnimationFrameSize = Vector2.zero;
        if (_textureSheetAnimationModule.enabled)
        {
            _textureSheetAnimationFrames = _textureSheetAnimationModule.numTilesX * _textureSheetAnimationModule.numTilesY;
            _textureSheetAnimationFrameSize = new Vector2(1f / _textureSheetAnimationModule.numTilesX, 1f / _textureSheetAnimationModule.numTilesY);
        }

        return true;
    }

    protected override void Awake()
    {
        base.Awake();

        if (!Initialize()) enabled = false;

        //不需要响应事件
        raycastTarget = false;
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            if (!Initialize())
            {
                return;
            }
        }
#endif
        // prepare vertices
        vh.Clear();

        if (!gameObject.activeInHierarchy)
        {
            return;
        }

        Vector2 temp = Vector2.zero;
        Vector2 corner1 = Vector2.zero;
        Vector2 corner2 = Vector2.zero;
        // iterate through current particles
        int count = _pSystem.GetParticles(_particles);

        for (int i = 0; i < count; ++i)
        {
            var particle = _particles[i];

            // get particle properties
            Vector2 position = (_mainModule.simulationSpace == ParticleSystemSimulationSpace.Local ? particle.position : _transform.InverseTransformPoint(particle.position));
            var rotation = -particle.rotation * Mathf.Deg2Rad;
            var rotation90 = rotation + Mathf.PI / 2;
            var color = particle.GetCurrentColor(_pSystem);
            var size = particle.GetCurrentSize(_pSystem) * 0.5f;

            // apply scale
            if (_mainModule.scalingMode == ParticleSystemScalingMode.Shape)
                position /= canvas.scaleFactor;

            // apply texture sheet animation
            Vector4 particleUV = _imageUV;
            if (_textureSheetAnimationModule.enabled)
            {
                var frameProgress = 1 - (particle.remainingLifetime / particle.startLifetime);

                if (_textureSheetAnimationModule.frameOverTime.curveMin != null)
                {
                    frameProgress = _textureSheetAnimationModule.frameOverTime.curveMin.Evaluate(1 - (particle.remainingLifetime / particle.startLifetime));
                }
                else if (_textureSheetAnimationModule.frameOverTime.curve != null)
                {
                    frameProgress = _textureSheetAnimationModule.frameOverTime.curve.Evaluate(1 - (particle.remainingLifetime / particle.startLifetime));
                }
                else if (_textureSheetAnimationModule.frameOverTime.constant > 0)
                {
                    frameProgress = _textureSheetAnimationModule.frameOverTime.constant - (particle.remainingLifetime / particle.startLifetime);
                }

                frameProgress = Mathf.Repeat(frameProgress * _textureSheetAnimationModule.cycleCount, 1);
                var frame = 0;

                switch (_textureSheetAnimationModule.animation)
                {
                    case ParticleSystemAnimationType.WholeSheet:
                        frame = Mathf.FloorToInt(frameProgress * _textureSheetAnimationFrames);
                        break;

                    case ParticleSystemAnimationType.SingleRow:
                        frame = Mathf.FloorToInt(frameProgress * _textureSheetAnimationModule.numTilesX);

                        var row = _textureSheetAnimationModule.rowIndex;
                        frame += row * _textureSheetAnimationModule.numTilesX;
                        break;
                }

                if (_textureSheetAnimationFrames == 0)
                {
                    _textureSheetAnimationFrames = _textureSheetAnimationModule.numTilesX * _textureSheetAnimationModule.numTilesY;
                    _textureSheetAnimationFrameSize = new Vector2(1f / _textureSheetAnimationModule.numTilesX, 1f / _textureSheetAnimationModule.numTilesY);
                }

                frame %= _textureSheetAnimationFrames;

                particleUV.x = (frame % _textureSheetAnimationModule.numTilesX) * _textureSheetAnimationFrameSize.x;
                particleUV.y = Mathf.FloorToInt(frame / _textureSheetAnimationModule.numTilesX) * _textureSheetAnimationFrameSize.y;
                particleUV.z = particleUV.x + _textureSheetAnimationFrameSize.x;
                particleUV.w = particleUV.y + _textureSheetAnimationFrameSize.y;
            }

            temp.x = particleUV.x;
            temp.y = particleUV.y;

            _quad[0] = UIVertex.simpleVert;
            _quad[0].color = color;
            _quad[0].uv0 = temp;

            temp.x = particleUV.x;
            temp.y = particleUV.w;
            _quad[1] = UIVertex.simpleVert;
            _quad[1].color = color;
            _quad[1].uv0 = temp;

            temp.x = particleUV.z;
            temp.y = particleUV.w;
            _quad[2] = UIVertex.simpleVert;
            _quad[2].color = color;
            _quad[2].uv0 = temp;

            temp.x = particleUV.z;
            temp.y = particleUV.y;
            _quad[3] = UIVertex.simpleVert;
            _quad[3].color = color;
            _quad[3].uv0 = temp;

            if (rotation == 0)
            {
                // no rotation
                corner1.x = position.x - size;
                corner1.y = position.y - size;
                corner2.x = position.x + size;
                corner2.y = position.y + size;

                temp.x = corner1.x;
                temp.y = corner1.y;
                _quad[0].position = temp;
                temp.x = corner1.x;
                temp.y = corner2.y;
                _quad[1].position = temp;
                temp.x = corner2.x;
                temp.y = corner2.y;
                _quad[2].position = temp;
                temp.x = corner2.x;
                temp.y = corner1.y;
                _quad[3].position = temp;
            }
            else
            {
                // apply rotation
                var right = new Vector2(Mathf.Cos(rotation), Mathf.Sin(rotation)) * size;
                var up = new Vector2(Mathf.Cos(rotation90), Mathf.Sin(rotation90)) * size;

                _quad[0].position = position - right - up;
                _quad[1].position = position - right + up;
                _quad[2].position = position + right + up;
                _quad[3].position = position + right - up;
            }

            vh.AddUIVertexQuad(_quad);
        }
    }

    void Update()
    {
        if (!fixedTime && Application.isPlaying)
        {
            _pSystem.Simulate(Time.unscaledDeltaTime, false, false, true);
            SetAllDirty();

            if ((_currentMaterial != null && _currentTexture != _currentMaterial.mainTexture) ||
                (material != null && _currentMaterial != null && material.shader != _currentMaterial.shader))
            {
                _pSystem = null;
                Initialize();
            }
        }
    }

    void LateUpdate()
    {
        if (!Application.isPlaying)
        {
            SetAllDirty();
        }
        else
        {
            if (fixedTime)
            {
                _pSystem.Simulate(Time.unscaledDeltaTime, false, false, true);
                SetAllDirty();
                if ((_currentMaterial != null && _currentTexture != _currentMaterial.mainTexture) ||
                    (material != null && _currentMaterial != null && material.shader != _currentMaterial.shader))
                {
                    _pSystem = null;
                    Initialize();
                }
            }
        }

        if (material == _currentMaterial)
            return;
        _pSystem = null;
        Initialize();
    }
}