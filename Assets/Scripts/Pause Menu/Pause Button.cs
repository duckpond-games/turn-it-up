using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PauseButton : MonoBehaviour
{
    enum OnHover { ScaleAndRotate, Resprite }
    [SerializeField] OnHover hoverEvent;
    [SerializeField] UnityEvent onClick;

    [SerializeField] float lerpSpeed = 9f;

    [SerializeField] new SpriteRenderer renderer;
    [SerializeField] Sprite hoverSprite;
    Sprite baseSprite;

    [SerializeField] Vector3 hoverScale, hoverRot;
    Vector3 normalScale, normalRot;

    [SerializeField] Vector3 basePosition, dropStart;

    float DropCurve(float t)
    {
        t = Mathf.Clamp01(t);

        float n1 = 7.5625f;
        // float d1 = 2.75f;
        float d1 = 3.4f;

        if (t < 1f / d1)
            return n1 * t * t;
        else if (t < 2f / d1)
        {
            t -= 1.5f / d1;
            return n1 * t * t + 0.75f;
        }
        else if (t < 2.5f / d1)
        {
            t -= 2.25f / d1;
            return n1 * t * t + 0.9375f;
        }
        else
        {
            t -= 2.625f / d1;
            return n1 * t * t + 0.984375f;
        }
    }

    [SerializeField] new BoxCollider2D collider;

    [SerializeField] bool dropIn;

    [SerializeField] float dropTime = 0.5f;

    bool hovering;

    void Start()
    {
        normalScale = transform.localScale;
        normalRot = transform.localEulerAngles;

        baseSprite = renderer.sprite;
    }

    public void OnOpenPauseMenu()
    {
        if (dropIn)
        {
            transform.localPosition = dropStart;
            StartCoroutine(DropIn());
        }
    }

    IEnumerator DropIn()
    {
        float timer = 0f;

        while (timer < dropTime)
        {
            yield return null;
            timer += Time.unscaledDeltaTime;
            transform.localPosition = Vector3.Lerp(dropStart, basePosition, DropCurve(timer / dropTime));
        }

        transform.localPosition = basePosition;
    }

    Vector3 LerpAngle(Vector3 a, Vector3 b, float t)
    {
        return new(
            Mathf.LerpAngle(a.x, b.x, t),
            Mathf.LerpAngle(a.y, b.y, t),
            Mathf.LerpAngle(a.z, b.z, t)
        );
    }

    void Update()
    {
        if (hoverEvent is OnHover.ScaleAndRotate)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, hovering ? hoverScale : normalScale, lerpSpeed * Time.unscaledDeltaTime);
            // transform.localEulerAngles = Vector3.Lerp(transform.localEulerAngles, hovering ? hoverRot : normalRot, lerpSpeed * Time.unscaledDeltaTime);
            transform.localEulerAngles = LerpAngle(transform.localEulerAngles, hovering ? hoverRot : normalRot, lerpSpeed * Time.unscaledDeltaTime);
        }
    }

    public void OnHoverStart()
    {
        if (hoverEvent is OnHover.Resprite)
        {
            renderer.sprite = hoverSprite;
        }

        hovering = true;
    }

    public void OnHoverEnd()
    {
        if (hoverEvent is OnHover.Resprite)
        {
            renderer.sprite = baseSprite;
        }

        hovering = false;
    }

    public void OnClick()
    {
        print("clicked");
        onClick.Invoke();
    }
}