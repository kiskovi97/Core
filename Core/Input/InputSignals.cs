using UnityEngine;

namespace Kiskovi.Core
{
    public enum ControlScheme
    {
        Keyboard,
        XboxController,
        Touch,
    }

    public enum PlayerId
    {
        Player1,
        Player2,
    }

    public class MoveSignal : InputVector2Signal
    {
        public MoveSignal(Vector2 move, PlayerId id)
            : base(move, id) { }
    }

    public class InspectSignal : InputSimpleSignal
    {
        public InspectSignal(PlayerId id)
            : base(id) { }
    }

    public class UIInteractions
    {
        public class ExitSignal : InputSimpleSignal
        {
            public ExitSignal(PlayerId id)
                : base(id) { }
        }

        public class AcceptSignal : InputSimpleSignal
        {
            public AcceptSignal(PlayerId id)
                : base(id) { }
        }

        public class DeclineSignal : InputSimpleSignal
        {
            public DeclineSignal(PlayerId id)
                : base(id) { }
        }

        public class DeleteSignal : InputSimpleSignal
        {
            public DeleteSignal(PlayerId id)
                : base(id) { }
        }

        public class Navigate : InputVector2Signal
        {
            public Navigate(Vector2 delta, PlayerId id)
                : base(delta, id) { }
        }

        public class NavigateUI : InputVector2Signal
        {
            public NavigateUI(Vector2 delta, PlayerId id)
                : base(delta, id) { }
        }

        public class DragUI : InputVector2Signal
        {
            public DragUI(Vector2 delta, PlayerId id)
                : base(delta, id) { }
        }

        public class NavigateTabsSignal : InputBooleanSignal
        {
            public NavigateTabsSignal(bool forward, PlayerId id)
                : base(forward, id) { }
        }

        public class ModifyValueSignal : InputFloatSignal
        {
            public ModifyValueSignal(float value, PlayerId id)
                : base(value, id) { }
        }

        public class SkipSignal : InputSimpleSignal
        {
            public SkipSignal(PlayerId id)
                : base(id) { }
        }

        public class SkipDialogSignal : InputSimpleSignal
        {
            public SkipDialogSignal(PlayerId id)
                : base(id) { }
        }
    }

    public class InputSignals
    {
        public const string KEYBOARD_NAME = "Keyboard";
        public const string XBOX_NAME = "XboxController";
        public const string TOUCH_NAME = "Touch";

        public static ControlScheme Scheme = ControlScheme.Keyboard;
        public static string SchemeName =>
            (Scheme) switch
            {
                ControlScheme.Keyboard => KEYBOARD_NAME,
                ControlScheme.XboxController => XBOX_NAME,
                ControlScheme.Touch => TOUCH_NAME,
                _ => KEYBOARD_NAME,
            };
        public static string translationKey =>
            (Scheme) switch
            {
                ControlScheme.Keyboard => "_keyboard",
                ControlScheme.XboxController => "_xbox",
                ControlScheme.Touch => "_touch",
                _ => "_keyboard",
            };

        public class ControlSchemeChanged
        {
            public ControlScheme Scheme;

            public ControlSchemeChanged(ControlScheme scheme)
            {
                Scheme = scheme;
            }
        }
    }
}
