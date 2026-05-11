using UnityEngine;
using UnityEngine.SceneManagement;
using Aetheria.Save;

namespace Aetheria.World
{
    /// <summary>
    /// Handles scene transitions for entering / exiting buildings.
    /// Records the player's last village-scene position before entering an
    /// interior so the exit door can put them back where they were. Tracks
    /// the current scene name in <see cref="GameState.CurrentSceneName"/> so
    /// reload restores the right scene.
    /// </summary>
    public static class SceneTransition
    {
        public const string VillageSceneName = "SmokeTest";

        public static void EnterInterior(string interiorSceneName, Vector3 currentPlayerPos)
        {
            GameState state = SaveRepository.Instance.Load();
            state.LastVillagePosition = new Vector2(currentPlayerPos.x, currentPlayerPos.y);
            state.CurrentSceneName = interiorSceneName;
            SaveRepository.Instance.Save(state);

            SceneManager.LoadScene(interiorSceneName);
        }

        public static void ExitToVillage()
        {
            GameState state = SaveRepository.Instance.Load();
            state.CurrentSceneName = VillageSceneName;
            SaveRepository.Instance.Save(state);

            SceneManager.LoadScene(VillageSceneName);
        }
    }
}
