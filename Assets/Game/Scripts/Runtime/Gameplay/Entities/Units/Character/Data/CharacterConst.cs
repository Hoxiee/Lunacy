namespace Lunacy.Runtime.Gameplay.Entities.Units.Character.Data
{
    public static class CharacterConst
    {
        public readonly struct Animations
        {
            public const string BlinkBegin = "blink_begin";
            public const string BlinkEnd = "blink_end";
            public const string Dash = "dash";
            public const string Death = "death";
            public const string Idle = "idle";
            public const string Interact = "interact";
            public const string Walk = "walk";
        }

        public readonly struct InputActions
        {
            public const string Attack = "attack";
            public const string Dash = "dash";
            public const string Interact = "interact";
            public const string Walk = "walk";
        }
    }
}