using System.Collections;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    [System.Serializable]
    public struct RoadVisualSet
    {
        public Sprite emptyBlock;
        public Sprite fixedBlock;
        public Sprite straightH;
        public Sprite straightV;
        public Sprite cornerUR;
        public Sprite tJuncULR;
        public Sprite cross;
        public Sprite fixedStraightH;
        public Sprite fixedStraightV;
        public Sprite fixedCornerUR;
        public Sprite bridgeH;
        public Sprite bridgeV;
        public Sprite lockBadge;
        public Sprite keyBadge;
        public Sprite requiredBadge;
        public Sprite bonusBadge;
        public Sprite oneWayArrow;
        public Sprite highlightFrame;
        public Sprite axisHBadge;
        public Sprite axisVBadge;
    }

    /// <summary>
    /// Visual controller for a sliding or fixed road block tile.
    /// </summary>
    public class RoadTile : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer roadRenderer;
        [SerializeField] private SpriteRenderer overlayBadgeRenderer;
        [SerializeField] private SpriteRenderer axisIndicatorRenderer;
        [SerializeField] private SpriteRenderer highlightRenderer;

        public int BlockId { get; private set; }
        public PuzzleBoardState.BlockRuntimeState RuntimeState { get; private set; }

        private RoadVisualSet _visuals;
        private Coroutine _pulseRoutine;

        public void Setup(PuzzleBoardState.BlockRuntimeState state, RoadVisualSet visuals)
        {
            RuntimeState = state;
            BlockId = state.id;
            _visuals = visuals;

            ApplyRoadSprite(state);
            ApplyOverlayBadge(state);
            ApplyAxisIndicator(state);
            SetHighlight(false);
        }

        public void RefreshLockVisual(bool isLocked)
        {
            if (RuntimeState != null)
            {
                RuntimeState.isLocked = isLocked;
                ApplyOverlayBadge(RuntimeState);
                ApplyAxisIndicator(RuntimeState);
                if (!isLocked && gameObject.activeInHierarchy)
                {
                    StartCoroutine(PlayUnlockPop());
                }
            }
        }

        public void SetHighlight(bool active, Color? color = null)
        {
            if (_pulseRoutine != null)
            {
                StopCoroutine(_pulseRoutine);
                _pulseRoutine = null;
            }

            if (highlightRenderer == null) return;
            highlightRenderer.enabled = active;
            if (active)
            {
                highlightRenderer.color = color ?? new Color(0.25f, 0.92f, 0.55f, 1f);
                if (gameObject.activeInHierarchy)
                {
                    _pulseRoutine = StartCoroutine(PulseHighlight());
                }
            }
        }

        private void ApplyRoadSprite(PuzzleBoardState.BlockRuntimeState state)
        {
            if (roadRenderer == null) return;

            bool fixedVisual = state.movementAxis == MovementAxis.None || state.specialType == SpecialTileType.FixedObstacle;
            bool bridgeVisual = state.specialType == SpecialTileType.Bridge;

            Sprite sprite = _visuals.emptyBlock;
            float zRot = 0f;

            switch (state.roadShape)
            {
                case RoadShapeType.None:
                    sprite = fixedVisual ? _visuals.fixedBlock : _visuals.emptyBlock;
                    break;
                case RoadShapeType.StraightH:
                    sprite = bridgeVisual ? _visuals.bridgeH : (fixedVisual ? _visuals.fixedStraightH : _visuals.straightH);
                    break;
                case RoadShapeType.StraightV:
                    sprite = bridgeVisual ? _visuals.bridgeV : (fixedVisual ? _visuals.fixedStraightV : _visuals.straightV);
                    break;
                case RoadShapeType.CornerUR:
                    sprite = fixedVisual ? _visuals.fixedCornerUR : _visuals.cornerUR;
                    zRot = 0f;
                    break;
                case RoadShapeType.CornerRD:
                    sprite = fixedVisual ? _visuals.fixedCornerUR : _visuals.cornerUR;
                    zRot = -90f;
                    break;
                case RoadShapeType.CornerDL:
                    sprite = fixedVisual ? _visuals.fixedCornerUR : _visuals.cornerUR;
                    zRot = 180f;
                    break;
                case RoadShapeType.CornerLU:
                    sprite = fixedVisual ? _visuals.fixedCornerUR : _visuals.cornerUR;
                    zRot = 90f;
                    break;
                case RoadShapeType.TJuncULR:
                    sprite = _visuals.tJuncULR;
                    zRot = 0f;
                    break;
                case RoadShapeType.TJuncURD:
                    sprite = _visuals.tJuncULR;
                    zRot = -90f;
                    break;
                case RoadShapeType.TJuncDLR:
                    sprite = _visuals.tJuncULR;
                    zRot = 180f;
                    break;
                case RoadShapeType.TJuncUDL:
                    sprite = _visuals.tJuncULR;
                    zRot = 90f;
                    break;
                case RoadShapeType.Cross:
                    sprite = _visuals.cross;
                    zRot = 0f;
                    break;
            }

            roadRenderer.sprite = sprite;
            roadRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, zRot);

            // Tint special movable junctions subtly for quick player recognition
            if (state.specialType == SpecialTileType.MovableJunction)
                roadRenderer.color = new Color(1f, 0.93f, 0.78f, 1f);
            else if (state.isLocked)
                roadRenderer.color = new Color(0.75f, 0.75f, 0.80f, 1f);
            else
                roadRenderer.color = Color.white;
        }

        private void ApplyOverlayBadge(PuzzleBoardState.BlockRuntimeState state)
        {
            if (overlayBadgeRenderer == null) return;
            overlayBadgeRenderer.transform.localRotation = Quaternion.identity;

            if (state.isLocked)
            {
                overlayBadgeRenderer.enabled = true;
                overlayBadgeRenderer.sprite = _visuals.lockBadge;
                return;
            }

            switch (state.specialType)
            {
                case SpecialTileType.OneWay:
                    overlayBadgeRenderer.enabled = true;
                    overlayBadgeRenderer.sprite = _visuals.oneWayArrow;
                    overlayBadgeRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, RoadConnection.ToAngleDegrees(state.oneWayDirection));
                    break;
                case SpecialTileType.RequiredSegment:
                    overlayBadgeRenderer.enabled = true;
                    overlayBadgeRenderer.sprite = _visuals.requiredBadge;
                    break;
                case SpecialTileType.BonusSegment:
                    overlayBadgeRenderer.enabled = true;
                    overlayBadgeRenderer.sprite = _visuals.bonusBadge;
                    break;
                case SpecialTileType.UnlockSwitch:
                    overlayBadgeRenderer.enabled = true;
                    overlayBadgeRenderer.sprite = _visuals.keyBadge;
                    break;
                default:
                    overlayBadgeRenderer.enabled = false;
                    break;
            }
        }

        private void ApplyAxisIndicator(PuzzleBoardState.BlockRuntimeState state)
        {
            if (axisIndicatorRenderer == null) return;
            bool movable = state.movementAxis != MovementAxis.None && !state.isLocked && state.specialType != SpecialTileType.FixedObstacle;
            if (!movable)
            {
                axisIndicatorRenderer.enabled = false;
                return;
            }
            axisIndicatorRenderer.enabled = true;
            axisIndicatorRenderer.sprite = state.movementAxis == MovementAxis.Horizontal
                ? _visuals.axisHBadge
                : _visuals.axisVBadge;
        }

        private IEnumerator PlayUnlockPop()
        {
            ApplyRoadSprite(RuntimeState);
            float t = 0f;
            Vector3 baseScale = Vector3.one;
            while (t < 0.25f)
            {
                t += Time.deltaTime;
                float s = 1f + Mathf.Sin((t / 0.25f) * Mathf.PI) * 0.16f;
                transform.localScale = baseScale * s;
                yield return null;
            }
            transform.localScale = baseScale;
        }

        private IEnumerator PulseHighlight()
        {
            while (highlightRenderer != null && highlightRenderer.enabled)
            {
                float alpha = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 6f);
                Color c = highlightRenderer.color;
                c.a = alpha;
                highlightRenderer.color = c;
                yield return null;
            }
        }
    }
}
