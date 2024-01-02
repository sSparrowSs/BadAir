using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeLevel : MonoBehaviour
{
    public static int Level = 1;

    public void LevelEasy()
    {
        Level = 1;
    }

    public void LevelVeryHard()
    {
        Level = 2;
    }

}
