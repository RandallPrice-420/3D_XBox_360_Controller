using UnityEngine;


namespace Sample
{
    public class PlayerController : Singleton<PlayerController>
    {
        // -------------------------------------------------------------------------
        // Public Properties:
        // ------------------
        //   SelectedBall
        //   Speed
        //   TurnSpeed
        // -------------------------------------------------------------------------

        #region .  Public Properties  .

        public GameObject SelectedBall;
        public float      Speed     = 100.0f;       //18.0f;
        public float      TurnSpeed =  60.0f;

        #endregion


        // -------------------------------------------------------------------------
        // Private Properties:
        // -------------------
        //   _playerRigidbody
        //   _selectedBallRigidbody
        // -------------------------------------------------------------------------

        #region .  Private Properties  .

        private Rigidbody _playerRigidbody;
        private readonly Rigidbody _selectedBallRigidbody;

        #endregion


        // -------------------------------------------------------------------------
        // Private Methods:
        // ----------------
        //   FixedUpdate()
        //   OnCollisionEnter()
        //   Start()
        //   TestXBox360Controller()
        //   UpdateText()
        // -------------------------------------------------------------------------

        #region .  FixedUpdate()  .
        // -------------------------------------------------------------------------
        //   Method.......:  FixedUpdate()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        private void FixedUpdate()
        {
            float hAxis   = Input.GetAxis("Horizontal");
            float vAxis   = Input.GetAxis("Vertical");
            float rStickX = Input.GetAxis("X360_RStickX");

            if (this.SelectedBall != null)
            {
                //Vector3 movement = this.transform.TransformDirection(new Vector3(hAxis, 0, vAxis) * this.Speed * Time.deltaTime);
                //Vector3 movement = this.SelectedBall.transform.TransformDirection(this.Speed * Time.deltaTime * new Vector3(hAxis, 0, vAxis));

                //this._playerRigidbody.velocity = new Vector3(hAxis * this.Speed, 0, vAxis * this.Speed);
                this.SelectedBall.GetComponent<Rigidbody>().velocity = new Vector3(hAxis * this.Speed, 0, vAxis * this.Speed);

                if (vAxis != 0 || hAxis != 0)
                {
                    //Quaternion rotation = Quaternion.Euler(this.TurnSpeed * Time.deltaTime * new Vector3(0, rStickX, 0));
                    //this.transform.Rotate(new Vector3(0, rStickX, 0) * this.TurnSpeed * Time.deltaTime);
                    this.SelectedBall.transform.Rotate(this.TurnSpeed * Time.deltaTime * new Vector3(0, rStickX, 0));
                }
            }

            this.TestXBox360Controller();

        }   // FixcedUpdate()
        #endregion


        #region .  OnCollisionEnter()  .
        // -------------------------------------------------------------------------
        //   Method.......:  OnCollisionEnter()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.tag.StartsWith("Border"))
            {
                UpdateText($"Hit {collision.gameObject.name}");
            }

        }   // OnCollisionEnter()
        #endregion


        #region .  Start()  .
        // -------------------------------------------------------------------------
        //   Method.......:  Start()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        private void Start()
        {
            this._playerRigidbody = GetComponent<Rigidbody>();
            UpdateText("");

        }   // Start()
        #endregion


        #region .  TestXBox360Controller()  .
        // -------------------------------------------------------------------------
        //   Method.......:  TestXBox360Controller()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        private void TestXBox360Controller()
        {
            float hAxis   = Input.GetAxis("Horizontal");
            float vAxis   = Input.GetAxis("Vertical");
            float rStickX = Input.GetAxis("X360_RStickX");
            float rStickY = Input.GetAxis("X360_RStickY");
            float dPadX   = Input.GetAxis("X360_DPadX");
            float dPadY   = Input.GetAxis("X360_DPadY");
            float trigger = Input.GetAxis("X360_Triggers");

            if (hAxis != 0)
            {
                UpdateText($"Horizontal value:  {hAxis}");
            }

            if (vAxis != 0)
            {
                UpdateText($"Vertical value:  {vAxis}");
            }

            if (rStickX != 0)
            {
                UpdateText($"Horizontal rotation value:  {rStickX}");
            }

            if (rStickY != 0)
            {
                UpdateText($"Vertical rotation value:  {rStickY}");
            }

            if (dPadX != 0)
            {
                UpdateText($"DPad Horizontal value:  {dPadX}");
            }

            if (dPadY != 0)
            {
                UpdateText($"DPad Vertical value:  {dPadY}");
            }

            if (trigger != 0)
            {
                UpdateText($"Trigger value:  {trigger}");
            }

            if (Input.GetButtonDown("X360_LBumper"))
            {
                UpdateText("Left Bumper");
            }

            if (Input.GetButtonDown("X360_RBumper"))
            {
                UpdateText("Right Bumper");
            }

            if (Input.GetButtonDown("X360_A"))
            {
                UpdateText("A Button");
            }

            if (Input.GetButtonDown("X360_B"))
            {
                UpdateText("B Button");
            }

            if (Input.GetButtonDown("X360_X"))
            {
                UpdateText("X Button");
            }

            if (Input.GetButtonDown("X360_Y"))
            {
                UpdateText("Y Button");
            }

            if (Input.GetButtonDown("X360_Back"))
            {
                UpdateText("Back Button");
            }

            if (Input.GetButtonDown("X360_Start"))
            {
                UpdateText("Start Button");
            }

            if (Input.GetButtonDown("X360_LStickClick"))
            {
                UpdateText("Left Stick clicked");
            }

            if (Input.GetButtonDown("X360_RStickClick"))
            {
                UpdateText("Right Stick clicked");
            }

        }   // TestXBox360Controller()
        #endregion


        #region .  UpdateText()  .
        // -------------------------------------------------------------------------
        //   Method.......:  UpdateText()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        private void UpdateText(string text)
        {
            UpdateText(text);

        }   // UpdateText()
        #endregion


    }   // class PlayerController

}   // namespace Sample
