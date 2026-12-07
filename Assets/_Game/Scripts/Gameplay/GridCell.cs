using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    public class GridCell : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer backgroundRenderer;
        [SerializeField] private SpriteRenderer markerRenderer;
        [SerializeField] private SpriteRenderer hintTargetRenderer;

        public Vector2Int GridPosition { get; private set; }
        public CellTerrainType Terrain { get; private set; }

        private Sprite _normalSprite;
        private Sprite _waterSprite;
        private Sprite _startBadge;
        private Sprite _endBadge;

        public void ConfigureSprites(Sprite normalSprite, Sprite waterSprite, Sprite startBadge, Sprite endBadge)
        {
            _normalSprite = normalSprite;
            _waterSprite = waterSprite;
            _startBadge = startBadge;
            _endBadge = endBadge;
        }

        public void Setup(Vector2Int gridPos, CellTerrainType terrain, bool isStart, bool isEnd, GridDirection dir)
        {
            GridPosition = gridPos;
            Terrain = terrain;

            if (backgroundRenderer != null)
            {
                backgroundRenderer.sprite = terrain == CellTerrainType.WaterGap ? _waterSprite : _normalSprite;
            }

            if (markerRenderer != null)
            {
                if (isStart)
                {
                    markerRenderer.enabled = true;
                    markerRenderer.sprite = _startBadge;
                    markerRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, RoadConnection.ToAngleDegrees(dir));
                }
                else if (isEnd)
                {
                    markerRenderer.enabled = true;
                    markerRenderer.sprite = _endBadge;
                    markerRenderer.transform.localRotation = Quaternion.identity;
                }
                else
                {
                    markerRenderer.enabled = false;
                }
            }

            SetHintHighlight(false);
        }

        public void SetHintHighlight(bool active)
        {
            if (hintTargetRenderer != null)
            {
                hintTargetRenderer.enabled = active;
            }
        }
    }
}
