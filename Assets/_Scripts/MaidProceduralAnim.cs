using System.Collections;
using UnityEngine;
using VRM;

public class MaidProceduralAnim : MonoBehaviour
{
    [Header("1. Nhịp thở & đong đưa thân người")]
    public float breathSpeed = 1.6f;
    public float chestBreathAngle = 2.0f;
    public float shoulderLiftAngle = 1.2f;
    public float bodySwayAngle = 1.0f;

    [Header("2. Chuyển động đầu tự nhiên")]
    public float headSwaySpeed = 0.8f;
    public float headTiltAngle = 3.0f;
    public float headTurnAngle = 2.5f;

    [Header("3. Chớp mắt tự động (VRM)")]
    public bool enableAutoBlink = true;
    public float blinkMinInterval = 2.5f;
    public float blinkMaxInterval = 5.5f;
    public float blinkDuration = 0.14f;

    [Header("4. Trạng thái nói chuyện (Lip-sync)")]
    public bool isTalking = false;
    public float talkSpeed = 14f;

    private Animator anim;
    private VRMBlendShapeProxy blendShape;

    private Transform spine, chest, head, leftShoulder, rightShoulder;
    private Quaternion spineBaseRot, chestBaseRot, headBaseRot, leftShoulderBaseRot, rightShoulderBaseRot;

    private float blinkTimer;
    private float currentBlinkWeight = 0f;
    private bool isBlinking = false;

    private float bowAmount = 0f;
    private bool isBowing = false;

    private BlendShapeKey blinkKey, talkKeyA, talkKeyO;

    void Start()
    {
        anim = GetComponent<Animator>();
        blendShape = GetComponent<VRMBlendShapeProxy>();

        if (anim != null && anim.isHuman)
        {
            spine = anim.GetBoneTransform(HumanBodyBones.Spine);
            chest = anim.GetBoneTransform(HumanBodyBones.Chest);
            head = anim.GetBoneTransform(HumanBodyBones.Head);
            leftShoulder = anim.GetBoneTransform(HumanBodyBones.LeftShoulder);
            rightShoulder = anim.GetBoneTransform(HumanBodyBones.RightShoulder);

            if (spine != null) spineBaseRot = spine.localRotation;
            if (chest != null) chestBaseRot = chest.localRotation;
            if (head != null) headBaseRot = head.localRotation;
            if (leftShoulder != null) leftShoulderBaseRot = leftShoulder.localRotation;
            if (rightShoulder != null) rightShoulderBaseRot = rightShoulder.localRotation;
        }

        if (blendShape != null)
        {
            blinkKey = BlendShapeKey.CreateFromPreset(BlendShapePreset.Blink);
            talkKeyA = BlendShapeKey.CreateFromPreset(BlendShapePreset.A);
            talkKeyO = BlendShapeKey.CreateFromPreset(BlendShapePreset.O);
        }

        ResetBlinkTimer();
    }

    void Update()
    {
        HandleAutoBlink();
        HandleLipSync();
    }

    void LateUpdate()
    {
        float t = Time.time;
        float breath = Mathf.Sin(t * breathSpeed);

        if (spine != null)
        {
            float swayZ = Mathf.Sin(t * breathSpeed * 0.5f) * bodySwayAngle;
            spine.localRotation = spineBaseRot * Quaternion.Euler(bowAmount * 22f, 0f, swayZ);
        }

        if (chest != null)
        {
            chest.localRotation = chestBaseRot * Quaternion.Euler(breath * chestBreathAngle + bowAmount * 14f, 0f, 0f);
        }

        if (leftShoulder != null)
            leftShoulder.localRotation = leftShoulderBaseRot * Quaternion.Euler(0f, 0f, breath * shoulderLiftAngle);
        if (rightShoulder != null)
            rightShoulder.localRotation = rightShoulderBaseRot * Quaternion.Euler(0f, 0f, -breath * shoulderLiftAngle);

        if (head != null)
        {
            float tiltZ = Mathf.Sin(t * headSwaySpeed) * headTiltAngle;
            float turnY = Mathf.Sin(t * headSwaySpeed * 0.65f) * headTurnAngle;
            float nodX = isTalking ? Mathf.Sin(t * 6f) * 2.5f : Mathf.Sin(t * breathSpeed) * 1.2f;

            head.localRotation = headBaseRot * Quaternion.Euler(nodX + bowAmount * 10f, turnY, tiltZ);
        }
    }

    private void HandleAutoBlink()
    {
        if (!enableAutoBlink || blendShape == null) return;

        if (!isBlinking)
        {
            blinkTimer -= Time.deltaTime;
            if (blinkTimer <= 0f)
            {
                isBlinking = true;
                StartCoroutine(BlinkRoutine());
            }
        }
    }

    private IEnumerator BlinkRoutine()
    {
        float half = blinkDuration * 0.5f;
        float elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            currentBlinkWeight = Mathf.Lerp(0f, 1f, elapsed / half);
            blendShape.ImmediatelySetValue(blinkKey, currentBlinkWeight);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            currentBlinkWeight = Mathf.Lerp(1f, 0f, elapsed / half);
            blendShape.ImmediatelySetValue(blinkKey, currentBlinkWeight);
            yield return null;
        }

        blendShape.ImmediatelySetValue(blinkKey, 0f);
        isBlinking = false;
        ResetBlinkTimer();
    }

    private void ResetBlinkTimer()
    {
        blinkTimer = Random.Range(blinkMinInterval, blinkMaxInterval);
    }

    private void HandleLipSync()
    {
        if (blendShape == null) return;

        if (isTalking)
        {
            float wave = (Mathf.Sin(Time.time * talkSpeed) + 1f) * 0.5f;
            float waveO = (Mathf.Cos(Time.time * talkSpeed * 0.7f) + 1f) * 0.5f;
            blendShape.ImmediatelySetValue(talkKeyA, wave * 0.75f);
            blendShape.ImmediatelySetValue(talkKeyO, waveO * 0.35f);
        }
        else
        {
            blendShape.ImmediatelySetValue(talkKeyA, 0f);
            blendShape.ImmediatelySetValue(talkKeyO, 0f);
        }
    }

    [ContextMenu("Test: Cúi chào (Bow)")]
    public void PlayBow()
    {
        if (!isBowing) StartCoroutine(BowRoutine());
    }

    [ContextMenu("Test: Bật/Tắt nói chuyện")]
    public void ToggleTalking()
    {
        isTalking = !isTalking;
    }

    private IEnumerator BowRoutine()
    {
        isBowing = true;
        float t = 0f;
        while (t < 0.45f)
        {
            t += Time.deltaTime;
            bowAmount = Mathf.SmoothStep(0f, 1f, t / 0.45f);
            yield return null;
        }
        yield return new WaitForSeconds(0.6f);
        t = 0f;
        while (t < 0.55f)
        {
            t += Time.deltaTime;
            bowAmount = Mathf.SmoothStep(1f, 0f, t / 0.55f);
            yield return null;
        }
        bowAmount = 0f;
        isBowing = false;
    }
}