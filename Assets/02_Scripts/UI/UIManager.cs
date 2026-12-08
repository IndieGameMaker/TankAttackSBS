using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack.Lobby
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;
        [SerializeField] private TMP_InputField _nickName;
        [SerializeField] private TMP_InputField _roomName;
        [SerializeField] private Button _loginButton;
        [SerializeField] private Button _createRoomButton;

        private void Awake()
        {
            Instance = this;
        }
        
        private void Start()
        {
            _loginButton.onClick.AddListener(OnLoginButtonClick);
            _createRoomButton.onClick.AddListener(OnCreateRoomButtonClick);
            
            // 한번 저장된 닉네임 자동으로 표기
            _nickName.text = PlayerPrefs.GetString("NICKNAME", "");
        }

        private void OnLoginButtonClick()
        {
            string nickName = GetValidNickName();
            GameEvents.RaiseOnLoginRequest(nickName);
        }

        private void OnCreateRoomButtonClick()
        {
            string nickName = GetValidNickName();
            string roomName = string.IsNullOrEmpty(_roomName.text) ? $"ROOM_{Random.Range(0, 1001)}" : _roomName.text;
            // 이벤트 발행 요청
            GameEvents.RaiseOnCreateRoomRequest(nickName, roomName);
        }
        
        // 닉네임 유효성 체크
        public string GetValidNickName()
        {
            string nickName = string.IsNullOrEmpty(_nickName.text) 
                                ? $"PLAYER_{Random.Range(0, 1001):0000}" 
                                : _nickName.text;
            
            PlayerPrefs.SetString("NICKNAME", nickName);
            return nickName;
        }
    }
}
