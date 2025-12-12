using UnityEngine;
using UnityEngine.UI;
using TMPro;


namespace Sample
{
    public class UIManager : Singleton<UIManager>
    {
        // -------------------------------------------------------------------------
        // Public Properties:
        // ------------------
        //   ButtonReset
        //   ControllerValueText
        //   Player
        // -------------------------------------------------------------------------

        #region .  Public Properties  .

        public Button     ButtonReset;
        public TMP_Text   ControllerValueText;
        public GameObject Player;

        #endregion


        // -------------------------------------------------------------------------
        // Public Methods:
        // ---------------
        //   Reset()
        //   UpdateControllerValueText()
        // -------------------------------------------------------------------------

        #region .  Reset()  .
        // -------------------------------------------------------------------------
        //   Method.......:  Reset()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        public void Reset()
        {
            Player.transform.position = new Vector3(0.0f, 1.0f, 0.0f);
            Player.transform.rotation = Quaternion.identity;
            Player.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;

        }   // Reset()
        #endregion


        #region .  UpdateControllerValueText()  .
        // -------------------------------------------------------------------------
        //   Method.......:  UpdateControllerValueText()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        public void UpdateControllerValueText(string text)
        {
            this.ControllerValueText.text = text;

        }   // UpdateValueText()
        #endregion


    }   // class UI

}   // namespace Sample
