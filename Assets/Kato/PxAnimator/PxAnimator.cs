using System;
using System.Collections.Generic;
using UnityEngine;

#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Kato.PxAnimator
{
    [DisallowMultipleComponent]
    public abstract class PxAnimator : MonoBehaviour
    {
        #region Inspector Odin
        
        #if ODIN_INSPECTOR
        #region Foldout Group -> GENERAL
        
        [field: FoldoutGroup("GENERAL")]
        [field: SerializeField]
        public float AnimationSpeed { get; private set; } = 1f;

        [field: FoldoutGroup("GENERAL")]
        [field: SerializeField]
        public int AnimationFramerate { get; private set; } = 10;

        #endregion

        #region Foldout Group -> ANIMATION

        [field: FoldoutGroup("ANIMATION"), InlineEditor(InlineEditorObjectFieldModes.Foldout)]
        [field: SerializeField]
        public List<PxAnimation> Animations { get; private set; } = new();

        #endregion
        
        #region Foldout Group -> INFO

        [field: Title("Animation")]
        [field: FoldoutGroup("INFO")]
        [field: ShowInInspector, ReadOnly]
        public PxAnimation CurrentAnimation { get; private set; }
        
        #if UNITY_EDITOR
        [field: FoldoutGroup("INFO"), ShowIf("@CurrentAnimation != null")]
        [field: ShowInInspector, ReadOnly]
        private int _currentAnimationFrames;
        #endif

        [field: Title("Metadata")]
        [field: FoldoutGroup("INFO")]
        [field: ShowInInspector, ReadOnly]
        public bool AnimationIsPlaying { get; private set; }
        
        [field: FoldoutGroup("INFO")]
        [field: ShowInInspector, ReadOnly]
        private bool _isRepeated;

        [field: Title("Frames")]
        [field: FoldoutGroup("INFO")]
        [field: ShowInInspector, ReadOnly]
        public int CurrentFrame { get; private set; } = -1;
        
        [field: FoldoutGroup("INFO")]
        [field: ShowInInspector, ReadOnly]
        public int NextFrame { get; private set; }
        
        #endregion
        #endif
        
        #endregion
        
        #region Inspector Unity
        
        #if !ODIN_INSPECTOR

        #region Group -> GENERAL
        
        [field: Header("GENERAL")]
        [field: SerializeField]
        public float AnimationSpeed { get; private set; } = 1f;
        
        [field: SerializeField]
        public int AnimationFramerate { get; private set; } = 10;
        
        #endregion
        
        #region Group -> ANIMATION
        
        [field: Header("ANIMATION")]
        [field: SerializeField]
        public List<PxAnimation> Animations { get; private set; } = new();
        
        [field: SerializeField]
        public PxAnimation CurrentAnimation { get; private set; }
        
        [field: Space]
        [field: SerializeField]
        public bool AnimationIsPlaying { get; private set; }
        
        [field: SerializeField]
        private bool _isRepeated;
        
        [field: Space]
        [field: SerializeField]
        public int CurrentFrame { get; private set; } = -1;
        
        [field: SerializeField]
        public int NextFrame { get; private set; }

        #endregion
        
        private int _currentAnimationFrames;
        #endif
        
        #endregion
        
        #region Events
        
        public event Action<PxAnimation> AnimationContinued, AnimationPaused, AnimationStarted, AnimationChanged, AnimationStopped;
        public event Action<int> FrameChanged;
        public event Action AnimationFinished;

        #endregion
        
        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
        }

        protected virtual void OnEnable()
        {
            if (CurrentAnimation == null) return;

            ContinueAnimation();
        }

        protected virtual void OnDisable()
        {
            if (CurrentAnimation == null) return;

            StopAnimation();
        }

        public PxAnimation GetAnimationByName(string animationName)
        {
            return Animations.Find(a =>
                string.Equals(a.Name, animationName, StringComparison.CurrentCultureIgnoreCase));
        }

        public void AddAnimation(PxAnimation anim)
        {
            if (GetAnimationByName(anim.Name))
            {
                #if UNITY_DEBUG
                Debug.LogWarning($"[PX ANIMATOR] Animation \"{anim.Name}\" is already available. Animation will not be added");
                #endif
            }
            else
            {
                Animations.Add(anim);
            }
        }

        public void SetAnimationSpeed(float speed)
        {
            AnimationSpeed = speed;

            CancelInvoke(nameof(UpdateFrame));
            ContinueAnimation();
        }

        public void ResetAnimationSpeed()
        {
            SetAnimationSpeed(1f);
        }

        protected void ResetAnimation()
        {
            StopAnimation();
            CurrentAnimation = null;
            CurrentFrame = -1;
            NextFrame = 0;
            _isRepeated = false;
        }

        public bool SetAnimationByName(string animationName, bool repeated = true, bool silent = false)
        {
            var anim = GetAnimationByName(animationName);

            if (anim != null && anim.Clips.Length > 0)
            {
                CurrentAnimation = anim;
                CurrentFrame = -1;
                _isRepeated = repeated;

                if (!silent) AnimationChanged?.Invoke(CurrentAnimation);

                #if UNITY_EDITOR && ODIN_INSPECTOR
                if (CurrentAnimation != null)
                {
                    _currentAnimationFrames = CurrentAnimation.Clips.Length;
                }
                #endif

                return true;
            }

            #if SCRIPT_DEBUG
            Debug.LogWarning($"[PX ANIMATOR] Animation \"{animationName}\" not found");
            #endif

            return false;
        }

        public bool StartAnimation(string animationName, bool repeated = true, bool silent = false)
        {
            if (SetAnimationByName(animationName, repeated) == false) return false;
            ContinueAnimation(true);

            if (!silent) AnimationStarted?.Invoke(CurrentAnimation);

            return true;
        }

        public void ContinueAnimation(bool silent = false)
        {
            if (CurrentAnimation == null)
            {
                #if SCRIPT_DEBUG
                Debug.LogWarning($"[PX ANIMATOR] Current animation is null");
                #endif

                return;
            }

            InvokeRepeating(nameof(UpdateFrame), 0, 1.0f / AnimationFramerate / AnimationSpeed);

            AnimationIsPlaying = true;

            if (!silent) AnimationContinued?.Invoke(CurrentAnimation);
        }

        public void StopAnimation(bool resetSpeed = true, bool silent = false)
        {
            CancelInvoke(nameof(UpdateFrame));

            CurrentFrame = -1;
            NextFrame = 0;

            if (resetSpeed)
            {
                ResetAnimationSpeed();
            }

            AnimationIsPlaying = false;

            if (!silent) AnimationStopped?.Invoke(CurrentAnimation);
        }

        public void PauseAnimation(bool silent = false)
        {
            CancelInvoke(nameof(UpdateFrame));

            AnimationIsPlaying = false;

            if (!silent) AnimationPaused?.Invoke(CurrentAnimation);
        }

        protected void UpdateFrame()
        {
            if (IncreaseFrame() == false) return;

            // RenderFrame(
            //     CurrentAnimation.Clips[CurrentFrame].Sprite,
            //     CurrentAnimation.Clips[CurrentFrame].Offset,
            //     CurrentAnimation.Clips[CurrentFrame].Size);
            
            RenderFrame(CurrentAnimation.Clips[CurrentFrame]);

            if (CurrentFrame != NextFrame) return;

            CancelInvoke(nameof(UpdateFrame));
            AnimationIsPlaying = false;
            CurrentFrame = -1;
            NextFrame = 0;
            AnimationFinished?.Invoke();
        }

        private bool IncreaseFrame()
        {
            if (Animations.Count == 0) return false;

            CurrentFrame = CurrentFrame < CurrentAnimation.Clips.Length - 1
                ? CurrentFrame + 1
                : 0;

            NextFrame = CurrentFrame < CurrentAnimation.Clips.Length - 1
                ? CurrentFrame + 1
                : _isRepeated
                    ? 0
                    : CurrentFrame;

            FrameChanged?.Invoke(CurrentFrame);

            return true;
        }

        protected abstract void RenderFrame(Sprite frame);
    }
}