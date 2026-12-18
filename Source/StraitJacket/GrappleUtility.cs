using System;
using System.Linq;
using RimWorld;
using Verse;

namespace StraitJacket;

internal static class GrappleUtility
{
    internal static bool TryGrapple(this Pawn grappler, Pawn victim)
    {
        if (grappler is not { Spawned: true } || grappler.Dead || victim is not { Spawned: true } || victim.Dead)
        {
            return false;
        }

        if (!grappler.health.hediffSet.GetNotMissingParts().Any(part =>
                part.def.tags.Contains(BodyPartTagDefOf.ManipulationLimbSegment) ||
                part.def.tags.Contains(BodyPartTagDefOf.ManipulationLimbCore)))
        {
            return false;
        }

        if (!victim.Awake() || victim.Downed ||
            victim.IsPrisonerOfColony && RestraintsUtility.InRestraints(victim) ||
            victim.Faction != null && victim.Faction == grappler.Faction && victim.RaceProps.Animal)
        {
            return true;
        }

        var grapplerModifier = ResolveModifier(grappler);
        var victimModifier = ResolveModifier(victim);

        victim.mindState.Notify_DamageTaken(new DamageInfo(DamageDefOf.Bite, -1, 0f, -1, grappler));

        return Rand.Range(1, 10) + grapplerModifier > Rand.Range(1, 10) + victimModifier;
    }

    private static float ResolveModifier(Pawn pawn)
    {
        var modifier = pawn.RaceProps.baseBodySize;
        if (pawn.RaceProps.Humanlike)
        {
            modifier += pawn.skills.GetSkill(SkillDefOf.Melee).Level;
        }

        var maxToolPower = 0f;
        var tools = pawn.def?.tools;
        if (tools == null)
        {
            return modifier + maxToolPower;
        }

        foreach (var tool in tools)
        {
            maxToolPower = Math.Max(maxToolPower, tool.power);
        }

        return modifier + maxToolPower;
    }
}