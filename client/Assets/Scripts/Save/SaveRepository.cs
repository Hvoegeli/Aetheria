using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aetheria.Save
{
    /// <summary>
    /// Public API skeleton per TASK-0003. SQLite-net wiring lands when TASK-0003
    /// is taken; for now methods throw NotImplementedException to make incomplete
    /// callers obvious during the smoke-test phase. Per CLAUDE.md, all save
    /// mutations must route through this class — no feature code writes to
    /// SQLite (or PlayerPrefs) directly.
    /// </summary>
    public class SaveRepository
    {
        private static SaveRepository _instance;
        public static SaveRepository Instance => _instance ??= new SaveRepository();

        private SaveRepository() { }

        public GameState Load() => throw new NotImplementedException("TASK-0003: wire SQLite-net.");
        public void Save(GameState state) => throw new NotImplementedException("TASK-0003: wire SQLite-net.");
        public void StampDeath(string companionId) => throw new NotImplementedException("TASK-0003: companion permadeath stamping.");
    }

    public class GameState
    {
        public string PlayerId;
        public Dictionary<string, object> Scratch = new();
    }
}
