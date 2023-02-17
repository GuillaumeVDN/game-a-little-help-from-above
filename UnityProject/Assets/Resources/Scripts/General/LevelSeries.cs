using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEditor.SearchService;
using UnityEngine;

public class LevelSeries : MonoBehaviour {

    public string SeriesName { get; set; } = "";
    public List<string> Levels { get; } = new();
    public int _maxLevelReached { get; private set; } = 0;
    
    private int _currentLevel = 0;
    
    public void AddLevel(string levelName) {
        Levels.Add(levelName);
    }

    public string GetCurrentLevel() {
        return Levels[_currentLevel];
    }

    public void MoveToNextLevel() {
        _currentLevel += 1;
        UpdateMaxLevelReached();
    }

    public bool OnLastLevel() {
        return _currentLevel == Levels.Count - 1;
    }

    private void UpdateMaxLevelReached() {
        if(_currentLevel > _maxLevelReached)
            _maxLevelReached = _currentLevel;
    }

    public void ResetCurrentLevel() {
        _currentLevel = 0;
    }

    public void SetCurrentLevelToMax() {
        _currentLevel = _maxLevelReached;
    }
}
