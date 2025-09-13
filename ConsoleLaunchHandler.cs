/*
 * Created by SharpDevelop.
 * User: Paul
 * Date: 10/17/2004
 * Time: 6:45 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using Microsoft.GotDotNet;
using System.Threading;
using System.Collections;

namespace universe {
    class ConsoleLaunchHandler : ILaunchHandler {
        private ConsoleUi ui = ConsoleUi.getInstance();
        
        public ConsoleLaunchHandler() {
        }
        
        
        public void planetAttacked(Launch launch) {
            Player attacker = launch.getOwner();
            int attackingTroops = launch.getTroops();
            Planet planet = launch.getToPlanet();
            String planetName = planet.getName();
            int defendingTroops = planet.getTroops();
            String planetOwner = planet.getOwnerName();
            String msg = attacker.getName() + " is attacking planet, " + 
                planetName + ", owned by " + planetOwner + ":  " +
                attackingTroops + " vs. " + defendingTroops;
            ui.queueMessage(msg);
        }
        
        public void planetReinforced(Launch launch) {
            Player owner = launch.getOwner();
            int troops = launch.getTroops();
            Planet planet = launch.getToPlanet();
            String planetName = planet.getName();
            String msg = "Reinforcements arrived at planet, " + 
                planetName + ", for " + owner.getName() + ".";
            ui.queueMessage(msg);
        }
        
        
        public void planetConquered(Launch launch, String exPlanetOwner) {
            Player owner = launch.getOwner();
            Planet planet = launch.getToPlanet();
            String planetName = planet.getName();
            //Player exPlanetOwner = planet.getOwner();
            String msg = owner.getName() + " conquered planet, " + planetName +
                ", which was owned by " + exPlanetOwner + ".";
            ui.pause();
            ui.queueMessage(msg);
        }
        
        public void attackFailed(Launch launch) {
            Player owner = launch.getOwner();
            Planet planet = launch.getToPlanet();
            String planetName = planet.getName();
            String planetOwner = planet.getOwnerName();
            String msg = owner.getName() + "'s attack failed against " + 
                planetOwner + "'s planet, " + planetName + ".";
            ui.pause();
            ui.queueMessage(msg);
        }
        
        public void launchSent(Launch launch) {
            Player owner = launch.getOwner();
            Planet planet = launch.getToPlanet();
            String planetName = planet.getName();
            String planetOwner = planet.getOwnerName();
            String msg = owner.getName() + " is sending troops to planet, " + 
                planetName + ".  Arrival date is " + launch.getArrivalDate() + 
                ".";
            //ui.queueMessage(msg);
        }
        
        private void troopKilled(Launch launch, int attackers, int defenders) {
            Planet planet = launch.getToPlanet();
            String planetName = planet.getName();
            String msg = "Attack at planet " + planetName + ":  " + attackers +
                " vs. " + defenders;
            ui.processMsgQueue();
            //if (ui.isQueueEmpty()) {
                ui.writeMessage(msg);
            //}
            Thread.Sleep(100);            
        }
        
        public void attackerKilled(Launch launch, int attackers, int defenders) {
            this.troopKilled(launch, attackers, defenders);
        }

        public void defenderKilled(Launch launch, int attackers, int defenders) {
            this.troopKilled(launch, attackers, defenders);            
        }

    }
}
