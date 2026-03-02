using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Other
{
    
    public struct Utils
    {
        //DEBUG
        public const string DEBUG_PASSWORD = "The new password is : ";

        //ERROR
        public const string ERR_PASSWORD_INCOMPLETE = "The password isn't complete. Try to add a capital letter, a lower letter, or a special character.";
        public const string ERR_PASSWORD_CONFIRM = "The password doesn't match with the Confirm Password section.";
        public const string ERR_CONNEXION = "The Username or the password isn't correct.";
        public const string ERR_INSTANCE = "Instance already exists.Destroying the current instance.";
        public const string ERR_CHECKPOINTS = "Respawn called but no checkpoints available.";
        public const string ERR_GAMEMANAGER = "LEVEL INSTANCE INVALID! CAN'T PAUSE";
        public const string ERR_CURRENTLEVEL = "CurrentLevel is not set before saving.";

        //PATH
        public const string DATA_PATH = "/Data/Data.json";
        public const string USERNAME_PATH = "/Data/Username.json";
        public const string SCENE_GAME = "TitleCard";

        //TAG
        public const string PLAYER_TAG = "Player";
        public const string CHECKPOINT_TAG = "Checkpoint";

        //PREFAB NAMES
        public const string PC_HUD = "PC HUD(Clone)";
        public const string MOBILE_HUD = "MobileHUD(Clone)";
        public const string LEVEL_ONE_NAME = "LVL1_PROTO(Clone)";
        public const string LEVEL_TWO_NAME = "LVL2_PROTO(Clone)";

        //KEY
        public const string DATAMANAGER_KEY = "DataManager";

        //MATERIAL - PROPERTIES
        public const string CUTOFF_PROPERTY = "_CutOff";

        //FMOD - PATH
        public const string BUS_MATER_PATH = "bus:/";
        public const string BUS_SFX_PATH = "bus:/SFX";
        public const string VCA_MUSIC_PATH = "vca:/Music";
        public const string VCA_SFX_PATH = "vca:/SFX";
        public const string GLOBAL_PARAM_MUSIC_VOLUME = "MUSIC Volume";
        public const string GLOBAL_PARAM_SFX_VOLUME = "SFX Volume";

        //HEADER
        public const string HEADER_BUTTON = "Buttons";
        public const string HEADER_PHYSICS = "Physics";
        public const string HEADER_COLLISIONS = "Collisions";
        public const string HEADER_GLOBAL = "Global";
        public const string HEADER_CHARGE = "Charge";
        public const string HEADER_JUMP = "Jump";
        public const string HEADER_GROUNDSMASH = "GroundSmash";
        public const string HEADER_REFERENCES = "GroundSmash";
        public const string HEADER_TARGET = "Target";
        public const string HEADER_MODULE = "Module";
        public const string HEADER_DEPTH = "Depth";
        public const string HEADER_EFFECTS = "Effects";
        public const string HEADER_SFX = "SFX";
        public const string HEADER_JUICINESS = "Juiciness";


    }
}