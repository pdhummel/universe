/*
 * Created by SharpDevelop.
 * User: Paul
 * Date: 10/17/2004
 * Time: 11:14 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

using System;
using System.Collections;

namespace universe {
    /// <summary>
    /// Description of Class1.
    /// </summary>
    public class Launch {
        public static float SPEED = 50;
        private Planet fromPlanet;
        private Planet toPlanet;
        private int troops;
        private Player owner;
        private float departureDate;
        private float arrivalDate;
        private System.Collections.ArrayList handlers;
        
        
        
        public Launch(Planet from, Planet to, int troops, Player troopOwner, 
                     float leaveDate, float arrival) {
            handlers = new System.Collections.ArrayList();
            this.fromPlanet = from;
            this.toPlanet = to;
            this.troops = troops;
            this.owner = troopOwner;
            this.departureDate = leaveDate;
            this.arrivalDate = arrival;
        }
        
        public Planet getFromPlanet() {
            return fromPlanet;
        }
        
        public Planet getToPlanet() {
            return toPlanet;
        }
        
        public int getTroops() {
            return troops;
        }
        
        public Player getOwner() {
            return owner;
        }
        
        public float getArrivalDate() {
            return arrivalDate;
        }
        
        public bool isAttack() {
            bool attack = false;
            if (toPlanet.getOwner() != owner) {
                attack = true;
            }
            return attack;
        }
        
        public void launchArrived() {
            if (this.isAttack()) {
                this.toPlanet.attack(this);
            } else {
                this.toPlanet.reinforce(this);
            }
        }
        
        public bool isReinforcement() {
            return (! this.isAttack());
        }
        
        public void addHandler(ILaunchHandler handler) {
            handlers.Add(handler);
        }
        
        public ArrayList getHandlers() {
            return handlers;
        }
    }
}
