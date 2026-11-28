using System.Globalization;
using Scriptables;
using TMPro;
using UnityEngine;

public class PlayerInformationPanel : MonoBehaviour
{

    [SerializeField] private GameObject playerInformationHeader;

    [SerializeField] private GameObject playerPropertyPanel;

    [SerializeField] private GameObject playerPropertyPrefab;

    [SerializeField] private RoomWindow roomWindow;

    private ItemData previousPlayer;
    private ItemData currentPlayer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        roomWindow = FindObjectsByType<RoomWindow>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID)[0];
    }

    // Update is called once per frame
    void Update() {

        currentPlayer = roomWindow.currentItem;

        if (previousPlayer != currentPlayer) {

            for (int i = playerPropertyPanel.transform.childCount -1; i >= 0; --i) {
                var child = playerPropertyPanel.transform.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }

            previousPlayer = currentPlayer;

            playerInformationHeader.GetComponentInChildren<TextMeshProUGUI>().text = currentPlayer.displayName;

            for (int i = 0; i < currentPlayer.propertyStore.properties.Count; ++i) {
                var propertyObject = Instantiate(playerPropertyPrefab, playerPropertyPanel.transform);
                propertyObject.name = currentPlayer.propertyStore.properties[i].name;
                var header = GameObject
                    .Find($"Canvas/PlayerInformationPanel/PlayerProperties/{propertyObject.name}/Property Name")
                    .GetComponent<TextMeshProUGUI>();
                var value = GameObject
                    .Find($"Canvas/PlayerInformationPanel/PlayerProperties/{propertyObject.name}/Property Value")
                    .GetComponent<TextMeshProUGUI>();
                header.text = currentPlayer.propertyStore.properties[i].name;
                switch (currentPlayer.propertyStore.properties[i].propertyType) {
                    case PropertyType.Bool:
                        value.text = currentPlayer.propertyStore.propertyValues[i].BoolValue.ToString();
                        break;
                    case PropertyType.Number:
                        value.text = currentPlayer.propertyStore.propertyValues[i].NumberValue.ToString(CultureInfo.CurrentCulture);
                        break;
                    case PropertyType.String:
                        value.text = currentPlayer.propertyStore.properties[i].validStrings[(int)currentPlayer.propertyStore.propertyValues[i].NumberValue];
                        break;
                }
            }
        }
    }




}
