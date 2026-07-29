using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public enum State
    {
        Moving,
        Minigame,
        UI,
    }
    public State state;

    public static StateMachine instance;
    private void Awake()
    {
        if (instance != null && instance != this) 
            Destroy(this);
        else 
            instance = this;

        state = State.Moving;
    }
}
