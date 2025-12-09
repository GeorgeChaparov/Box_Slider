using System;
using UnityEngine;
using UnityEngine.UI;

public class SetSpeedToScore : MonoBehaviour
{
    public PlayerMovement playerActiveSpeed;
    public Toggle ToggleDefaut;
    public Toggle Toggle;
    public Toggle Toggle2;
    public int ToggleOnOffDefaut;
    private bool activeDefaut = false;
    private bool deactiveDefaut = false;
    public int ToggleOnOff;
    private bool active = false;
    private bool deactive = false;
    public int ToggleOnOff2;
    private bool active2 = false;
    private bool deactive2 = false;




    private void Start()
    {
        playerActiveSpeed = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        ToggleOnOffDefaut = PlayerPrefs.GetInt("SpeedDefaut", 1);
        ToggleOnOff = PlayerPrefs.GetInt("Speed2000-3000", 0);
        ToggleOnOff2 = PlayerPrefs.GetInt("Speed4000-5000", 0);
    }

    public void SetSpeedDefaut()
    {
        playerActiveSpeed.speedTwoActive = false;
        playerActiveSpeed.speedFourActive = false;
    }

    public void SetSpeedTwo()
    {
        playerActiveSpeed.speedTwoActive = true;
        playerActiveSpeed.speedFourActive = false;
    }

    public void SetSpeedFour()
    {
        playerActiveSpeed.speedTwoActive = false;
        playerActiveSpeed.speedFourActive = true;
    }

    private void Update()
    {
        if (Convert.ToInt32(ToggleDefaut.isOn) != PlayerPrefs.GetInt("SpeedDefaut"))
        {
            PlayerPrefs.SetInt("SpeedDefaut", Convert.ToInt32(ToggleDefaut.isOn));
        }

        if (Convert.ToInt32(Toggle.isOn) != PlayerPrefs.GetInt("Speed2000-3000"))
        {
            PlayerPrefs.SetInt("Speed2000-3000", Convert.ToInt32(Toggle.isOn));
        }

        if (Convert.ToInt32(Toggle2.isOn) != PlayerPrefs.GetInt("Speed4000-5000"))
        {
            PlayerPrefs.SetInt("Speed4000-5000", Convert.ToInt32(Toggle2.isOn));
        }

        if (ToggleOnOffDefaut == 1)
        {
            ToggleOnOff = 0;
            ToggleOnOff2 = 0;           
            if (activeDefaut == false)
            {
                ToggleDefaut.isOn = true;
                activeDefaut = true;
                deactiveDefaut = false;
            }
        }
        else if (ToggleOnOffDefaut == 0)
        {
            if (deactiveDefaut == false)
            {
                ToggleDefaut.isOn = false;
                deactiveDefaut = true;
                activeDefaut = false;
            }
        }

        if (ToggleOnOff == 1)
        {
            ToggleDefaut.isOn = false;
            Toggle2.isOn = false;          

            if (active == false)
            {
                Toggle.isOn = true;
                active = true;
                deactive = false;
            }
        }
        else if (ToggleOnOff == 0)
        {
            if (deactive == false)
            {
                Toggle.isOn = false;
                deactive = true;
                active = false;
            }
        }

        if (ToggleOnOff2 == 1)
        {
            ToggleDefaut.isOn = false;
            Toggle.isOn = false;

            if (active2 == false)
            {
                Toggle2.isOn = true;
                active2 = true;
                deactive2 = false;
            }
        }
        else if (ToggleOnOff2 == 0)
        {
            if (deactive2 == false)
            {
                Toggle2.isOn = false;
                deactive2 = true;
                active2 = false;
            }
        }
    }
}
