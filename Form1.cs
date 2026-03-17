using System;
using System.Windows.Forms;
using NAudio.Wave; //This an Audio Toolkit

namespace Music_Player
{
    public partial class Form1 : Form
    {
        //Wave Out Device Code
        IWavePlayer waveOutDevice;
        AudioFileReader audioFileReader;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddSongs_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true; //Picking multiple songs at once
            openFileDialog.Filter = "Music Files|*.mp3;*.wav;*.m4a|All Files|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                //This will make me clear the list if I want or add more
                foreach (string file in openFileDialog.FileNames)
                {
                    listSongs.Items.Add(file); //Adds the song path to your ListBox
                }
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (waveOutDevice != null)
            {
                if (waveOutDevice.PlaybackState == PlaybackState.Playing)
                {
                    waveOutDevice.Pause();
                }
                else
                {
                    waveOutDevice.Play(); //Play resumes if it was paused
                }

            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            waveOutDevice?.Stop();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            //making sure that music is selected
            if (listSongs.SelectedIndex != -1)
            {
                string selectedFile = listSongs.SelectedItem.ToString();

                //Stopping and cleaning old songs
                if (waveOutDevice != null)
                {
                    waveOutDevice.Stop();
                    waveOutDevice.Dispose();
                }
                if (audioFileReader != null)
                {
                    audioFileReader.Dispose();
                }

                try
                {
                    // Player and File reader
                    waveOutDevice = new WaveOut();
                    audioFileReader = new AudioFileReader(selectedFile);

                    //Playing the song
                    waveOutDevice.Init(audioFileReader);
                    waveOutDevice.Play();

                    lblNowPlaying.Text = "Now Playing: " + System.IO.Path.GetFileName(selectedFile);
                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show("Error playing file: " + ex.Message);
                    }
                }
            }
        }
    }
}