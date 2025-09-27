using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class GameManger : MonoBehaviour
{
    private GameObject player;

    private GameObject dragController;  

    public float distance;

    public LayerMask enemyLayerMask;

    private int playerValue;

    private int enemyCounter = 0;

    public GameObject winPage;

    public GameObject losePage;

    public AudioSource enemyDieSoundEffect;

    public AudioSource playerDieSoundEffect;

    public AudioSource winSound;

    public AudioSource loseSound;

    public Transform DeathEffect;

    public Transform RewardAdEffect;

    public ParticleSystem winEffect;

    private bool enableWinStatus;

    public bool enableLoseStatus;

    public Transform pauseButton;

    private int j = 0;


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        dragController = GameObject.FindGameObjectWithTag("DragController");

        playerValue = player.GetComponent<Dragable>().PlayerValue;

        winPage.SetActive(false);
        losePage.SetActive(false);  

        enableWinStatus = true; 
        enableLoseStatus= true;

        pauseButton.gameObject.SetActive(true);

    }

    // Update is called once per frame
    void Update()
    {
       
        if (Input.GetMouseButtonUp(0) || (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Ended))
        {
            RaycastHit2D hit = Physics2D.Raycast(player.transform.position, Vector2.zero, distance, enemyLayerMask);
            if (hit.collider != null)
            {

                int enemyValue = hit.collider.gameObject.GetComponent<EquationAnswer>().EnemyValue;

                if (playerValue > enemyValue && enemyValue != 0)
                {

                    playerValue += enemyValue;
                    player.GetComponentInChildren<TextMeshPro>().text = playerValue.ToString();

                    hit.collider.GetComponent<EquationAnswer>().EnemyValue = 0;  
                    hit.collider.GetComponentInChildren<TextMeshPro>().text = "";
                    hit.collider.GetComponentInChildren<SpriteRenderer>().enabled = false;
                    hit.collider.GetComponentInChildren<Animator>().enabled = false;
                    Transform deathFish = hit.collider.GetComponentInChildren<SpriteRenderer>().transform;
                    Instantiate(DeathEffect, deathFish.position - new Vector3(0 , 1, 0), DeathEffect.rotation);
                     
                    enemyDieSoundEffect.Play();
                    enemyCounter++;


                    Destroy(hit.collider.GetComponent<Empty>());  

                }
                else if(enemyValue > playerValue && enableLoseStatus)
                {
                    Debug.Log("Game Over");

                    enemyValue += playerValue;
                    hit.collider.GetComponentInChildren<TextMeshPro>().text = enemyValue.ToString();

                    player.gameObject.SetActive(false);
                    playerDieSoundEffect.Play();

                    Transform playerTransform = player.GetComponent<Transform>();
                    Instantiate(DeathEffect, playerTransform.position - new Vector3(0, 1, 0), DeathEffect.rotation);

                    Invoke("gameOver", 1); //delay some secounds

                    enableLoseStatus = false;   
                }
                
            }
            EquationAnswer[] enemyNum = FindObjectsOfType<EquationAnswer>();

            if (enemyNum.Length == enemyCounter && enableWinStatus)
            {
                Debug.Log("Win");

                Invoke("win", 1); //delay some secounds

                enableWinStatus = false;

                
            }
        }

        

        //To give reward from reward ad
        bool watched = GameObject.FindGameObjectWithTag("RewardAd").GetComponent<RewardAd>().Watched;
        if (watched)
        {
            
            Empty[] enemyValue = FindObjectsOfType<Empty>();

            enemyValue[j].GetComponentInChildren<TextMeshPro>().text = enemyValue[j].GetComponent<EquationAnswer>().EnemyValue.ToString();
            Destroy(enemyValue[j].GetComponent<Empty>());

            Instantiate(RewardAdEffect, enemyValue[j].GetComponentInChildren<TextMeshPro>().transform.position + new Vector3(0f,0.3f,0f) , DeathEffect.rotation);

            

            Debug.Log(j);
            GameObject.FindGameObjectWithTag("RewardAd").GetComponent<RewardAd>().Watched=false;
       
        }
        
        

    }

    private void win()
    {
        winPage.SetActive(true);
        winEffect.Play();
        winSound.Play();
        dragController.GetComponent<DragController>().enabled = false;
        pauseButton.gameObject.SetActive(false);
    }

    private void gameOver()
    {
        losePage.SetActive(true);
        loseSound.Play();
        pauseButton.gameObject.SetActive(false);   
    }
}
