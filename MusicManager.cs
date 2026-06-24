using NAudio.Wave;
using System;
using System.Threading;

/// <summary>
/// MusicManager - plays background music for your game
/// Works with .NET 10.0 using the NAudio library
/// Plays 6 music files one after another in a loop
/// Runs on a separate thread so your game doesn't freeze
/// </summary>
public class MusicManager
{
    // These are your 6 music files - change the file names and paths to match YOUR files
    private string[] musicFiles = new string[]
    {
        "music/abba-dancing-queen-k-gameboy.wav",
        "music/acdc-tnt-gameboy.wav",
        "music/beatles-let-it-be-gameboy.wav",
        "music/britney-spears-toxic-gameboy.wav",
        "music/bruce-springsteen-hungry-heart-gameboy.wav",
        "music/smooth-criminal-1-gameboy.wav"
    };

    private IWavePlayer wavePlayer;
    private AudioFileReader audioFileReader;
    private bool isPlaying = false;
    private int currentTrackIndex = 0;

    /// Starts playing the background music
    /// This runs on a separate thread so it doesn't block your game
   
    public void StartMusic()
    {
        // Only start if not already playing
        if (isPlaying)
            return;

        isPlaying = true;

        // Create a new thread to play music
        // This way your game loop can continue while music plays
        Thread musicThread = new Thread(PlayMusicLoop);
        musicThread.IsBackground = true; // Thread stops when your game closes
        musicThread.Start();
    }

    /// This method runs on the separate thread and plays music in a loop


    private void PlayMusicLoop()
    {
        while (isPlaying)
        {
            try
            {
                // Get the current music file
                string currentFile = musicFiles[currentTrackIndex];

                // Create a new wave player (this plays sound)
                wavePlayer = new WaveOutEvent();

                // Create an audio file reader (this reads the .wav file)
                audioFileReader = new AudioFileReader(currentFile);

                // Connect the reader to the player
                wavePlayer.Init(audioFileReader);

                // Start playing
                wavePlayer.Play();

                // Wait while the song is playing
                while (wavePlayer.PlaybackState == PlaybackState.Playing && isPlaying)
                {
                    Thread.Sleep(100); // Check every 100 milliseconds
                }

                // Clean up after the song finishes
                wavePlayer.Dispose();
                audioFileReader.Dispose();

                // Move to the next song
                currentTrackIndex++;

                // If we've played all 6 songs, go back to the first one (loop)
                if (currentTrackIndex >= musicFiles.Length)
                {
                    currentTrackIndex = 0;
                }
            }
            catch (Exception ex)
            {
                // If there's an error (file not found, etc), print it so you know what went wrong
                Console.WriteLine($"Error playing music: {ex.Message}");
                Console.WriteLine($"Tried to play: {musicFiles[currentTrackIndex]}");
            }
        }
    }


    /// Stops the music
    
    public void StopMusic()
    {
        isPlaying = false;

        if (wavePlayer != null)
        {
            wavePlayer.Stop();
            wavePlayer.Dispose();
        }

        if (audioFileReader != null)
        {
            audioFileReader.Dispose();
        }
    }

 
    /// Pauses the current song
 
    public void PauseMusic()
    {
        if (wavePlayer != null)
        {
            wavePlayer.Pause();
        }
    }

    /// Resumes the current song (if you paused it)
    
    public void ResumeMusic()
    {
        if (wavePlayer != null && wavePlayer.PlaybackState == PlaybackState.Paused)
        {
            wavePlayer.Play();
        }
    }
}