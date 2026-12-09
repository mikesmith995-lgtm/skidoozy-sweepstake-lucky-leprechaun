using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuspanceAnimController : MonoBehaviour
{

    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySuspanceAnim() {
        animator.enabled = true;
        gameObject.GetComponent<SpriteRenderer>().enabled = true;
        animator.SetInteger("status", 0);
    }

    public void StopSuspanceAnim() {
        animator.SetInteger("status", 1);
        animator.enabled = false;
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void SetSuspanceAnimStatus(int _status) {
        animator.SetInteger("status", _status);
    }
}
