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
    class ConsoleGameHandler : IGameHandler {

        private Game game = null;
        private bool exit = false;
        private bool startTurn = false;
        private ConsoleUi ui = ConsoleUi.getInstance();
        private ILaunchHandler launchHandler = new ConsoleLaunchHandler();
        
        public ConsoleGameHandler(Game game) {
            this.game = game;
            game.addHandler(this);
        }

        public void galaxyCreated(Galaxy gal) {
            ui.drawGalaxy(gal);
        }
        
        public void turnStarted(Player player) {
            String status = player.getName() + ", year=" + game.getGameYear();
            ui.queueMessage(status);
            startTurn = true;
        }

        public void gameEnded() {
            ui.queueMessage("The game is over");
            exit = true;
        }
        
        public ILaunchHandler getLaunchHandler() {
            return launchHandler;
        }
        
        public void gameStarted() {}        
        public void turnEnded(Player player) {}
        public void yearEnded() {}
        public void playerGone(Player player) {}
        
        public void playGame() {
            ConsoleGameMenu gameMenu = new ConsoleGameMenu(game);
            gameMenu.setupGame();
            while (! exit) {
                ui.processMsgQueue();
                while (! startTurn && !exit) {
                    ui.processMsgQueue();
                    Thread.Sleep(100);
                }
                ui.processMsgQueue();
                if (!exit) {
                    this.playTurn();
                }
            }
            ui.processMsgQueue();
        }

        private void playTurn() {
            startTurn = false;
            ConsoleTurnMenu turnMenu = new ConsoleTurnMenu(game);
            turnMenu.playerPlayTurn();
        }
        
        


    }
}
