using System.Drawing;
using System.Runtime.CompilerServices;
using UnityEngine;

public class samplescript : MonoBehaviour
{
    private SpriteRenderer parentRenderer;
    private SpriteRenderer childRenderer;

    public Color parentColor;
    public Color childColor;
    private void Start()
    {
        parentRenderer = GetComponent<SpriteRenderer>();
        childRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();

        parentRenderer.color = parentColor;
        childRenderer.color = childColor;
    }

    private void Awake()
    {
        //Debug.Log("uy gising siya");
    }

    private void OnEnable()
    {
        //Debug.Log("this code turned on");
    }

    private void OnDisable()
    {
        //Debug.Log("this code disabled");
    }

    private void Update()
    {
        //Debug.Log("shit runs every frame");

    }

    private void FixedUpdate()
    {
        //Debug.Log("fixed frame");
    }

    private void LateUpdate()
    {
        //Debug.Log("blah blah basta after ng update");
    }

}
