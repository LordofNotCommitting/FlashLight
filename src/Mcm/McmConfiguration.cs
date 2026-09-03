using HarmonyLib;
using ModConfigMenu;
using ModConfigMenu.Contracts;
using ModConfigMenu.Objects;
using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using UnityEngine;

namespace FlashLight.Mcm
{
    internal class McmConfiguration : McmConfigurationBase
    {

        public McmConfiguration(ModConfig config) : base (config) { }

        public override void Configure()
        {
            ModConfig defaults = new ModConfig();

            ModConfigMenuAPI.RegisterModConfig("Flashlight", new List<IConfigValue>()
            {
                new ConfigValue("__RestartNote", @"<color=#FF0000>The game must be restarted if any changes are made.</color>" , "Restart"),
                
                CreateEnumDropdown<KeyCode>(nameof(ModConfig.FlashLightKey),
                    "The key to press to toggle Flashlight.",
                    "Toggle Flashlight Key",
                    sort: true
                ),

                CreateConfigProperty(nameof(ModConfig.EnableClickSound),
                    "Enable to hear Click sound when Flashlight Toggles",
                    "Enable Click Sound"
                ),

                CreateConfigProperty(nameof(ModConfig.FlashlightOffByDefault),
                    "Enable it to turn it off by default",
                    "Off by default"
                ),



                CreateConfigProperty(nameof(ModConfig.QuasimorphosisEffect),
                    "Enable Quasimorphosis to effect your flashlight.",
                    "Enable Quasimorphosis Effect",
                    "Quasimorphosis Effect"
                ),


                CreateConfigProperty<float>(
                    nameof(ModConfig.Light_Inner_Angle),
                    "Core bright light angle. Default: " + ModConfig.Light_Inner_Angle_Array[0],
                    "Flashlight Inner Angle",
                    ModConfig.Light_Inner_Angle_Array[1],
                    ModConfig.Light_Inner_Angle_Array[2],
                    "Light Settings"
                ),

                CreateConfigProperty<float>(
                    nameof(ModConfig.Light_Outer_Angle),
                    "Side light angle. Default: " + ModConfig.Light_Outer_Angle_Array[0],
                    "Flashlight Outer Angle",
                    ModConfig.Light_Outer_Angle_Array[1],
                    ModConfig.Light_Outer_Angle_Array[2],
                    "Light Settings"
                ),

                CreateConfigProperty<float>(
                    nameof(ModConfig.Light_Inner_Radius),
                    "Distance where light starts fading out. Default: " + ModConfig.Light_Inner_Radius_Array[0],
                    "Flashlight Soft light falloff",
                    ModConfig.Light_Inner_Radius_Array[1],
                    ModConfig.Light_Inner_Radius_Array[2],
                    "Light Settings"
                ),

                CreateConfigProperty<float>(
                    nameof(ModConfig.Light_Outer_Radius),
                    "Hard cutoff distance on light fadeout. 3.3 is about 10 tiles. Default: " + ModConfig.Light_Outer_Radius_Array[0],
                    "Flashlight Hard light falloff",
                    ModConfig.Light_Outer_Radius_Array[1],
                    ModConfig.Light_Outer_Radius_Array[2],
                    "Light Settings"
                ),

                CreateConfigProperty<float>(
                    nameof(ModConfig.Light_Intensity),
                    "How bright the light is. Default: " + ModConfig.Light_Intensity_Array[0],
                    "Flashlight light Intensity",
                    ModConfig.Light_Intensity_Array[1],
                    ModConfig.Light_Intensity_Array[2],
                    "Light Settings"
                ),



                


    }, OnSave);
        }
         
    }
}
