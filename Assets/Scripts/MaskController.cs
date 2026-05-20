using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MaskController : MonoBehaviour
{
    public Material anatomyMat;
    public RawImage targetImage;
    public GameObject maskDisable;
    public string recordedfacename;

    [System.Serializable]
    public class faceParts
    {
        public string name;
        public float x, y;
        public int id;
        public List<FaceSideParts> faceSidePaths;
    }

    [System.Serializable]
    public class FaceSideParts
    {
        public string name;
        public float x, y;
       
    }



    public List<faceParts>  faceSides;
    

    private void Start()
    {
        // SetMaskFromAi("chin");

        ClearMask();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.M))
        {
            SetMaskFromAi("chin");
        }
    }

    public void RandomCall()
    {

        int n = Random.Range(0, 3); // 0,1,2

        if (n == 0)
        {
            SetMaskFromAi("chin");
        }
        else if (n == 1)
        {
            SetMaskFromAi("foreheadright");
        }
        else if (n == 2)
        {
            SetMaskFromAi("foreheadleft");
        }
    }


    public void SetMaskFromAi(string faceSide)
    {

        Debug.Log("SetMaskAI");
        foreach(var a in faceSides)
        {
            if(a.name == faceSide)
            {
               
                SetMaskPosition(a.x,a.y);

                recordedfacename = a.name;
            }
        }
    }
    public void SetMaskPosition(float posX, float posY)
    {
        // anatomyMat.SetVector("_MaskPos", pos);

        maskDisable.GetComponent<Mask>().enabled = false;
        //anatomyMat.SetFloat("_MaskPosX", posX);
        //anatomyMat.SetFloat("_MaskPosY", posY);

        anatomyMat.SetFloat("_MaskCenterX", posX);
        anatomyMat.SetFloat("_MaskCenterY", posY);

        maskDisable.GetComponent<Mask>().enabled = true;
    }


    //To clear the mask by moving left corner
    public void ClearMask()
    {
        maskDisable.GetComponent<Mask>().enabled = false;
        Vector2 maskPos = new Vector2(1f, 0.27f);
        SetMaskPosition(1.5f,0f);
        maskDisable.GetComponent<Mask>().enabled = true;
    }

    //Change face texture and anatomy
    public void SwapFacAnatomy(Texture2D faceText,Texture2D anatText,int n)
    {
        maskDisable.GetComponent<Mask>().enabled = false;
        Debug.Log("SwapFaceanatomy");
        // Get the material instance specifically from the RawImage
        // Using .material (instead of .sharedMaterial) creates a unique runtime copy
        Material runtimeMat = targetImage.material;

        runtimeMat.SetTexture("_FaceTex", faceText);
        runtimeMat.SetTexture("_AnatomyTex", anatText);
        // Re-assigning the material forces a complete refresh of the CanvasRenderer
        targetImage.material = null;
        targetImage.material = anatomyMat;

        foreach(var a in faceSides)
        {
            if (a.name == recordedfacename)
            {

                if (n == 0)
                {
                    SetMaskPosition(a.faceSidePaths[0].x, a.faceSidePaths[0].y);
                }
                else if(n==2)
                {
                    SetMaskPosition(a.faceSidePaths[1].x, a.faceSidePaths[1].y);
                }
                else if (n == 1)
                {
                    SetMaskPosition(a.x, a.y);
                }

                recordedfacename = a.name;
            }
        }

        maskDisable.GetComponent<Mask>().enabled = true;
    }




}