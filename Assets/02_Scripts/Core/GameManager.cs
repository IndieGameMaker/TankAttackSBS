using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TankAttack
{
    public class GameManager : MonoBehaviourPunCallbacks
    {
        public static GameManager Instance { get; private set; }

        private const string TankPrefabName = "Tank";
        
        [SerializeField] private Button _leaveRoomButton;
        [SerializeField] private TextMeshProUGUI _playerListText;
        [SerializeField] private TextMeshProUGUI _messageListText;
        [SerializeField] private TMP_InputField _chatMessageInput;
        [SerializeField] private Button _sendMessageButton;

        #region Unity CallBacks

        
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
        private IEnumerator Start()
        {
            _chatMessageInput.onSubmit.AddListener(OnSendMessage);
            _sendMessageButton.onClick.AddListener(() => OnSendMessage(_chatMessageInput.text));
            // PhotonNetwork.IsMessageQueueRunning = false;
            // 씬 로딩
            // PhotonNetwork.IsMessageQueueRunning = true;
            yield return new WaitForSeconds(0.2f);
            
            // 룸 이름 표기
            DisplayRoomInfo();
            // 접속자 리스트 표기
            DisplayPlayerList();
            
            SpawnTank();
        }

        private void OnSendMessage(string msg)
        {
            if (string.IsNullOrEmpty(msg)) return;
            string msgText = $"<color=#00ff00>[{PhotonNetwork.NickName}]</color>: {msg}";
            SendMessageByRPC(msgText);

            _chatMessageInput.text = ""; // 입력필드 삭제
            _chatMessageInput.ActivateInputField(); // 포커스
        }

        public override void OnEnable()
        {
            base.OnEnable();
            _leaveRoomButton.onClick.AddListener(RequestExitRoom);
        }
        
        public override void OnDisable()
        {
            base.OnDisable();
            _leaveRoomButton.onClick.RemoveAllListeners();
        }
        #endregion
        
        private void RequestExitRoom()
        {
            PhotonNetwork.LeaveRoom();
        }

        // 해당 클라이언트의 데이터를 초기화 후 호출되는 콜백 => 로비로 이동가능하는 의미
        public override void OnLeftRoom()
        {
           Cursor.lockState = CursorLockMode.None;
           Cursor.visible = true;

           if (photonView.IsMine)
           {
               string msg = $"<color=#00ff00>[{PhotonNetwork.NickName}]</color>님이 퇴장했습니다.";
               SendMessageByRPC(msg);
           }

           SceneManager.LoadScene("01_Scenes/Lobby");
        }
        
        private void DisplayPlayerList()
        {
            string playerList = "";
            
            foreach (var player in PhotonNetwork.PlayerList)
            {
                string _color = player.IsMasterClient ? "#ff0000" : "#00ff00";
               playerList += $"<color={_color}>{player.NickName}</color>\n";
            }
            
            _playerListText.text = playerList;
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

        // RPC를 호출하는 레퍼 메서드
        public void SendMessageByRPC(string msg)
        {
            photonView.RPC(nameof(DisplayMessage), RpcTarget.AllBufferedViaServer, msg);
        }
        
        [PunRPC]
        private void DisplayMessage(string msg)
        {
            _messageListText.text += $"{msg}\n";
        }
        
        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
            DisplayRoomInfo();
            // 접속자 리스트 표기
            DisplayPlayerList();
        }

        public override void OnPlayerLeftRoom(Player otherPlayer)
        {
            DisplayRoomInfo();
            // 접속자 리스트 표기
            DisplayPlayerList();
        }
    }
}