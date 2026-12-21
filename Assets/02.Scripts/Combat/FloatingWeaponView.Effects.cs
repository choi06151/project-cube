using System;
using System.Collections.Generic;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 무기에서 떨어져 나온 효과(빛기둥·균열·흙먼지·돌·파편). 생긴 자리에 남아 제 수명대로 재생되므로
    /// 공격을 끊어도 사라지지 않는다.
    /// </summary>
    public sealed partial class FloatingWeaponView
    {
        private struct LiveEffect
        {
            public Effect Effect;
            public Vector3 Anchor;
            public float Age;
            public SpriteRenderer Layer;
        }

        private readonly List<LiveEffect> _live = new();
        private readonly Stack<SpriteRenderer> _spare = new();

        /// <summary>프레임이 내는 효과를 <paramref name="anchor"/>(그 프레임의 발밑 월드 자리)에 만든다.</summary>
        public void Spawn(Frame frame, Vector3 anchor)
        {
            if (frame.spawns == null)
            {
                return;
            }

            foreach (int number in frame.spawns)
            {
                SpriteRenderer layer = _spare.Count > 0 ? _spare.Pop() : CreateLayer("WeaponEffect", _material);
                _live.Add(new LiveEffect { Effect = _data.effects[number], Anchor = anchor, Layer = layer });
            }
        }

        /// <summary>효과의 시간을 흘린다. 전투 시간을 넘기면 히트스톱 동안 함께 멈춘다.</summary>
        public void TickEffects(float deltaTime)
        {
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                LiveEffect live = _live[i];
                live.Age += deltaTime;
                if (Current(live.Effect, live.Age) < 0)
                {
                    Release(i);
                }
                else
                {
                    _live[i] = live;
                }
            }
        }

        /// <summary>살아 있는 효과를 그린다. 무기를 감춘 동안(대시 등)에도 부른다.</summary>
        public void RenderEffects(SpriteRenderer body, Camera camera)
        {
            foreach (LiveEffect live in _live)
            {
                Piece piece = live.Effect.frames[Current(live.Effect, live.Age)].piece;
                Show(live.Layer, piece, live.Anchor, body, camera, live.Effect.front ? FrontDepth : AfterDepth, Vector3.zero);
                live.Layer.color = Color.white;
            }
        }

        /// <summary>무기를 내려놓을 때 남은 효과를 지운다.</summary>
        public void ClearEffects()
        {
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                Release(i);
            }
        }

        private static int Current(Effect effect, float age)
        {
            float end = 0f;
            for (int i = 0; i < effect.frames.Length; i++)
            {
                end += effect.frames[i].ms / 1000f;
                if (age < end)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Release(int index)
        {
            SpriteRenderer layer = _live[index].Layer;
            layer.enabled = false;
            _spare.Push(layer);
            _live.RemoveAt(index);
        }

        private void CutEffects(Texture2D atlas)
        {
            if (_data.effects == null)
            {
                return;
            }

            foreach (Effect effect in _data.effects)
            {
                foreach (EffectFrame frame in effect.frames)
                {
                    Cut(atlas, frame.piece);
                }
            }
        }

        /// <summary>효과 하나. <c>front</c> 면 캐릭터 앞에, 아니면 뒤(바닥)에 그린다.</summary>
        [Serializable]
        private sealed class Effect
        {
            public bool front;
            public EffectFrame[] frames;
        }

        [Serializable]
        private struct EffectFrame
        {
            public int ms;
            public Piece piece;
        }
    }
}
