using System;
using UnityEngine;

namespace JPUtils.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class ProceduralAudioSource : MonoBehaviour
    {
        // Audio generation parameters
        private float sampleRate;
        private float frequency = 440f; // A4 note

        // Add these fields for truly independent channels
        private float leftPhase = 0f;
        private float rightPhase = 0f;

        // Audio source reference
        private AudioSource audioSource;

        // Volume control
        [Range(0f, 1f)]
        public float volume = 0.5f;

        // Add these to the class fields at the top
        [Header("Stereo Settings")]
        [Range(-1f, 1f)]
        public float pan = 0f; // Manual pan control

        [Range(0f, 1f)]
        public float stereoWidth = 1f; // Controls phase offset amount

        /// <summary>
        /// Automatically sets up the audio player when instantiated
        /// </summary>
        private void Awake()
        {
            SetupAudioSource();
            sampleRate = AudioSettings.outputSampleRate;
        }

        private void SetupAudioSource()
        {
            // Get or add AudioSource component
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            // Configure for procedural audio
            audioSource.playOnAwake = false;
            audioSource.clip = null; // No clip needed for procedural audio
            audioSource.loop = true;
            audioSource.volume = volume;

            // Start playing (this enables OnAudioFilterRead)
            audioSource.Play();
        }

        private void OnAudioFilterRead(float[] data, int channels)
        {
            GenerateAudioData(data, channels);
        }

        private void GenerateAudioData(float[] data, int channels)
        {
            // Process each sample frame
            for (int i = 0; i < data.Length; i += channels)
            {
                // Generate stereo samples (left and right can be different)
                GenerateStereoSample(out float leftSample, out float rightSample);

                // Handle different channel configurations
                if (channels == 1)
                {
                    // Mono: mix both channels together
                    data[i] = (leftSample + rightSample) * 0.5f;
                }
                else if (channels == 2)
                {
                    // Stereo: independent left and right
                    data[i] = leftSample;       // Left channel
                    data[i + 1] = rightSample;  // Right channel
                }
                else
                {
                    // Multi-channel (5.1, 7.1, etc.): distribute samples
                    // This is a simplified approach - proper surround sound would be more complex
                    for (int channel = 0; channel < channels; channel++)
                    {
                        // Alternate or mix samples across channels
                        data[i + channel] = (channel % 2 == 0) ? leftSample : rightSample;
                    }
                }
            }
        }

        private void GenerateStereoSample(out float leftSample, out float rightSample)
        {
            // Independent frequency control for each channel
            float leftFrequency = frequency * Mathf.Pow(2f, -0.01f); // Slightly flat
            float rightFrequency = frequency * Mathf.Pow(2f, 0.01f);  // Slightly sharp

            // Calculate increments
            float leftIncrement = leftFrequency * 2f * Mathf.PI / sampleRate;
            float rightIncrement = rightFrequency * 2f * Mathf.PI / sampleRate;

            // Generate base waveforms
            float leftWave = Mathf.Sin(leftPhase);
            float rightWave = Mathf.Sin(rightPhase);

            // Apply stereo width control
            // Width = 0: mono (both channels identical)
            // Width = 1: full stereo separation
            float monoSignal = (leftWave + rightWave) * 0.5f;
            float leftDiff = leftWave - monoSignal;
            float rightDiff = rightWave - monoSignal;

            leftSample = (monoSignal + leftDiff * stereoWidth) * volume;
            rightSample = (monoSignal + rightDiff * stereoWidth) * volume;

            // Apply panning (equal-power panning law)
            float panAngle = (pan + 1f) * Mathf.PI * 0.25f; // Convert -1..1 to 0..pi/2
            float leftPanGain = Mathf.Cos(panAngle);
            float rightPanGain = Mathf.Sin(panAngle);

            leftSample *= leftPanGain;
            rightSample *= rightPanGain;

            // Advance phases independently
            leftPhase += leftIncrement;
            rightPhase += rightIncrement;

            // Wrap phases
            if (leftPhase > 2f * Mathf.PI) leftPhase -= 2f * Mathf.PI;
            if (rightPhase > 2f * Mathf.PI) rightPhase -= 2f * Mathf.PI;
        }


        public static ProceduralAudioSource Create(string name = "ProceduralAudioPlayer")
        {
            GameObject go = new GameObject(name);
            return go.AddComponent<ProceduralAudioSource>();
        }
    }
}