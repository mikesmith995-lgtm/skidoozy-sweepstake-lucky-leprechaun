using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mkey;

public class HumanAnimationController : MonoBehaviour
{
    private static HumanAnimationController _instance = null;

    public static HumanAnimationController Instance()
    {
        if (_instance == null)
        {
            _instance = new HumanAnimationController();
        }
        return _instance;
    }

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }


    private Animator animator;


    private SoundMaster MSound { get { return SoundMaster.Instance; } }

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();

        // int rand = UnityEngine.Random.Range(0, 100);
        // PlayHumanAnimation(rand % 2);
        // PlayHumanAnimation(1);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void EndAnimation(int mode)
    {
        animator.SetInteger("status", mode);
    }

    public void PlayHumanAnim()
    {
        animator.SetInteger("status", 1);
    }


    public void PlayHumanAnimation(int mode)
    {
        animator.SetInteger("status", mode);
    }

}
