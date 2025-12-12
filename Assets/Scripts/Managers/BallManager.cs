using UnityEngine;


namespace Sample
{
    public class BallManager : Singleton<BallManager>
    {
        // -------------------------------------------------------------------------
        // Public Properties:
        // ------------------
        //   Balls
        //   Ball_1
        //   Ball_2
        //   Ball_3
        //   Ball_4
        //   Ball_5
        //   Ball_6
        //   // Ball_7
        //   // Ball_8
        //   // Ball_9
        //   // Ball_10
        //   // Ball_11
        //   // Ball_21
        //   // Ball_31
        //   // Ball_41
        //   // Ball_15
        // -------------------------------------------------------------------------

        #region .  Public Properties  .

        public GameObject Balls;

        public Ball Ball_1;
        public Ball Ball_2;
        public Ball Ball_3;
        public Ball Ball_4;
        public Ball Ball_5;
        public Ball Ball_6;
        //public Ball Ball_7;
        //public Ball Ball_8;
        //public Ball Ball_9;
        //public Ball Ball_10;
        //public Ball Ball_11;
        //public Ball Ball_12;
        //public Ball Ball_13;
        //public Ball Ball_14;
        //public Ball Ball_15;

        #endregion


        // -------------------------------------------------------------------------
        // Private Properties:
        // -------------------
        //   _ballStartPosition_1
        //   _ballStartPosition_2
        //   _ballStartPosition_3
        //   _ballStartPosition_4
        //   _ballStartPosition_5
        //   _ballStartPosition_6
        //   // _ballStartPosition_7
        //   // _ballStartPosition_8
        //   // _ballStartPosition_9
        //   // _ballStartPosition_10
        //   // _ballStartPosition_11
        //   // _ballStartPosition_12
        //   // _ballStartPosition_13
        //   // _ballStartPosition_14
        //   // _ballStartPosition_15
        // -------------------------------------------------------------------------

        #region .  Private Properties  .

        [SerializeField] private Vector3 _balls = new Vector3(-6.97f, 0.0f, 9.85f);

        [SerializeField] private Vector3 _ballStartPosition_1  = new Vector3(8.24f,     0.5f, -8.948873f);

        [SerializeField] private Vector3 _ballStartPosition_2  = new Vector3(7.373873f, 0.5f, -9.448697f);
        [SerializeField] private Vector3 _ballStartPosition_3  = new Vector3(8.24f,     0.5f, -9.955828f);

        [SerializeField] private Vector3 _ballStartPosition_4  = new Vector3(6.463378f, 0.5f, -9.948691f);
        [SerializeField] private Vector3 _ballStartPosition_5  = new Vector3(7.346759f, 0.5f, -10.45447f);
        [SerializeField] private Vector3 _ballStartPosition_6  = new Vector3(8.24f,     0.5f, -10.98830f);

        //[SerializeField] private Vector3 _ballStartPosition_7  = new Vector3(0.0f, 1.0f, 0.0f);
        //[SerializeField] private Vector3 _ballStartPosition_8  = new Vector3(0.0f, 1.0f, 0.0f);
        //[SerializeField] private Vector3 _ballStartPosition_9  = new Vector3(0.0f, 1.0f, 0.0f);
        //[SerializeField] private Vector3 _ballStartPosition_10 = new Vector3(0.0f, 1.0f, 0.0f);

        //[SerializeField] private Vector3 _ballStartPosition_11 = new Vector3(0.0f, 1.0f, 0.0f);
        //[SerializeField] private Vector3 _ballStartPosition_12 = new Vector3(0.0f, 1.0f, 0.0f);
        //[SerializeField] private Vector3 _ballStartPosition_13 = new Vector3(0.0f, 1.0f, 0.0f);
        //[SerializeField] private Vector3 _ballStartPosition_14 = new Vector3(0.0f, 1.0f, 0.0f);
        //[SerializeField] private Vector3 _ballStartPosition_15 = new Vector3(0.0f, 1.0f, 0.0f);

        private readonly int _selectedBall;

        #endregion


        // -------------------------------------------------------------------------
        // Public Methods:
        // ---------------
        //   RackBalls()
        // -------------------------------------------------------------------------


        #region .  RackBalls()  .
        public void RackBalls()
        {
            this.Balls.transform.position = this._balls;

            this.Ball_1.transform.position = this._ballStartPosition_1;
            this.Ball_2.transform.position = this._ballStartPosition_2;
            this.Ball_3.transform.position = this._ballStartPosition_3;
            this.Ball_4.transform.position = this._ballStartPosition_4;
            this.Ball_5.transform.position = this._ballStartPosition_5;
            this.Ball_6.transform.position = this._ballStartPosition_6;

            //this.Ball_7 .transform.position = this._ballStartPosition_7;
            //this.Ball_8 .transform.position = this._ballStartPosition_8;
            //this.Ball_9 .transform.position = this._ballStartPosition_9;
            //this.Ball_10.transform.position = this._ballStartPosition_10;
            //this.Ball_11.transform.position = this._ballStartPosition_11;
            //this.Ball_12.transform.position = this._ballStartPosition_12;
            //this.Ball_13.transform.position = this._ballStartPosition_13;
            //this.Ball_14.transform.position = this._ballStartPosition_14;
            //this.Ball_15.transform.position = this._ballStartPosition_15;

        }   // RackBalls()
        #endregion


        // -------------------------------------------------------------------------
        // Private Methods:
        // ----------------
        //   Awake()
        //   Start()
        //   Update()
        // -------------------------------------------------------------------------

        #region .  Awake()  .
        private void Awake()
        {
        }   // Awake()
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
            //this.RackBalls();

        }   // Start()
        #endregion


        #region .  Update()  .
        // -------------------------------------------------------------------------
        //   Method.......:  Update()
        //   Description..:  
        //   Parameters...:  None
        //   Returns......:  Nothing
        // -------------------------------------------------------------------------
        private void Update()
        {
        }   // Update()
        #endregion


    }   // class BallManager

}   // namespace Sample
