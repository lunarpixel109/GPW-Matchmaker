using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CursorManager : MonoBehaviour {

    public static CursorManager Instance { get; private set; }

    public Texture2D normalCursor;

    public Texture2D hoverCursor;

    public Texture2D grabCursor;

    public bool hasGrabbedPlayer = false;



    public void SetNormalCursor() {
        Cursor.SetCursor(normalCursor, Vector2.zero, CursorMode.Auto);
    }

    public void SetHoverCursor() {
        Cursor.SetCursor(hoverCursor, Vector2.zero, CursorMode.Auto);
    }

    public void SetGrabCursor() {
        Cursor.SetCursor(grabCursor, Vector2.zero, CursorMode.Auto);
    }


    void Awake() {
        if (Instance) {
            Destroy(this.gameObject);
            return;
        }

        SetNormalCursor();

        Instance = this;
        DontDestroyOnLoad(this.gameObject);


    }




    void Update() {

        if (DragManager.Instance.isDragging) {
            SetGrabCursor();
            return;
        }

        if (!DragManager.Instance.isDragging && DragManager.Instance.room.isHovering) {
            SetHoverCursor();
        }

        if (!DragManager.Instance.isDragging && !DragManager.Instance.room.isHovering) {
            SetNormalCursor();
        }
    }
}
