using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct DefaultEnviroByAct
{
    public GameManager.EnumGameAct GameAct;
    public GameObject DefaultItemOnCart;
}

public class EnviroHandler : MonoBehaviour
{
    [SerializeField] private List<DefaultEnviroByAct> _acts;

    private void Start()
    {
        GameManager.Instance.OnGameLevelChanged += HandleEnviroSwitch;
    }

    private void OnDisable()
    {
        if(GameManager.Instance != null)
            GameManager.Instance.OnGameLevelChanged -= HandleEnviroSwitch;
    }

    private void HandleEnviroSwitch(GameManager.EnumGameAct gameAct)
    {
        DefaultEnviroByAct newEnviro = _acts.Find(e => e.GameAct == gameAct);
        newEnviro.DefaultItemOnCart.SetActive(true);
        if (GameManager.Instance.CurrentGameAct - 1 != 0)
        {
            DefaultEnviroByAct oldEnviro = _acts.Find(e => e.GameAct == gameAct - 1);
            oldEnviro.DefaultItemOnCart.SetActive(false);
        }
    }
}
