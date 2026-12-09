using System;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack
{
    public class RoomData : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _roomNameText;

        private RoomInfo _roomInfo;
        private Button _joinButton;
        
        // 프로퍼티 선언
        public RoomInfo RoomInfo
        {
            get => _roomInfo;
            set
            {
                _roomInfo = value;
                _roomNameText.text = $"{_roomInfo.Name} ({_roomInfo.PlayerCount}/{_roomInfo.MaxPlayers})";
                
                _joinButton.onClick.RemoveAllListeners();
                // 버튼 클릭 이벤트
                _joinButton.onClick.AddListener(() =>
                {
                    GameEvents.RaiseOnJoinRoomRequest(_roomInfo.Name);
                });
            }
        }
        
        private void Awake()
        {
            _roomNameText = GetComponentInChildren<TextMeshProUGUI>();
            _joinButton = GetComponent<Button>();
        }

        private void OnDestroy()
        {
            _joinButton.onClick.RemoveAllListeners();
        }
    }
}
