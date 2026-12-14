using System;
using Immersal;
using Immersal.XR;
using UnityEngine;

/// <summary>
/// Button-controlled startup for Immersal SDK 2.x.
/// In the Inspector, disable ImmersalSDK.Initialize Automatically
/// and ImmersalSession.Auto Start. Keep both components active.
/// Assign StartImmersal to the UI Button's On Click event.
/// </summary>
public class ImmersalButtonStarter : MonoBehaviour
{
    [SerializeField] private ImmersalSDK sdk;
    [SerializeField] private ImmersalSession session;

    private bool starting;

    public async void StartImmersal()
    {
        if (starting)
            return;

        if (sdk == null || session == null)
        {
            Debug.LogError("Assign ImmersalSDK and ImmersalSession in the Inspector.", this);
            return;
        }

        if (!sdk.isActiveAndEnabled || !session.isActiveAndEnabled)
        {
            Debug.LogError("ImmersalSDK and ImmersalSession must be active and enabled.", this);
            return;
        }

        starting = true;

        try
        {
            if (!sdk.IsReady)
                await sdk.Initialize();

            // The scene may have been closed while initialization was running.
            if (this == null || sdk == null || session == null)
                return;

            if (!sdk.isActiveAndEnabled || !session.isActiveAndEnabled)
                return;

            if (!sdk.IsReady)
            {
                Debug.LogError("Immersal initialization did not complete successfully. Check the SDK logs.", this);
                return;
            }

            session.StartSession();
            Debug.Log("Immersal localization session started.", this);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            starting = false;
        }
    }
}

