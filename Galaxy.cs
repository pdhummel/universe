/*
 * Created by SharpDevelop.
 * User: Paul
 * Date: 10/17/2004
 * Time: 10:56 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

using System;
using System.Collections;

namespace universe {
    
    
    /// <summary>
    /// Description of Class1.
    /// </summary>
    public class Galaxy {
        private Planet[] planets;
        private int maxX = 1000;
        private int maxY = 1000;
        private int numberOfPlanets = 26;
        
        
        public Galaxy() {
        }

        public void generateGalaxy() {
            planets = new Planet[numberOfPlanets];
            Random rand = Game.getRandom();
            for (int i = 0; i < numberOfPlanets; i++) {
                char c = (char)(65 + i);
                int troops = rand.Next(50);
                int production = rand.Next(10);
                int x = rand.Next(maxX);
                int y = rand.Next(maxY);
                planets[i] = new Planet(c, x, y, production, troops);
            }
        }

        public void assignHomeWorlds(ArrayList players) {
            System.Collections.IEnumerator enumerator = players.GetEnumerator();
            int i = 0;
            while (enumerator.MoveNext()) {
                Player player = (Player)enumerator.Current;
                planets[i].setOwner(player);
                planets[i].setTroops(50);
                planets[i].setProduction(15);
                player.addPlanet(planets[i]);
                i = i + 1;
            }
            
        }
        
        public void addProduction() {
            for (int i=0; i<planets.Length; i++) {
                planets[i].addProduction();
            }
        }
        
        public Planet[] getPlanets() {
            return planets;
        }
        
        public int getMaxX() {
            return maxX;
        }
        
        public int getMaxY() {
            return maxY;
        }
        
        public Planet getPlanet(char c) {
            int index = 0;
            int ascii = (int)c;
            if (ascii >= 65 && ascii <= 90) {
                index = ascii - 65;
            } else if (ascii >= 97 && ascii <= 122) {
                index = ascii - 97;
            }
            Planet planet = planets[index];
            return planet;
        }
        
        public float calculateDistance(Planet from, Planet to) {
            float xDiff = (float)from.getXCoordinate() - (float)to.getXCoordinate();
            float xSquared = xDiff * xDiff;
            float yDiff = (float)from.getYCoordinate() - (float)to.getYCoordinate();            
            float ySquared = yDiff * yDiff;            
            float distance = (float)Math.Sqrt(xSquared + ySquared);
            return distance;
        }
    }

}
