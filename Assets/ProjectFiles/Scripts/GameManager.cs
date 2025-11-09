using System.Collections.Generic;
using ProjectFiles.Scripts.Mono;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts
{
    public class GameManager:MonoBehaviour
    {
        private GameCoreLibrary.GameCoreLibrary.CharacterBehaviour _characterBehaviour;
        private GameCoreLibrary.GameCoreLibrary.InputManager _inputManager;
        [SerializeField]private Transform playerSpawnPoint;
        [SerializeField]private Transform[] spawnPoints;
        private IInputControllable _input;
        private ISlowMotionEvent _slowMotionEvent;
        [Inject]
        private void Construct(PlayerCharacter player,HeadCharacter head,IInputControllable inputControllable,ISlowMotionEvent slowMotionEvent)
        {
            _input = inputControllable;
            _slowMotionEvent = slowMotionEvent;
            List<ICharacter> characters = new List<ICharacter>();
            characters.Add(player);
            player.gameObject.SetActive(true);
            player.transform.position = playerSpawnPoint.position;
            player.transform.rotation =playerSpawnPoint.rotation;
            head.gameObject.SetActive(true);
            characters.Add(head);
            var randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            head.transform.position = randomPoint.position;
            head.transform.rotation = randomPoint.rotation;
            _characterBehaviour = new GameCoreLibrary.GameCoreLibrary.CharacterBehaviour(characters, true);
            _inputManager = new GameCoreLibrary.GameCoreLibrary.InputManager(inputControllable);
            _slowMotionEvent.ChangeGameState(ISlowMotionEvent.EventGameState.RESUME);
        }
        private void Update()
        {
            _characterBehaviour.Tick();
            _inputManager.InputUpdate();
            _slowMotionEvent.EventMotion();
        }
        private void FixedUpdate()
        {
            _characterBehaviour.FixedTick();
        }
    }
}