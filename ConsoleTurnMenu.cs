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
    class ConsoleTurnMenu {
        private ConsoleUi ui = ConsoleUi.getInstance();
        private Game game = null;
        
        public ConsoleTurnMenu(Game game) {
            this.game = game;
        }

        
        public void playerPlayTurn() {
            bool turnOver = false;
            while (! turnOver) {
                char c = this.promptPlayerTurn();
                if (c == 'L' || c == 'l') {
                    this.launchTroops();
                } else if (c == 'O' || c == 'o') {
                    this.printOwnedPlanets();
                } else if (c == 'I' || c == 'i') {
                    this.inspect();
                } else if (c == 'C' || c == 'c') {
                    this.calculateDistance();
                } else if (c == 'E' || c == 'e') {
                    turnOver = true;
                } else if (c == 'Q' || c == 'q') {
                    Player player = game.getCurrentPlayer();
                    player.setInActive();
                    turnOver = true;
                }
            }
            game.endTurn();
        }

        private void inspect() {
            Galaxy gal = game.getGalaxy();
            char planetName = this.promptInspect();
            Planet planet = gal.getPlanet(planetName);
            Player owner = planet.getOwner();
            String ownerName = null;
            if (owner != null) {
                ownerName = owner.getName();
            } else {
                ownerName = "Nobody";
            }
            String location = "(" + planet.getXCoordinate() + ", " + 
                planet.getYCoordinate() + ")";
            int troops = planet.getTroops();
            int production = planet.getProduction();
            String output = planetName + ":  " + location + "; owner=" + 
                ownerName;
            Player player = game.getCurrentPlayer();
            if (player.Equals(owner)) {
                output = output + "; production=" + production + "; troops=" +
                    troops;
            }
            ui.clearLine();
            ConsoleEx.WriteAt(0, 24, output);
            char c = ConsoleEx.ReadChar();
        }
        
        private char promptInspect() {
            char c = this.promptPlanet("Inspect?  ");
            return c;
        }

        private char promptTo() {
            char c = this.promptPlanet("To?  ");
            return c;
        }
        
        private char promptFrom() {
            char c = this.promptPlanet("From?  ");
            return c;
        }
            
        private char promptPlanet(String prompt) {
            bool validOption = false;
            ui.clearLine();
            ConsoleEx.CursorX = 0;
            ConsoleEx.CursorY = 24;
            char c = '0';
            while (! validOption) {
                ConsoleEx.WriteAt(0, 24, prompt);
                c = ConsoleEx.ReadChar();
                int ascii = (int)c;
                if ((ascii >= 65 && ascii <= 90) ||
                    (ascii >= 97 && ascii <= 122)) {
                    validOption = true;
                }
            }
            return c;
        }
        
        private void printOwnedPlanets() {
            ui.clearLine();
            Player player = game.getCurrentPlayer();
            String output = "Planets Owned:  ";
            ArrayList planets = player.getOwnedPlanets();
            IEnumerator enumerator = planets.GetEnumerator();
            while (enumerator.MoveNext()) {
                Planet planet = (Planet)enumerator.Current;
                output = output + planet.getName() + " ";
            }
            ConsoleEx.WriteAt(0, 24, output);
            char c = ConsoleEx.ReadChar();
        }
        
        private void calculateDistance() {
            Galaxy gal = game.getGalaxy();
            char from = this.promptFrom();
            Planet fromPlanet = gal.getPlanet(from);
            char to = this.promptTo();
            Planet toPlanet = gal.getPlanet(to);
            float distance = gal.calculateDistance(fromPlanet, toPlanet);
            float now = game.getGameYear();
            float arrival = now + distance/Launch.SPEED;
            String output = "The distance from " + from + " to " + to + 
                " is " + distance + ".  Arrival date would be " + arrival + ".";
            ui.clearLine();
            ConsoleEx.WriteAt(0, 24, output);
            char c = ConsoleEx.ReadChar();
        }

        private void launchTroops() {
            Galaxy gal = game.getGalaxy();
            char from = this.promptFrom();
            Planet fromPlanet = gal.getPlanet(from);
            char to = this.promptTo();
            Planet toPlanet = gal.getPlanet(to);
            int troops = this.promptPlanetTroops(fromPlanet);
            game.launchTroops(fromPlanet, toPlanet, troops);
        }        
        
        private int promptPlanetTroops(Planet planet) {
            int troops = -1;
            int maxTroops = planet.getTroops();
            String input = null;
            while (troops < 0 || troops > maxTroops) {
                ui.clearLine();
                ConsoleEx.CursorX = 0;
                ConsoleEx.CursorY = 24;
                String prompt = "Troops?  ";
                if (input != null) {
                    prompt = "Error with input, " + input + ".  " + prompt;
                }
                Console.Write(prompt);
                input = ui.readLineNoEcho();
                try {
                    troops = Int16.Parse(input);
                } catch(Exception e) {
                    e.Equals(e);
                    troops = -1;
                }
            }
            return troops;
        }
        
        private char promptPlayerTurn() {
            ui.clearLine();
            bool validOption = false;
            ConsoleEx.CursorX = 0;
            ConsoleEx.CursorY = 24;
            char c = '0';
            while (! validOption) {
                ConsoleEx.WriteAt(0, 24, 
                    "(L) Launch  (O) Owned  " +
                    "(I) Inspect  (C) Distance  " + 
                    "(E) End Turn  (Q) Quit:  ");
                c = ConsoleEx.ReadChar();
                if (c == 'L' || c == 'l' || c == 'O' || c == 'o' ||
                    c == 'I' || c == 'i' || c == 'C' || c == 'c' ||
                    c == 'Q' || c == 'q' || c == 'E' || c == 'e') {
                    validOption = true;
                }
            }
            return c;
        }

    }
}
