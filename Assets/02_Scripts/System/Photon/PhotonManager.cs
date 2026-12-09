using System;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TankAttack;
using TMPro;
using Random = UnityEngine.Random;

public class PhotonManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private string _gameVersion = "1.0";
    [SerializeField] private byte _maxPlayers = 20;

    [SerializeField] private GameObject _roomPrefab;
    [SerializeField] private Transform _parentTr;

    
    private const string TankPrefabName = "Tank";
    
    // 룸 목록 관리용 딕셔너리
    private Dictionary<string, GameObject> _roomDict = new Dictionary<string, GameObject>();

    private void Awake()
    {
        PhotonNetwork.GameVersion = _gameVersion;
        //PhotonNetwork.NickName = _nickName;
        // 방장이 새로운 씬을 로딩하면 해당 룸에 있는 모든 클라이언트가 자동으로 해당 씬이 로딩
        PhotonNetwork.AutomaticallySyncScene = true;
        
        // 이벤트 구독
        GameEvents.OnLoginRequest += HandleLoginRequest;
        GameEvents.OnCreateRoomRequest += HandleCreateRoomRequest;
        GameEvents.OnJoinRoomRequest += HandleJoinRoomRequest;
    }

    private void OnDestroy()
    {
        GameEvents.OnLoginRequest -= HandleLoginRequest;
        GameEvents.OnCreateRoomRequest -= HandleCreateRoomRequest;
        GameEvents.OnJoinRoomRequest -= HandleJoinRoomRequest;
    }


    
    
    private void HandleJoinRoomRequest(string roomName)
    {
        var nickName = TankAttack.Lobby.UIManager.Instance.GetValidNickName();
        PhotonNetwork.NickName = nickName;
        PhotonNetwork.JoinRoom(roomName);
    }

    private void HandleCreateRoomRequest(string nickName, string roomName)
    {
        PhotonNetwork.NickName = nickName;
        
        // 방 생성 옵션
        var ro = new RoomOptions()
        {
            IsOpen = true,
            IsVisible = true,
            MaxPlayers = _maxPlayers
        };
        PhotonNetwork.CreateRoom(roomName, ro);
    }

    private void HandleLoginRequest(string nickName)
    {
        PhotonNetwork.NickName = nickName;
        PhotonNetwork.JoinRandomRoom();
    }

    private void Start()
    {
        if (PhotonNetwork.IsConnected) return;
        
        // 포톤 서버에 접속 요청
        PhotonNetwork.ConnectUsingSettings();
    }

    #region Photon Callbacks
    public override void OnConnectedToMaster()
    {
        Debug.Log("포톤 서버에 접속 되었습니다.");
        
        // 로비 입장 요청 : 로비에 입장해야지만 룸 목록을 받아올 수 있다.
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("로비에 입장 완료");
        // 미리 생성된 방에 랜덤하게 입장 요청
        // PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log($"방 입장 실패: {message}");
        
        // 방 생성
        // 룸 옵션 설정
        RoomOptions ro = new RoomOptions()
        {
            IsOpen = true,
            IsVisible = true,
            MaxPlayers = _maxPlayers
        };

        PhotonNetwork.CreateRoom($"Room_{Random.Range(0, 1000):0000}", ro);
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("룸 생성 완료");
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("룸 입장 완료");
        Debug.Log(PhotonNetwork.CurrentRoom.Name);
        Debug.Log(PhotonNetwork.CurrentRoom.PlayerCount);
        
        // 씬 로딩
        // if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel("BattleField");
        }
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (var room in roomList)
        {
            // 사라진 룸 제거
            if (room.RemovedFromList)
            {
                if (_roomDict.TryGetValue(room.Name, out var tempRoom))
                {
                    Destroy(tempRoom);
                    _roomDict.Remove(room.Name);
                }
                continue;
            }
            
            // 새로 생성된 룸일 경우
            if (_roomDict.ContainsKey(room.Name) == false)
            {
                // 처음 생성된 룸의 버튼 생성
                var _room = Instantiate(_roomPrefab, _parentTr);
                _room.name = $"ROOM_{room.Name}";
                _room.GetComponent<RoomData>().RoomInfo = room;
                
                // 생성한 룸 인스턴스를 딕셔너리에 저장
                _roomDict[room.Name] = _room; // 인덱서 방식으로 추가
            }
            else
            {
                if (_roomDict.TryGetValue(room.Name, out var tempRoom))
                {
                    tempRoom.GetComponent<RoomData>().RoomInfo = room;
                }
            }
        }
    }
    
    #endregion
}
