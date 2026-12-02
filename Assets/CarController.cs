using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    float speed = 0f;
    Vector2 startPos;
    bool gametry = false;
    GameDirector director;

    float carx;
    float cary;
    GameObject car;

    float carStopSpeed = 0.0001f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
        GameObject obj = GameObject.Find("GameDirector");
        this.car = GameObject.Find("car_0");
        this.director = obj.GetComponent<GameDirector>();
        this.carx = this.car.transform.position.x;
        this.cary = this.car.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            this.startPos =Mouse.current.position.value;
        }
        else if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Vector2 endPos = Mouse.current.position.value;
            float swiperLength = endPos.x - this.startPos.x;

            this.speed = swiperLength / 1000.0f;
            this.GetComponent<AudioSource>().Play();
            this.gametry = true;
        }


        transform.Translate(this.speed,0,0);
        this.speed *= 0.98f;

        if(this.speed < carStopSpeed && this.director.gameclear == false && this.gametry == true)
        {
            this.GetComponent<AudioSource>().Stop();
            this.director.car.transform.position = new Vector2(this.carx,this.cary);
            this.gametry = false;
        }
    }
}
