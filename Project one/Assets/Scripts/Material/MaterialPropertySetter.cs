// 작성일 26.12.15
// 책임: 렌더러의 머티리얼 설정을 초기화하는 스크립트

using System;
using UnityEngine;

public class MaterialPropertySetter : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private FloatMaterialProperty[] _floatProperties;

    private void Start()
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        _renderer.GetPropertyBlock(block);

        for (int i = 0; i < _floatProperties.Length; i++)
        {
            FloatMaterialProperty property = _floatProperties[i];
            block.SetFloat(property.PropertyName, property.value);
        }

        _renderer.SetPropertyBlock(block);
    }
}

[Serializable]
public struct FloatMaterialProperty
{
    public string PropertyName;
    public float value;
}