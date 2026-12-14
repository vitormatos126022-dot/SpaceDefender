using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SpaceDefender.Editor
{
    internal static class StationAnimationFactory
    {
        internal static AnimatorController Astronaut(string art, string clips)
        {
            string path = $"{clips}/Astronauta.controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            var idle = StationSpriteFactory.Astronaut(art, "Astronauta_Parado", 0);
            var left = StationSpriteFactory.Astronaut(art, "Astronauta_PassoA", -3);
            var right = StationSpriteFactory.Astronaut(art, "Astronauta_PassoB", 3);
            var air = StationSpriteFactory.Astronaut(art, "Astronauta_NoAr", 2, true);
            var climb = StationSpriteFactory.Astronaut(art, "Astronauta_Escalada", -2, true);
            var runLeft = StationSpriteFactory.Astronaut(art, "Astronauta_CorridaA", -5);
            var runRight = StationSpriteFactory.Astronaut(art, "Astronauta_CorridaB", 5);
            var lift = StationSpriteFactory.Astronaut(art, "Astronauta_Impulso", -4, true);
            var idleClip = Clip(clips, "Astronauta_Parado", 5, Frames("Astronauta/Parado", 3, idle));
            var walkClip = Clip(clips, "Astronauta_Andar", 10, Frames("Astronauta/Andar", 6, left, idle, right, idle));
            var runClip = Clip(clips, "Astronauta_Correr", 15, Frames("Astronauta/Correr", 6, runLeft, left, runRight, right));
            var jumpClip = Clip(clips, "Astronauta_Pulo", 10, false, Frames("Astronauta/Pulo", 6, lift, air));
            var climbClip = Clip(clips, "Astronauta_Escalar", 8, Frames("Astronauta/Escalar", 4, climb, air));
            if (controller != null)
                return controller;

            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Climbing", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Running", AnimatorControllerParameterType.Bool);
            controller.AddParameter("ClimbRate", AnimatorControllerParameterType.Float);
            var machine = controller.layers[0].stateMachine;
            machine.defaultState = machine.AddState("Parado");
            machine.defaultState.motion = idleClip;
            var walk = machine.AddState("Andar");
            walk.motion = walkClip;
            var run = machine.AddState("Correr");
            run.motion = runClip;
            var jump = machine.AddState("No ar");
            jump.motion = jumpClip;
            var ladder = machine.AddState("Escalar");
            ladder.motion = climbClip;
            ladder.speedParameter = "ClimbRate";
            ladder.speedParameterActive = true;

            Transition(machine, ladder).AddCondition(AnimatorConditionMode.If, 0, "Climbing");
            Transition(machine, jump, false);
            var runTransition = Transition(machine, run, true);
            runTransition.AddCondition(AnimatorConditionMode.If, 0, "Running");
            runTransition.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            // As condições de andar e correr são exclusivas.
            var walkTransition = Transition(machine, walk, true);
            walkTransition.AddCondition(AnimatorConditionMode.IfNot, 0, "Running");
            walkTransition.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            Transition(machine, machine.defaultState, true).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            return controller;
        }

        internal static AnimatorController Robot(string art, string clips)
        {
            string path = $"{clips}/Robo.controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            var patrol = Clip(clips, "Robo_Patrulhar", 12, Frames("Robos/Patrulha", 6,
                StationSpriteFactory.Robot(art, "Robo_EsteiraA", 0),
                StationSpriteFactory.Robot(art, "Robo_EsteiraB", 2),
                StationSpriteFactory.Robot(art, "Robo_EsteiraC", 4)));
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(path);
                var newMachine = controller.layers[0].stateMachine;
                newMachine.defaultState = newMachine.AddState("Patrulhar");
                newMachine.defaultState.motion = patrol;
            }
            var machine = controller.layers[0].stateMachine;
            if (!System.Array.Exists(controller.parameters, parameter => parameter.name == "Defeated"))
                controller.AddParameter("Defeated", AnimatorControllerParameterType.Bool);
            foreach (var state in machine.states)
                if (state.state.name == "Derrotado") return controller;
            var defeated = machine.AddState("Derrotado");
            defeated.motion = RobotDefeat(clips);
            Transition(machine, defeated).AddCondition(AnimatorConditionMode.If, 0, "Defeated");
            return controller;
        }

        private static AnimationClip RobotDefeat(string folder)
        {
            string path = $"{folder}/Robo_Derrota.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip != null) return clip;
            clip = new AnimationClip { name = "Robo_Derrota", frameRate = 30 };
            clip.SetCurve("", typeof(Transform), "m_LocalScale.x",
                new AnimationCurve(new Keyframe(0, 1), new Keyframe(.10f, 1.20f), new Keyframe(.5f, .35f)));
            clip.SetCurve("", typeof(Transform), "m_LocalScale.y",
                new AnimationCurve(new Keyframe(0, 1), new Keyframe(.10f, .45f), new Keyframe(.5f, .08f)));
            clip.SetCurve("", typeof(SpriteRenderer), "m_Color.a",
                new AnimationCurve(new Keyframe(0, 1), new Keyframe(.16f, 1), new Keyframe(.5f, 0)));
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        internal static RuntimeAnimatorController Spider(string folder, RuntimeAnimatorController original)
        {
            string path = $"{folder}/RoboAranha.overrideController";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(path);
            if (controller == null)
            {
                controller = new AnimatorOverrideController(original);
                AssetDatabase.CreateAsset(controller, path);
            }
            controller["Robo_Patrulhar"] = Clip(folder, "Robo_Aranha", 12, Frames("Robos/Aranha", 6));
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static Sprite[] Frames(string prefix, int count, params Sprite[] prototypes)
        {
            if (!SpaceDefenderSetup.UsesFinalArt) return prototypes;
            var sprites = new Sprite[count];
            for (int i = 0; i < count; i++)
                sprites[i] = SpaceDefenderSetup.ImportFinalSprite($"{prefix}{i + 1:00}");
            return sprites;
        }

        private static AnimatorStateTransition Transition(AnimatorStateMachine machine, AnimatorState state, bool? grounded = null)
        {
            var transition = machine.AddAnyStateTransition(state);
            transition.hasExitTime = false;
            transition.duration = 0;
            transition.canTransitionToSelf = false;
            if (grounded.HasValue)
            {
                transition.AddCondition(AnimatorConditionMode.IfNot, 0, "Climbing");
                transition.AddCondition(grounded.Value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, "Grounded");
            }
            return transition;
        }

        private static AnimationClip Clip(string folder, string name, int fps, params Sprite[] frames) =>
            Clip(folder, name, fps, true, frames);

        private static AnimationClip Clip(string folder, string name, int fps, bool loop, params Sprite[] frames)
        {
            string path = $"{folder}/{name}.anim";
            var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            var clip = existing ?? new AnimationClip { name = name };
            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[frames.Length + 1];
            for (int i = 0; i < keys.Length; i++)
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = (float)i / fps,
                    value = frames[loop ? i % frames.Length : Mathf.Min(i, frames.Length - 1)]
                };

            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            if (existing == null) AssetDatabase.CreateAsset(clip, path);
            else EditorUtility.SetDirty(clip);
            return clip;
        }
    }
}

