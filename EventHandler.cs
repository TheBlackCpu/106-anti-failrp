using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using LabApi.Features.Wrappers;
using PlayerRoles;
using UnityEngine;
using MEC;
using Logger = LabApi.Features.Console.Logger; 

namespace _106corrosion
{
    public class EventHandler
    {   
        private readonly Plugin _plugin;
        private CoroutineHandle _distanceCheckHandle;

        public EventHandler(Plugin plugin)
        {
            _plugin = plugin;
        }
        
        public void OnRoundStart()
        {
            OnRoundRestart();
            _distanceCheckHandle = Timing.RunCoroutine(Co106DistanceCheck());
        }
        
        public void OnRoundRestart()
        {
            if (_distanceCheckHandle.IsRunning)
            {
                Timing.KillCoroutines(_distanceCheckHandle); 
            }
        }

        // Check cycle in background
        private IEnumerator<float> Co106DistanceCheck()
        {
            while (Round.IsRoundStarted)
            {
                yield return Timing.WaitForSeconds(Timing.WaitForOneFrame);
                
                if (!_plugin.Config.IsEnabled) 
                    continue;

                // search for 106
                Player ? scp106 = Player.ReadyList.FirstOrDefault(x => x.Role == RoleTypeId.Scp106);

                if(scp106 == null)
                    continue;
                
                Vector3 scp106Position = scp106.Position;
                
                // player cycle check for position
                foreach (Player targetPlayer in Player.ReadyList)
                {
                    if (targetPlayer == scp106 || !targetPlayer.IsAlive)
                        continue;   //continue to next player, (i'm 106 dumbass)

                    float distance = Vector3.Distance(scp106Position, targetPlayer.Position);
                    
                    if (distance < _plugin.Config.Distance && !targetPlayer.HasEffect<Corroding>())
                    {
                        targetPlayer.EnableEffect<Corroding>(1, _plugin.Config.Duration);
                        Corroding? corroding = targetPlayer.GetEffect<Corroding>();

                        if(corroding == null) break;

                        corroding.AttackerHub = scp106.ReferenceHub;
                        targetPlayer.SendHint("You are too close to 106, you are corroding yourself!", 5);
                    }
                }
            }
        }
    }
}