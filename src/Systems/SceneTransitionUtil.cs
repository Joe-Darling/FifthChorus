using System.Collections;
using UnityEngine;
using static GameManager;

namespace FifthChorus.Systems
{
    internal static class SceneTransitionUtil
    {
        public static IEnumerator DoTransition(string scene, string gate)
        {
            // Fade
            ScreenFaderUtils.Fade(ScreenFaderUtils.GetColour(), Color.black, 1f);
            yield return new WaitForSeconds(2f);

            // Fade down all scene audio
            foreach (var src in Object.FindObjectsByType<AudioSourceFadeControl>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                src.FadeDown();

            // Begin scene transition
            GameManager.instance.BeginSceneTransition(new SceneLoadInfo
            {
                SceneName = scene,
                EntryGateName = gate,
                Visualization = SceneLoadVisualizations.Default,
                PreventCameraFadeOut = true
            });
        }
    }
}
