using UnityEngine;

namespace HelloKingmaker
{
    public class HelloMessage : MonoBehaviour
    {
        const float BOX_WIDTH = 800f;
        private float hideAt;
        public void Show()
        {
            hideAt = Time.realtimeSinceStartup + 5f;
        }

        private void OnGUI()
        {
            if (Time.realtimeSinceStartup >= hideAt) return;
            
            Rect messageBox = new Rect(
                (Screen.width - BOX_WIDTH) / 2f,     // pos x
                100f,                               // pos y
                BOX_WIDTH,                           // width x
                50f                                 // height y
                ); 

            string msg = "Hello World from the Stolen Lands!";

            GUI.Box(messageBox, msg);
        }
    }
}