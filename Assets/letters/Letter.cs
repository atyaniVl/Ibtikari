using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "Letter", menuName = "ScriptableObjects/Letter")]
public class Letter : ScriptableObject
{
    public char letter;
    public Sprite letterImage_notLighten;
    public Sprite letterImage_lighten;
    public GameObject letter3D;
}
