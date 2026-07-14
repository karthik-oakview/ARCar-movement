using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHold : MonoBehaviour,
IPointerDownHandler,
IPointerUpHandler
{
    public enum ButtonType
    {
        Forward,
        Reverse,
        Left,
        Right
    }

    public ButtonType buttonType;

    CarController car;

    void Update()
    {
        if (car == null)
            car = FindFirstObjectByType<CarController>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (car == null)
            return;

        switch (buttonType)
        {
            case ButtonType.Forward:
                car.SetForward(true);
                break;

            case ButtonType.Reverse:
                car.SetReverse(true);
                break;

            case ButtonType.Left:
                car.SetLeft(true);
                break;

            case ButtonType.Right:
                car.SetRight(true);
                break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (car == null)
            return;

        switch (buttonType)
        {
            case ButtonType.Forward:
                car.SetForward(false);
                break;

            case ButtonType.Reverse:
                car.SetReverse(false);
                break;

            case ButtonType.Left:
                car.SetLeft(false);
                break;

            case ButtonType.Right:
                car.SetRight(false);
                break;
        }
    }
}