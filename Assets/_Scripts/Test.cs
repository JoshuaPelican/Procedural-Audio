using UnityEngine;
using JPUtils.Audio;

namespace JPUtils.Audio
{
    /// <summary>
    /// Example manager to demonstrate ProceduralAudioPlayer usage
    /// </summary>
    public class Test : MonoBehaviour
    {
        private ProceduralAudioSource audioPlayer;

        void Start()
        {
            // Create a procedural audio player at runtime
            audioPlayer = ProceduralAudioSource.Create("MyProceduralPlayer");

            // Optional: Parent it to this manager
            audioPlayer.transform.SetParent(transform);

            // The player automatically starts playing upon creation
        }
    }
}