using System;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;

namespace _106corrosion
{
    public class Plugin : Plugin<Config>
    {
        public override string Name { get; } = "106 Corrosion Plugin";
        public override string Description { get; } = "Applies corrosion effect to players near SCP-106";
        public override string Author { get; } = "Meow!";
        public override Version Version { get; } = new Version(2, 2, 0);
        public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);

        public override LoadPriority Priority { get; } = LoadPriority.Medium;

        public EventHandler EventHandler { get; private set; }

        public override void Enable()
        {
            EventHandler = new EventHandler(this);
            
            ServerEvents.RoundStarted += EventHandler.OnRoundStart;
            ServerEvents.RoundRestarted += EventHandler.OnRoundRestart;
        }

        public override void Disable()
        {
            
            ServerEvents.RoundStarted -= EventHandler.OnRoundStart;
            ServerEvents.RoundRestarted -= EventHandler.OnRoundRestart;

            
            EventHandler?.OnRoundRestart(); 
            EventHandler = null;
        }
    }
}