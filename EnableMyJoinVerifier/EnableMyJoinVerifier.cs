using FrooxEngine;
using ResoniteModLoader;

namespace EnableMyJoinVerifier;

public class EnableMyJoinVerifier : ResoniteMod
{
    public override string Name => nameof(EnableMyJoinVerifier);
    public override string Author => "jvyden";
    public override string Version => typeof(EnableMyJoinVerifier).Assembly.GetName().Version?.ToString() ?? "0.0.0";
    public override string Link => "https://github.com/jvyden/" + nameof(EnableMyJoinVerifier);
    
    public override void OnEngineInit()
    {
        Engine.Current.OnReady += () =>
        {
            Engine.Current.WorldManager.WorldAdded += OnWorldAdded;
        };
    }
    
    private static void OnWorldAdded(World world)
    {
        if (!world.IsAuthority)
            return;

        world.Coroutines.RunInUpdates(0, () =>
        {
            if (world.Configuration.CustomJoinVerifier.State != ReferenceState.Available)
                return;

            world.Configuration.UseCustomJoinVerifier.Value = true;
        });
    }
}