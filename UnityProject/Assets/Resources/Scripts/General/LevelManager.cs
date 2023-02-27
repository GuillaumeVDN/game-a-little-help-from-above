using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

public class LevelManager : MonoBehaviour {
    public enum LevelSeriesType {
        Menu,
        Tutorial,
        Grasslands,
        Castle,
        Jungle,
        Sky
    }

    private Dictionary<LevelSeriesType, LevelSeries> _levelSeries = new();
    private LevelSeriesType _currentSeries = LevelSeriesType.Menu; // current level series
    private List<LevelSeriesType> _seriesDone = new(); // which series have been completed

    void Start() {
        DontDestroyOnLoad(gameObject);
        
        _seriesDone.Add(LevelSeriesType.Menu);
        
        //create LevelSeries objects
        CreateLevelSeries();
    }

    public void MoveToNextLevel() {
        // if end of series
        if (_levelSeries[_currentSeries].OnLastLevel()) {
            
            // add series to done series if not already there
            if(!_seriesDone.Contains(_currentSeries))
                _seriesDone.Add(_currentSeries);
            
            //change current series to Menu
            _currentSeries = LevelSeriesType.Menu;
        } else { // if not end of series
            _levelSeries[_currentSeries].MoveToNextLevel();
        }
        
        // load level
        SteamVR_LoadLevel.Begin(_levelSeries[_currentSeries].GetCurrentLevel());
    }

    public void BeginSeries(LevelSeriesType series, bool startOver = true) {
        _currentSeries = series;
        
        // set level depending on startOver (player choice)
        if (startOver) {
            _levelSeries[_currentSeries].ResetCurrentLevel();
        } else {
            _levelSeries[_currentSeries].SetCurrentLevelToMax();
        }
        
        // load level
        SteamVR_LoadLevel.Begin(_levelSeries[_currentSeries].GetCurrentLevel());
    }

    private void CreateLevelSeries() {
        // menu
        LevelSeries menu = new();
        menu.AddLevel("Menu");
        _levelSeries.Add(LevelSeriesType.Menu, menu);
        
        // tutorial
        LevelSeries tutorial = new();
        tutorial.AddLevel("Tutorial");
        _levelSeries.Add(LevelSeriesType.Tutorial, tutorial);
        
        // grass levels
        LevelSeries grassLevels = new();
        grassLevels.AddLevel("LevelGrass1");
        grassLevels.AddLevel("LevelGrass2");
        grassLevels.AddLevel("LevelGrass3");
        grassLevels.AddLevel("LevelGrass4");
        grassLevels.AddLevel("LevelGrass5");
        _levelSeries.Add(LevelSeriesType.Grasslands, grassLevels);
        
        // sky levels
        LevelSeries skyLevels = new();
        skyLevels.AddLevel("LevelSky1");
        skyLevels.AddLevel("LevelSky2");
        _levelSeries.Add(LevelSeriesType.Sky, skyLevels);
    }
}
