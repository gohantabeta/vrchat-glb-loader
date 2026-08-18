
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class HierarchyManager : UdonSharpBehaviour
{
    public const float MinScale = 0.1f;
    public const float MaxScale = 10f;
    public const float DefaultScale = 1f;

    public BoxCollider ownCollider;
    float currentScale = DefaultScale;

    public void SceneLoaded()
    {
        SetOwnColliderState(true);
        SetChildrenCollidersState(false);
        Transform t = transform;
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.identity;
        ResetScale();
    }

    public float GetScale()
    {
        return currentScale;
    }

    public void SetScale(float scale)
    {
        currentScale = Mathf.Clamp(scale, MinScale, MaxScale);
        transform.localScale = Vector3.one * currentScale;
    }

    public void SetScaleNormalized(float normalizedValue)
    {
        SetScale(Mathf.Lerp(MinScale, MaxScale, Mathf.Clamp01(normalizedValue)));
    }

    public void ResetScale()
    {
        SetScale(DefaultScale);
    }

    public void SetChildrenCollidersState(bool state)
    {
        BoxCollider[] colliders = GetComponentsInChildren<BoxCollider>();
        int nColliders = colliders.Length;
        for (int c = 0; c < nColliders; c++)
        {
            BoxCollider collider = colliders[c];
            if (collider != ownCollider)
            {
                collider.enabled = state;
            }   
        }
    }

    public void ChildrenColliderStateOn() => SetChildrenCollidersState(true);
    public void ChildrenColliderStateOff() => SetChildrenCollidersState(false);

    public void SetOwnColliderState(bool state)
    {
        ownCollider.enabled = state;
    }

    public void OwnColliderStateOn() => SetOwnColliderState(true);
    public void OwnColliderStateOff() => SetOwnColliderState(false);
}
