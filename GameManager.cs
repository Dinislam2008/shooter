using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviourPunCallbacks
{
    [SerializeField] List<Transform> spawns = new List<Transform>();
    [SerializeField] List<Transform> spawnsWalk = new List<Transform>();
    [SerializeField] List<Transform> spawnsTurret = new List<Transform>();
    int randSpawn;
    //—сылка на текст
    [SerializeField] public TMP_Text playersText;
    //ћассив, в котором будут хранитс€ все игроки
    GameObject[] players;
    //—писок, в котором будут хранитс€ живые игроки
    List<string> activePlayers = new List<string>();
    // Start is called before the first frame update
    int checkPlayers = 0;
    //создаем переменную
    private int previousPlayerCount;

    void Start()
    {
        //получаем рандомное число
        randSpawn = Random.Range(0, spawns.Count);
        PhotonNetwork.Instantiate("Player", spawns[randSpawn].position, spawns[randSpawn].rotation);
        Invoke("SpawnEnemy", 5f);
        previousPlayerCount = PhotonNetwork.PlayerList.Length;
    }
    private void Update()
    {
        if (PhotonNetwork.PlayerList.Length < previousPlayerCount)
        {
            ChangePlayersList();
        }
        previousPlayerCount = PhotonNetwork.PlayerList.Length;
    }
    //ћетод дл€ кнопки
    public void ExitGame()
    {
        PhotonNetwork.LeaveRoom();
    }
    //ћетод фотон, который срабатывает при выходе
    public override void OnLeftRoom()
    {
        //запускаем сцену с ћеню игры
        SceneManager.LoadScene(0);
        //обновл€ем список игроков в матче
        ChangePlayersList();
    }
    [PunRPC]
    public void PlayerList()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
        activePlayers.Clear();
        foreach (GameObject player in players)
        {
            //если игрок жив, то
            if (player.GetComponent<PlayerController>().dead == false)
            {
                //добавл€ем его сетевое им€ в список активных игроков
                activePlayers.Add(player.GetComponent<PhotonView>().Owner.NickName);
            }
        }
        playersText.text = "Players in game : " + activePlayers.Count.ToString();
        //≈сли у нас осталс€ 1 игрок, то..
        if (activePlayers.Count <= 1 && checkPlayers > 0)
        {
            PlayerPrefs.SetString("Winner", activePlayers[0]);
            //»щем всех врагов на карте и кладем их в массив
            var enemies = GameObject.FindGameObjectsWithTag("enemy");
            //ѕеребираем всех врагов в массиве
            foreach (GameObject enemy in enemies)
            {
                //¬сем врагам вычитаем 100HP(если у твоих врагов больше HP, то измени кол-во отнимаемых HP)
                enemy.GetComponent<Enemy>().ChangeHealth(100);
            }
            Invoke("EndGame", 5f);
        }
        checkPlayers++;
    }
    void EndGame()
    {
        //переходим в Lobby
        PhotonNetwork.LoadLevel("Lobby");
    }
    public void ChangePlayersList()
    {
        photonView.RPC("PlayerList", RpcTarget.All);
    }

    public void SpawnEnemy()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            for (int i = 0; i < spawnsWalk.Count; i++)
            {
                PhotonNetwork.Instantiate("WalkEnemy", spawnsWalk[i].position, spawnsWalk[i].rotation);
            }
            for (int i = 0; i < spawnsTurret.Count; i++)
            {
                PhotonNetwork.Instantiate("Turret", spawnsTurret[i].position, spawnsTurret[i].rotation);
            }
        }
    }

}
