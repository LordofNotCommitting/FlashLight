using FlashLight;
using FlashLight.Mcm;
using MGSC;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FlashLight
{
    public class ModConfig : PersistentConfig<ModConfig>
    {
        public ModConfig()
        {
        }

        public ModConfig(string configPath) : base(configPath)
        {

        }




        // 3. Set realistic distance/falloff

        // Point where light starts fading out
        //flashlight.pointLightInnerRadius = 0.5f;
        // Hard cutoff distance in world units (e.g. 6 tiles)
        //flashlight.pointLightOuterRadius = 6.3f;

        // Adjust falloff curve (0.0 = linear fade, 1.0 = sharp drop-off near edge)
        //flashlight.falloffIntensity = 0.5f;


        // 4. Soft warm white color and moderated intensity
        //flashlight.intensity = 1.0f; // Reduced intensity from 5.0f


        // ====== combined ======
        // default, min, max value respectively
        public static float[] Light_Inner_Angle_Array = new float[] { 30f, 1f, 180f };
        public static float[] Light_Outer_Angle_Array = new float[] { 60f, 1f, 180f };
        public static float[] Light_Inner_Radius_Array = new float[] { 0.5f, 0.1f, 10f };
        public static float[] Light_Outer_Radius_Array = new float[] { 3.3f, 0.1f, 10f };
        public static float[] Light_Intensity_Array = new float[] { 1.0f, 0.1f, 4f };

        public float Light_Inner_Angle { get; set; } = (float)Light_Inner_Angle_Array[0];
        public float Light_Outer_Angle { get; set; } = (float)Light_Outer_Angle_Array[0];
        public float Light_Inner_Radius { get; set; } = (float)Light_Inner_Radius_Array[0];
        public float Light_Outer_Radius { get; set; } = (float)Light_Outer_Radius_Array[0];
        public float Light_Intensity { get; set; } = (float)Light_Intensity_Array[0];


        [JsonConverter(typeof(StringEnumConverter))]
        public KeyCode FlashLightKey { get; set; } = KeyCode.G;


        public bool EnableClickSound { get; set; } = true;

        public bool FlashlightOffByDefault { get; set; } = false;

        public bool QuasimorphosisEffect { get; set; } = false;


        public void Save(string configPath)
        {
            string json = JsonConvert.SerializeObject(this, SerializerSettings);
            File.WriteAllText(Plugin.ConfigDirectories.ConfigPath, json);
        }
    }
}

