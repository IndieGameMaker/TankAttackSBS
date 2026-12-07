using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace TankAttack
{
    public class GameManager : MonoBehaviourPunCallbacks
    {
        public static GameManager Instance { get; private set; }

        private const string TankPrefabName = "Tank";
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // 룸 이름 표기
            DisplayRoomInfo();
            
            SpawnTank();
        }

        private void DisplayRoomInfo()
        {
            var roomName = PhotonNetwork.CurrentRoom.Name;
            var playerCount = PhotonNetwork.CurrentRoom.PlayerCount;
            var maxPlayers = PhotonNetwork.CurrentRoom.MaxPlayers;
            
            UIManager.Instance.roomNameText.text = $"{roomName} ({playerCount}/{maxPlayers})";
        }
        
        
        private void SpawnTank()
        {
            // 생성할 위치 좌표
            Vector3 pos = new Vector3(Random.Range(-100f, 100f), 10.0f, Random.Range(-100f, 100f));
            // 네트워크 탱크 생성
            PhotonNetwork.Instantiate(TankPrefabName, pos, Quaternion.identity);            
        }

        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
            DisplayRoomInfo();
        }

        public override void OnPlayerLeftRoom(Player otherPlayer)
        {
            DisplayRoomInfo();
        }
    }
}