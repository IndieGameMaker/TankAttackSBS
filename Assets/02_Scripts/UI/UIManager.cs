using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack.Lobby
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _nickName;
        [SerializeField] private TMP_InputField _roomName;
        [SerializeField] private Button _loginButton;
        [SerializeField] private Button _createRoomButton;

        private void Start()
        {
            _loginButton.onClick.AddListener(OnLoginButtonClick);
            _createRoomButton.onClick.AddListener(OnCreateRoomButtonClick);
        }

        private void OnLoginButtonClick()
        {
            string nickName = GetValidNickName();
            GameEvents.RaiseOnLoginRequest(nickName);
        }

        private void OnCreateRoomButtonClick()
        {
            
        }
        
        // 닉네임 유효성 체크
        private string GetValidNickName()
        {
            string nickName = string.IsNullOrEmpty(_nickName.text) 
                                ? $"PLAYER_{Random.Range(0, 1001):0000}" 
                                : _nickName.text;
            
            PlayerPrefs.SetString("NICKNAME", nickName);
            return nickName;
        }
    }
}
