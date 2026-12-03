using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Memory;
using CounterStrikeSharp.API.Modules.Memory.DynamicFunctions;

namespace TeamDamageFilter;

public class TeamDamageFilter : BasePlugin
{
    public override string ModuleName => "TeamDamageFilter";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "Custom";

    public override void Load(bool hotReload)
    {
        VirtualFunctions.CBaseEntity_TakeDamageOldFunc.Hook(OnTakeDamage, HookMode.Pre);
    }

    public override void Unload(bool hotReload)
    {
        VirtualFunctions.CBaseEntity_TakeDamageOldFunc.Unhook(OnTakeDamage, HookMode.Pre);
    }

    private HookResult OnTakeDamage(DynamicHook hook)
    {
        var victimEntity = hook.GetParam<CEntityInstance>(0);
        var info = hook.GetParam<CTakeDamageInfo>(1);

        if (victimEntity == null || info == null || victimEntity.DesignerName != "player")
            return HookResult.Continue;

        var victimPawn = new CCSPlayerPawn(victimEntity.Handle);
        var attackerHandle = info.Attacker;

        if (!attackerHandle.IsValid || attackerHandle.Value == null)
            return HookResult.Continue;

        var attackerPawn = new CCSPlayerPawn(attackerHandle.Value.Handle);

        // Kendine verilen hasara (kendi molotofunda yanma vb.) izin ver
        if (victimPawn.Handle == attackerPawn.Handle)
            return HookResult.Continue;

        // Sadece aynı takımdaki oyuncular arasındaki hasarı kontrol et
        if (victimPawn.TeamNum == attackerPawn.TeamNum)
        {
            var inflictor = info.Inflictor.Value;
            string weaponName = inflictor != null ? inflictor.DesignerName : "";

            // Sadece Molotof/Yanıcı ateşi (inferno) ve El Bombası (hegrenade_projectile) hasarına izin ver
            if (weaponName.Contains("inferno") || weaponName.Contains("hegrenade"))
            {
                return HookResult.Continue;
            }

            // Bıçak, Zeus ve diğer tüm takım arkadaşı hasarlarını engelle
            return HookResult.Stop;
        }

        return HookResult.Continue;
    }
}
