using UnityEngine;


namespace Sample
{
    public class ClickObjectName : MonoBehaviour
    {
        // -------------------------------------------------------------------------
        // Private Methods:
        // ----------------
        //   Update()
        // -------------------------------------------------------------------------

        #region .  Update()  .
        // -------------------------------------------------------------------------
        //   Method.......:  Update()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        private void Update()
        {
            if (Input.GetMouseButtonDown(0)) // 0 is the left mouse button
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    GameObject clickedObject = hit.collider.gameObject;
                    string clickedObjectName = clickedObject.name;
                    print($"Clicked on: {clickedObjectName}");

                    if (clickedObjectName.StartsWith("Ball"))
                    {
                        // Assuming you have a method to handle the selection of the ball
                        // For example, you might want to set it as the selected ball in your game logic
                        PlayerController.Instance.SelectedBall = clickedObject;
                    }
                }
            }

        }   // Update()
        #endregion


    }   //class ClickObjectName

}   // namespace Sample