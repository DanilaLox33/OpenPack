using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Project.CardSystem
{
    public class CardCreator : EditorWindow
    {
        private string _folderPath = "Assets/Cards";
        
        [Serializable]
        public struct CardDataAsset
        {
            public TextAsset NamePool;
            public List<Sprite> SpritePool;
        }

        [SerializeField] private CardDataAsset cardDataAsset = new();


        private SerializedObject _currentAssetObject;
        private SerializedProperty _currentAssetProperty;


        [MenuItem("Window/Card Creator")]
        public static void ShowWindow()
        {
            GetWindow<CardCreator>("Card Creator");
        }

        private void OnEnable()
        {
            _currentAssetObject = new SerializedObject(this);
            _currentAssetProperty = _currentAssetObject.FindProperty("cardDataAsset");
        }

        private void OnGUI()
        {
            GUILayout.Label("Card creator", EditorStyles.boldLabel);

            _currentAssetObject.Update();

            _folderPath = EditorGUILayout.TextField("Save Folder", _folderPath);

            EditorGUILayout.PropertyField(_currentAssetProperty, new GUIContent("Sprites"), true);

            if (GUILayout.Button("Create Shop Items from CardData")) CreateCardAsset();

            _currentAssetObject.ApplyModifiedProperties();
        }

        private void CreateCardAsset()
        {
            if (cardDataAsset.SpritePool.Count == 0)
            {
                Debug.LogWarning("No data selected!");
                return;
            }

            if (!Directory.Exists(_folderPath))
            {
                Directory.CreateDirectory(_folderPath);
                AssetDatabase.Refresh();
            }

            var cardNamePool = new ParserCsv(cardDataAsset.NamePool).GetCardNames();

            var createdCount = 0;

            for (var i = 0; i < cardDataAsset.SpritePool.Count; i++)
            {
                var cardData = CreateInstance<CardData>();
                cardData.CardName = cardNamePool[i].cardName;
                cardData.CardDescription = cardNamePool[i].cardDescription;
                cardData.Sprite = cardDataAsset.SpritePool[i];
                cardData.Rare = GetCardRare();
                cardData.ItemID = createdCount;
                var assetPath = Path.Combine(_folderPath, $"{createdCount}.asset");
                AssetDatabase.CreateAsset(cardData, assetPath);
                createdCount++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private CardRare GetCardRare()
        {
            var procent = (Random.value + Random.value) / 2;

            return procent switch
            {
                >= 0.95f => CardRare.Legendary,
                >= 0.8f => CardRare.Epic,
                >= 0.6f => CardRare.Rare,
                >= 0.4f => CardRare.Normal,
                >= 0.3f => CardRare.Rare,
                >= 0.2f => CardRare.Epic,
                < 0.05f => CardRare.Legendary,
                _ => CardRare.Normal
            };
        }
    }
}