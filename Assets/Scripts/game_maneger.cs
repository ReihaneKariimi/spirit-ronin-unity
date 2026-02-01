using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class game_maneger : MonoBehaviour
{
    public int Score = 0;

    public int life = 4;

    public TextMeshProUGUI Score_Text;


    public GameObject Enemy_Prifabs;



    public GameObject Win_Panel;

    public GameObject Lost_panel;

    [Header("Lifs")]
    public GameObject Life1;
    public GameObject Life2;
    public GameObject Life3;
    public GameObject Life4;


    public Transform targer;



    public AudioSource lostLife;
    public AudioSource Loss_Sound;
    public AudioSource Win_Sound;



    public void addOneLife()
    {
        life += 1;

        if (life == 3)
            Life4.SetActive(true);
        else if (life == 2)
            Life3.SetActive(true);
        else if (life == 1)
            Life2.SetActive(true);
        else if (life == 0)
            Life1.SetActive(true);

    }


    public void LostOneLife()
    {
        life -= 1;

        if (life == 3)
            Life4.SetActive(false);
        else if (life == 2)
            Life3.SetActive(false);
        else if (life == 1)
            Life2.SetActive(false);
        else if (life == 0)
            Life1.SetActive(false);

        lostLife.Play();

        if (life == 0)
        {
            You_lost();
        }
    }


    public void AddScore( int Ammont)
    {
        Score += Ammont;
        Score_Text.text = "Score : " + Score;

        if (Score >= 100  ) {
        You_win();
        }
    }

    public void You_lost()
    {
        Loss_Sound.Play();
        Lost_panel.SetActive(true);
        Time.timeScale = 0;
    }

    public void reset_Game()
    {
        SceneManager.LoadScene(0);
    }
    public void You_win()
    {
        Win_Sound.Play();
        Win_Panel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Add_Gost_Kids(Transform gost_transform)
    {
        gost_transform.position = new Vector3(gost_transform.position.x , 0 , gost_transform.position.z) ;


      GameObject enemy1 =  Instantiate(Enemy_Prifabs , gost_transform , false) ;


        enemy1.GetComponent<EnemyScript>().game_Maneger = this ;
        enemy1.GetComponent<EnemyScript>().target = targer;
        gost_transform.position = new Vector3(gost_transform.position.x, 1.5f, gost_transform.position.z);

        GameObject enemy2 = Instantiate(Enemy_Prifabs, gost_transform, false);


        enemy2.GetComponent<EnemyScript>().game_Maneger = this;
        enemy2.GetComponent<EnemyScript>().target = targer;
    }



}
