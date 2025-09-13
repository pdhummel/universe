/*
 * Created by SharpDevelop.
 * User: Paul
 * Date: 10/17/2004
 * Time: 6:45 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace universe {
    public interface ILaunchHandler {
        void planetAttacked(Launch launch);
        void planetReinforced(Launch launch);
        void planetConquered(Launch launch, String exPlanetOwner);
        void attackFailed(Launch launch);
        void attackerKilled(Launch launch, int attackers, int defenders);
        void defenderKilled(Launch launch, int attackers, int defenders);
        void launchSent(Launch launch);

    }
}
