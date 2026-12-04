using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class HandManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private Transform spawnPoint;
    [Tooltip("Leave empty to use Camera.main.")]
    [SerializeField] private Camera targetCamera;

    [Header("Layout")]
    [Tooltip("Spacing is based on at least this many cards. Above this, it adapts to the card count.")]
    [SerializeField] private int minCardsForSpacing = 6;
    [Tooltip("Offset each card toward the camera so overlapping 3D cards don't clip. Negative reverses the order.")]
    [SerializeField] private float depthPerCard = 0.01f;

    [Header("Pivot")]
    [Tooltip("On: the center of the card's mesh sits on the curve, so cards extend in both directions. Off: the card's pivot sits on the curve.")]
    [SerializeField] private bool centerOnCurve = true;
    [Tooltip("Extra offset in the card's local space, added after auto-centering.")]
    [SerializeField] private Vector3 manualCenterOffset = Vector3.zero;

    [Header("Facing")]
    [Tooltip("On: all cards face the same direction as the camera view. Off: each card aims at the camera position.")]
    [SerializeField] private bool matchCameraRotation = true;
    [Tooltip("Tick this if you see the back of the cards.")]
    [SerializeField] private bool flipFacing = false;
    [Tooltip("Extra rotation to match your card model's orientation.")]
    [SerializeField] private Vector3 rotationOffsetEuler = Vector3.zero;

    [Header("Fan")]
    [Tooltip("0 = all cards upright on screen, 1 = full fan following the curve.")]
    [Range(0f, 1f)]
    [SerializeField] private float fanStrength = 1f;
    [Tooltip("Tick this if the cards fan the wrong way.")]
    [SerializeField] private bool flipFan = false;

    [Header("Motion")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float rotateSpeed = 12f;

    private readonly List<GameObject> handCards = new();
    // Offset from each card's pivot to the center of its mesh, in the card's local space (unscaled).
    private readonly Dictionary<GameObject, Vector3> localCenters = new();

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.wasPressedThisFrame) DrawCard();
        if (kb.backspaceKey.wasPressedThisFrame) RemoveCard(handCards.Count - 1);
    }

    public void DrawCard()
    {
        Transform origin = spawnPoint != null ? spawnPoint : transform;
        GameObject card = Instantiate(cardPrefab, origin.position, origin.rotation);
        CardData cardData = card.GetComponent<CardData>();
        cardData.suit = GlobalManager.suits[UnityEngine.Random.Range(0, GlobalManager.suits.Length)];
        cardData.strength = GlobalManager.ranks[UnityEngine.Random.Range(0, GlobalManager.ranks.Length)];
        handCards.Add(card);
        localCenters[card] = MeasureLocalCenter(card);
    }

    public void ReleaseCard(GameObject card)
    {
        int index = handCards.IndexOf(card);
        if (index < 0) return;
        handCards.RemoveAt(index);
        localCenters.Remove(card);
    }

    public void RemoveCard(int index)
    {
        if (index < 0 || index >= handCards.Count) return;
        localCenters.Remove(handCards[index]);
        Destroy(handCards[index]);
        handCards.RemoveAt(index);
    }

    public void RemoveCard(GameObject card)
    {
        int index = handCards.IndexOf(card);
        RemoveCard(index);
    }

    // Center of all mesh bounds, expressed in the card root's local space.
    // Uses local mesh bounds, so it doesn't depend on the card's current rotation.
    private Vector3 MeasureLocalCenter(GameObject card)
    {
        Transform root = card.transform;
        bool hasBounds = false;
        Vector3 min = Vector3.zero, max = Vector3.zero;

        foreach (MeshFilter mf in card.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            Bounds mb = mf.sharedMesh.bounds;

            for (int c = 0; c < 8; c++)
            {
                Vector3 corner = mb.center + Vector3.Scale(mb.extents, new Vector3(
                    (c & 1) == 0 ? -1 : 1,
                    (c & 2) == 0 ? -1 : 1,
                    (c & 4) == 0 ? -1 : 1));

                Vector3 p = root.InverseTransformPoint(mf.transform.TransformPoint(corner));

                if (!hasBounds) { min = max = p; hasBounds = true; }
                else { min = Vector3.Min(min, p); max = Vector3.Max(max, p); }
            }
        }

        return hasBounds ? (min + max) * 0.5f : Vector3.zero;
    }

    private void LateUpdate()
    {
        UpdateCardPositions();
    }

    private void UpdateCardPositions()
    {
        if (handCards.Count == 0 || splineContainer == null) return;

        Camera cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null) return;
        Transform camT = cam.transform;

        int effectiveMax = Mathf.Max(minCardsForSpacing, handCards.Count);
        float cardSpacing = 1f / effectiveMax;
        float firstCardPosition = 0.5f - (handCards.Count - 1) * cardSpacing / 2f;

        Quaternion offset = Quaternion.Euler(rotationOffsetEuler);
        float posLerp = 1f - Mathf.Exp(-moveSpeed * Time.deltaTime);
        float rotLerp = 1f - Mathf.Exp(-rotateSpeed * Time.deltaTime);

        // Which side of the curve is "outward" (the bulge).
        Vector3 start = splineContainer.EvaluatePosition(0f);
        Vector3 mid = splineContainer.EvaluatePosition(0.5f);
        Vector3 end = splineContainer.EvaluatePosition(1f);
        Vector3 outward = mid - (start + end) * 0.5f;
        if (flipFan) outward = -outward;

        const float eps = 0.005f;

        for (int i = 0; i < handCards.Count; i++)
        {
            float t = firstCardPosition + i * cardSpacing;
            Vector3 curvePoint = splineContainer.EvaluatePosition(t);

            Vector3 viewDir = matchCameraRotation
                ? camT.forward
                : (curvePoint - camT.position).normalized;

            // Move toward the camera slightly so overlapping cards don't clip.
            Vector3 targetCenter = curvePoint - viewDir * (i * depthPerCard);

            // Tangent from nearby world-space points (immune to non-uniform scale).
            Vector3 a = splineContainer.EvaluatePosition(Mathf.Clamp01(t - eps));
            Vector3 b = splineContainer.EvaluatePosition(Mathf.Clamp01(t + eps));
            Vector3 tangent = Vector3.ProjectOnPlane((b - a).normalized, viewDir);

            Vector3 fanUp = camT.up;
            if (tangent.sqrMagnitude > 1e-8f)
            {
                fanUp = Vector3.Cross(viewDir, tangent.normalized);
                Vector3 outwardOnPlane = Vector3.ProjectOnPlane(outward, viewDir);
                if (Vector3.Dot(fanUp, outwardOnPlane) < 0f) fanUp = -fanUp;
            }

            Vector3 up = Vector3.Slerp(camT.up, fanUp, fanStrength);

            // A Unity Quad's front faces -Z, so its +Z points away from the camera.
            Vector3 lookDir = flipFacing ? -viewDir : viewDir;
            Quaternion targetRotation = Quaternion.LookRotation(lookDir, up) * offset;

            GameObject cardObj = handCards[i];
            Transform card = cardObj.transform;

            // Local offset from pivot to the point we want sitting on the curve.
            Vector3 localCenter = manualCenterOffset;
            if (centerOnCurve && localCenters.TryGetValue(cardObj, out Vector3 measured))
                localCenter += measured;
            Vector3 scaledCenter = Vector3.Scale(localCenter, card.lossyScale);

            // 1) Rotate first.
            Quaternion newRotation = Quaternion.Slerp(card.rotation, targetRotation, rotLerp);

            // 2) Move the card's CENTER (not its pivot) toward the target, using the new rotation.
            Vector3 currentCenter = card.position + card.rotation * scaledCenter;
            Vector3 newCenter = Vector3.Lerp(currentCenter, targetCenter, posLerp);

            card.rotation = newRotation;
            card.position = newCenter - newRotation * scaledCenter;
        }
    }
}