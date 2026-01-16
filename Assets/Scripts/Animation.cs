using UnityEngine;

public class Animation : MonoBehaviour
{

    [SerializeField] float minspeedTranform, maxspeedTranform, speedTranform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        AnimationScaleObject();
    }



    public void AnimationScaleObject()
    {
        float t = Mathf.PingPong(Time.time * speedTranform, 1f);
        float scale = Mathf.Lerp(minspeedTranform, maxspeedTranform, t);
        transform.localScale = new Vector3(scale, scale, scale);

    }
}
