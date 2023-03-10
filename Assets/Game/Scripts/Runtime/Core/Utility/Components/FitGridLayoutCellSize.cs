using UnityEngine;
using UnityEngine.UI;

namespace Lunacy.Runtime.Core.Utility.Components
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform), typeof(GridLayoutGroup))]
    public sealed class FitGridLayoutCellSize : MonoBehaviour
    {
        [SerializeField] private Axis _axis;
        [SerializeField] private RatioMode _ratioMode;
        [SerializeField] private float _preferredCellSize;
        
        private RectTransform _rectTransform;
        private GridLayoutGroup _grid;

        private void Awake()
        {
            _rectTransform = transform as RectTransform;
            _grid = GetComponent<GridLayoutGroup>();
        }

        private void Start()
        {
            UpdateCell();
        }

        private void OnRectTransformDimensionsChange()
        {
            UpdateCell();
        }

#if UNITY_EDITOR
        [ExecuteAlways]
        private void Update()
        {
            _rectTransform = transform as RectTransform;
            _grid = GetComponent<GridLayoutGroup>();
            
            UpdateCell();
        }
#endif

        private void UpdateCell()
        {
            if (_axis == Axis.X)
            {
                if (_grid.constraint == GridLayoutGroup.Constraint.Flexible)
                {
                    _grid.constraintCount = (int) (_rectTransform.rect.width / _preferredCellSize);
                }
                
                var spacing = (_grid.constraintCount - 1) * _grid.spacing.x;
                var contentSize = _rectTransform.rect.width - _grid.padding.left - _grid.padding.right - spacing;
                var sizePerCell = contentSize / _grid.constraintCount;

                _grid.cellSize = new Vector2(sizePerCell, _ratioMode == RatioMode.Free ? _grid.cellSize.y : sizePerCell);
            }
            else
            {
                if (_grid.constraint == GridLayoutGroup.Constraint.Flexible)
                {
                    _grid.constraintCount = (int) (_rectTransform.rect.height / _preferredCellSize);
                }
                
                var spacing = (_grid.constraintCount - 1) * _grid.spacing.y;
                var contentSize = _rectTransform.rect.height - _grid.padding.top - _grid.padding.bottom - spacing;
                var sizePerCell = contentSize / _grid.constraintCount;

                _grid.cellSize = new Vector2(_ratioMode == RatioMode.Free ? _grid.cellSize.x : sizePerCell, sizePerCell);
            }
        }

        private enum Axis
        {
            X,
            Y,
        }

        private enum RatioMode
        {
            Free,
            Fixed,
        }
    }
}