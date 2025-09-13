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
using System.Collections;

namespace universe {
    class ConsoleGameMenu {
        private ConsoleUi ui = ConsoleUi.getInstance();
        private Game game;
        
        public ConsoleGameMenu(Game game) {
            this.game = game;
        }

        
        public void setupGame() {
            bool startGame = false;
            while (! startGame) {
                char c = this.promptNewGameMenu();
                if (c == 'S' || c == 's') {
                    startGame = true;
                } else if (c == 'G' || c == 'g') {
                    game.generateGalaxy();
                } else if (c == 'C' || c == 'c') {
                    Player player = new Player();
                    player.setComputer();
                    String name = this.promptPlayerName();
                    player.setName(name);
                    game.addPlayer(player);
                } else if (c == 'H' || c == 'h') {
                    Player player = new Player();
                    player.setHuman();
                    String name = this.promptPlayerName();
                    player.setName(name);
                    game.addPlayer(player);                    
                }
            }
            game.startGame();
        }

        private char promptNewGameMenu() {
            bool validOption = false;
            ui.clearLine();
            ConsoleEx.CursorX = 0;
            ConsoleEx.CursorY = 24;
            char c = '0';
            while (! validOption) {
                ConsoleEx.WriteAt(0, 24, 
                    "(H) Add Human  (C) Add Computer  " +
                    "(G) Generate Galaxy  (S) Start Game:  ");
                c = ConsoleEx.ReadChar();
                if (c == 'H' || c == 'C' || c == 'G' || c == 'S' ||
                    c == 'h' || c == 'c' || c == 'g' || c == 's' ) {
                    validOption = true;
                }
            }
            return c;
        }

        
        private String promptPlayerName() {
            ConsoleEx.Clear();            
            String name = null;
            ConsoleEx.CursorX = 0;
            ConsoleEx.CursorY = 24;
            Console.Write("Player Name?  ");
            name = ui.readLine();
            ui.clearLine();
            return name;
        }
        
    }
}
