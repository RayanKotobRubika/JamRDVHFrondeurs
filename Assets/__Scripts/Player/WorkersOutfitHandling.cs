using System;
using UnityEngine;

public class WorkersOutfitHandling : MonoBehaviour
{
    [SerializeField] private Material _act2Outfit;
    [SerializeField] private Renderer _renderer;

    private void Start()
    {
        GameManager.Instance.OnGameLevelChanged += ChangeOutfit;
    }

    private void ChangeOutfit(GameManager.EnumGameAct gameAct)
    {
        if(gameAct == GameManager.EnumGameAct.Act2)
            _renderer.material = _act2Outfit;
    }
}
