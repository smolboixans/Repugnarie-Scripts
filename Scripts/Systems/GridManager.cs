using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    public static GridManager instance;
    void Awake()
    {
        if (instance != null && instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
    }

    public Grid _worldGrid;
    public Vector4 _worldBounds;
    public Vector4 _playerBounds;
    public Vector4 _bossBounds;

    public Tilemap _environmentTiles, _overlayTiles, _playerTiles, _effectsTiles;
    public Tile _warningOverlayTile;
    public GameObject _critParticle, _missParticle;

    [HideInInspector]
    public List<ActionAgent> _gameCharacters = new List<ActionAgent>();
}
