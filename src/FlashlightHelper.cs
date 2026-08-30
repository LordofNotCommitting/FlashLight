using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using HarmonyLib;
using MGSC;
using FlashLight;

public static class FlashlightBuilder
{
    private static readonly AccessTools.FieldRef<Light2D, int[]> ApplyToSortingLayersRef = AccessTools.FieldRefAccess<Light2D, int[]>("m_ApplyToSortingLayers");

    public static Light2D AttachFlashlight(Transform parentBone)
    {
        Transform existing = parentBone.Find("PlayerFlashlight2D");
        if (existing != null) return existing.GetComponent<Light2D>();

        Light2D template = Object.FindObjectOfType<Light2D>();
        if (template == null) return null;

        GameObject lightObj = new GameObject("PlayerFlashlight2D");
        lightObj.transform.SetParent(parentBone, false);
        lightObj.transform.localPosition = Vector3.zero;

        Light2D flashlight = lightObj.AddComponent<Light2D>();

        // --- FLASH LIGHT SHAPE & COLOR CONFIGURATION ---

        // 1. Convert to Point/Spot cone or Parametric angle light
        flashlight.lightType = Light2D.LightType.Point;

        // 2. Set strict 30-degree beam
        flashlight.pointLightInnerAngle = Plugin.Config.Light_Inner_Angle; // Core bright center angle
        flashlight.pointLightOuterAngle = Plugin.Config.Light_Outer_Angle; // Total outer beam angle

        // 3. Set realistic distance/falloff

        //    public float Light_Inner_Angle { get; set; } = (float)Light_Inner_Angle_Array[0];
        //public float Light_Outer_Angle { get; set; } = (float)Light_Outer_Angle_Array[0];
        //public float Light_Inner_Radius { get; set; } = (float)Light_Inner_Radius_Array[0];
        //public float Light_Outer_Radius { get; set; } = (float)Light_Outer_Radius_Array[0];
        //public float Light_Intensity { get; set; } = (float)Light_Intensity_Array[0];

        // Point where light starts fading out
        flashlight.pointLightInnerRadius = Plugin.Config.Light_Inner_Radius;
        // Hard cutoff distance in world units (e.g. 6 tiles)
        flashlight.pointLightOuterRadius = Plugin.Config.Light_Outer_Radius;

        // Adjust falloff curve (0.0 = linear fade, 1.0 = sharp drop-off near edge)
        flashlight.falloffIntensity = 0.5f;


        // 4. Soft warm white color and moderated intensity
        flashlight.color = new Color(1.0f, 0.95f, 0.85f, 1.0f);
        flashlight.intensity = Plugin.Config.Light_Intensity;

        // --- PIPELINE SETTINGS ---
        flashlight.lightOrder = template.lightOrder;
        flashlight.blendStyleIndex = template.blendStyleIndex;

        //make this work with walls?
        flashlight.shadowsEnabled = true;
        flashlight.shadowIntensity = 1.0f; // 1.0 = fully opaque wall shadows

        // Copy shadow settings from template if available
        flashlight.shadowVolumeIntensity = template.shadowVolumeIntensity;

        // Copy sorting layers
        int[] templateLayers = ApplyToSortingLayersRef(template);
        if (templateLayers != null && templateLayers.Length > 0)
        {
            ApplyToSortingLayersRef(flashlight) = (int[])templateLayers.Clone();
        }
        else
        {
            SortingLayer[] layers = SortingLayer.layers;
            int[] allIDs = new int[layers.Length];
            for (int i = 0; i < layers.Length; i++) allIDs[i] = layers[i].id;
            ApplyToSortingLayersRef(flashlight) = allIDs;
        }

        return flashlight;
    }




}