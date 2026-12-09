using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunShotController : MonoBehaviour
{

    [SerializeField]
    private List<Animator> guns;

    private string[] animNames = {"left_gun_anim", "center_gun_anim", "right_gun_anim"};

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 3; i ++) guns[i].enabled = false;   
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Shot(int index) {
        if(index > 2) return;
        guns[index].enabled = true;
        guns[index].Play(animNames[index], 0, 0);
    }

    
    
}
