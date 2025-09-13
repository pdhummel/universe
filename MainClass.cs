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

namespace universe {
    class MainClass {
        public static void Main(string[] args) {
            Game game = new Game();
            
            ConsoleGameHandler gameHandler = new ConsoleGameHandler(game);
            gameHandler.playGame();
            
        }
    }
}
