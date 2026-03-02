using System;

namespace CarrotRestaurantPOS.UserControls.Styled
{
    [Flags]
    public enum ShadowSides
    {
        None = 0,
        Left = 1,
        Top = 2,
        Right = 4,
        Bottom = 8,
        LeftTop = Left | Top,
        RightTop = Right | Top,
        RightBottom = Right | Bottom,
        LeftBottom = Left | Bottom,
        LeftRightBottom = Left | Right | Bottom,
        All = Left | Top | Right | Bottom
    }
}
