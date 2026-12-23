using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio.Sfx;
using RPGFramework.Hashing;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;

namespace RPGFramework.Audio.Sfx_Sample
{
    public sealed class SfxSample : MonoBehaviour
    {
        // Sounds are named, and the name is hashed so that reordering the provider's list cannot
        // repoint a caller. Each name is the SFX asset's own.
        private const string LOOPING_SOUND = "Sfx_00";
        private const string ONE_SHOT      = "Sfx_01";
        private const string AMBIENCE      = "Rain";

        [SerializeField]
        private SfxAssetProvider m_SfxAssetProvider;
        [SerializeField]
        private AudioMixerGroup[] m_SfxMixerGroups;
        [SerializeField]
        private PanelRenderer m_PanelRenderer;

        private ISfxPlayer m_SfxPlayer;

        private Button m_PlaySfx1Button;
        private Button m_StopSfx1Button;
        private Button m_PlaySfx0ButtonWithLoopAndEvent;
        private Button m_PlayAmbienceButton;
        private Button m_StopAllSfxButton;
        private Slider m_SfxVolumeSlider;

        private ISfxReference m_SfxReference0;

        private int m_UIVersion;

        private void Start()
        {
            m_SfxPlayer = new UnitySfxPlayer();
            m_SfxPlayer.SetSfxAssetProvider(m_SfxAssetProvider);
            m_SfxPlayer.SetStemMixerGroups(m_SfxMixerGroups);

            m_PanelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDestroy()
        {
            m_PanelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        // Unity has built the UI, which it may not have by Start. It calls again with the same version when the UI is
        // switched back on, its buttons already hooked up.
        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (version == m_UIVersion)
            {
                return;
            }

            m_UIVersion = version;

            m_PlaySfx1Button                 = root.Q<Button>("PlaySfx1Button");
            m_StopSfx1Button                 = root.Q<Button>("StopSfx1Button");
            m_PlaySfx0ButtonWithLoopAndEvent = root.Q<Button>("PlaySfx0ButtonWithLoopAndEvent");
            m_PlayAmbienceButton             = root.Q<Button>("PlayAmbienceButton");
            m_StopAllSfxButton               = root.Q<Button>("StopAllSfxButton");
            m_SfxVolumeSlider                = root.Q<Slider>("SfxVolumeSlider");

            m_SfxVolumeSlider.SetValueWithoutNotify(m_SfxPlayer.GetVolume());

            m_PlaySfx1Button.clicked                 += OnPlaySfx1Button;
            m_StopSfx1Button.clicked                 += OnStopSfx1Button;
            m_PlaySfx0ButtonWithLoopAndEvent.clicked += OnPlaySfx0ButtonWithLoopAndEvent;
            m_PlayAmbienceButton.clicked             += OnPlayAmbienceButton;
            m_StopAllSfxButton.clicked               += OnStopAllSfxButton;

            m_SfxVolumeSlider.RegisterValueChangedCallback(OnVolumeSliderValueChanged);
        }

        private static void SfxReferenceOnEvent(string eventName, ISfxReference sfxRef)
        {
            Debug.Log($"{eventName} event triggered");
        }

        private void OnPlaySfx1Button()
        {
            // async void is bad, but button callbacks have to be void
            // We don't want to await so we call fire and forget to ensure any exceptions get captured
            Run().FireAndForget();

            async Task Run()
            {
                // trigger a sound
                m_SfxReference0 = await m_SfxPlayer.PlayAsync(Fnv1a64.Hash(ONE_SHOT));
            }
        }

        private void OnStopSfx1Button()
        {
            // stop a sound
            m_SfxPlayer.Stop(m_SfxReference0);
        }

        private void OnPlaySfx0ButtonWithLoopAndEvent()
        {
            Run().FireAndForget();

            async Task Run()
            {
                // trigger a sound
                ISfxReference sfxReference = await m_SfxPlayer.PlayAsync(Fnv1a64.Hash(LOOPING_SOUND));

                // see when each event will be triggered in seconds
                IReadOnlyList<ISfxEventData> events = sfxReference.Events;

                for (int i = 0; i < events.Count; i++)
                {
                    ISfxEventData sfxEventData = events[i];

                    Debug.Log($"{sfxEventData.EventName} {sfxEventData.EventTriggerTime}");
                }

                sfxReference.OnEvent += SfxReferenceOnEvent;
            }
        }

        private void OnPlayAmbienceButton()
        {
            Run().FireAndForget();

            async Task Run()
            {
                // trigger ambience
                ISfxReference sfxReference = m_SfxReference0 = await m_SfxPlayer.PlayAsync(Fnv1a64.Hash(AMBIENCE));

                sfxReference.OnEvent += SfxReferenceOnEvent;
            }
        }

        private void OnStopAllSfxButton()
        {
            m_SfxPlayer.StopAll();
        }

        private void OnVolumeSliderValueChanged(ChangeEvent<float> value)
        {
            m_SfxPlayer.SetVolume(value.newValue);
        }
    }
}
