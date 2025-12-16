using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private Player player;

    private Animator animator;
    private Transform spriteTransform;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        player = GetComponentInParent<Player>();
        spriteTransform = transform;
    }

    private void Update()
    {
        animator.SetBool("IsRunning", player.IsRunning());

        if (player.IsRunning())
        {
            if (player.IsRunningRight())
            {
                spriteTransform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                spriteTransform.localScale = new Vector3(-1, 1, 1);
            }
        }
    }

    public void ForceStopRunning()
    {
        animator.SetBool("IsRunning", false);
    }
}