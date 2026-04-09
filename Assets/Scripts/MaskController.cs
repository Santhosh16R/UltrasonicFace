using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MaskController : MonoBehaviour
{
    public Material anatomyMat;

    [System.Serializable]
    public class faceParts
    {
        public string name;
        public float x, y;
    }

    public List<faceParts>  faceSides;

    private void Start()
    {
       // SetMaskFromAi("chin");
    }

    public void SetMaskFromAi(string faceSide)
    {

        Debug.Log("SetMaskAI");
        foreach(var a in faceSides)
        {
            if(a.name == faceSide)
            {
               
                SetMaskPosition(a.x,a.y);
            }
        }
    }
    public void SetMaskPosition(float posX, float posY)
    {
       // anatomyMat.SetVector("_MaskPos", pos);
        anatomyMat.SetFloat("_MaskPosX", posX);
        anatomyMat.SetFloat("_MaskPosY", posY);
    }


    //To clear the mask by moving left corner
    public void ClearMask()
    {
        Vector2 maskPos = new Vector2(1f, 0.27f);
        SetMaskPosition(1f,0f);
    }




}