using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// 一键把 Attack1 剪辑加进 Player.controller：加触发器 Attack + 状态 Attack + 来回过渡
public static class AttackStateSetup
{
    const string CtrlPath = "Assets/Sprites/Scenes 1/Player.controller";
    const string ClipPath = "Assets/Sprites/Attack1.anim";

    [MenuItem("工具/③ 给玩家加攻击状态（触发器 Attack）")]
    public static void Run()
    {
        var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(CtrlPath);
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath);
        if (ac == null) { EditorUtility.DisplayDialog("失败", "找不到 " + CtrlPath, "好"); return; }
        if (clip == null) { EditorUtility.DisplayDialog("失败", "找不到 " + ClipPath, "好"); return; }

        // 1. 触发器参数
        if (ac.parameters.All(p => p.name != "Attack"))
            ac.AddParameter("Attack", AnimatorControllerParameterType.Trigger);

        var sm = ac.layers[0].stateMachine;
        var idle = sm.defaultState;

        // 2. 状态
        AnimatorState attack = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == "Attack");
        if (attack == null)
        {
            attack = sm.AddState("Attack", new Vector3(350, 120, 0));
            attack.motion = clip;
        }
        else attack.motion = clip;

        // 3. AnyState -> Attack（Attack 触发器，不等退出时间）
        bool hasAny = sm.anyStateTransitions.Any(t =>
            t.conditions.Any(c => c.parameter == "Attack"));
        if (!hasAny)
        {
            var t = sm.AddAnyStateTransition(attack);
            t.hasExitTime = false;
            t.duration = 0.05f;
            t.canTransitionToSelf = false;
            t.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
        }

        // 4. Attack -> Idle（播完再回，勾 Has Exit Time）
        if (idle != null && attack.transitions.All(t => t.destinationState != idle))
        {
            var back = attack.AddTransition(idle);
            back.hasExitTime = true;
            back.exitTime = 1f;
            back.duration = 0.1f;
        }

        EditorUtility.SetDirty(ac);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[AttackStateSetup] 已给 Player.controller 加好 Attack 状态和过渡");
        EditorUtility.DisplayDialog("完成",
            "已在 Player.controller 里：\n" +
            "① 添加触发器参数 Attack\n" +
            "② 添加状态 Attack（用 Attack1 剪辑）\n" +
            "③ AnyState → Attack：条件 Attack，不等退出\n" +
            "④ Attack → Idle：播完自动返回\n\n" +
            "按 J 试试。", "好");
    }
}
