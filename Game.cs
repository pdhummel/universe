/*
 * Created by SharpDevelop.
 * User: Paul
 * Date: 10/17/2004
 * Time: 11:09 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
    
using System;
using System.Threading;

namespace universe {

    /// <summary>
    /// Description of Class1.
    /// </summary>
    public class Game {
        private static Random rand = new Random();        
        private System.Collections.Queue launchQueue;        
        private float gameYear = 0;
        private int currentPlayer = 0;
        private System.Collections.ArrayList players;
        private Galaxy galaxy;
        private System.Collections.ArrayList handlers;
        private bool gameOver = false;
        private bool turnEnded = false;

        public static Random getRandom() {
            return rand;
        }
        
        public Game() {
            launchQueue = new System.Collections.Queue();
            players = new System.Collections.ArrayList();
            handlers = new System.Collections.ArrayList();
            galaxy = new Galaxy();
        }
     
        
        public Player getCurrentPlayer() {
            Array array = players.ToArray();
            Player player = (Player)array.GetValue(currentPlayer);
            return player;
        }
        
        public float getGameYear() {
            return gameYear;
        }
        
        public Galaxy getGalaxy() {
            return galaxy;
        }
        
        // Games must be setup and started by the user interface.
        public void startGame() {
            galaxy.assignHomeWorlds(players);
            ThreadStart ts = new ThreadStart(this.playGame);
            Thread t = new Thread(ts);
            System.Collections.IEnumerator enumerator = handlers.GetEnumerator();
            while (enumerator.MoveNext()) {
                IGameHandler handler = (IGameHandler)enumerator.Current;
                handler.gameStarted();
            }
            t.Start();            
        }


        private void startTurn() {
            turnEnded = false;
            
            Player player = this.getCurrentPlayer();
            if (player.isActive()) {
                System.Collections.IEnumerator enumerator = handlers.GetEnumerator();
                while (enumerator.MoveNext()) {
                    IGameHandler handler = (IGameHandler)enumerator.Current;
                    handler.turnStarted(player);
                }
            } else {
                this.endTurn();
            }
        }

        private void endYear() {
            galaxy.addProduction();
            gameYear = (float)Math.Round((double)gameYear);
            currentPlayer = 0;
            System.Collections.IEnumerator enumerator = handlers.GetEnumerator();
            while (enumerator.MoveNext()) {
                IGameHandler handler = (IGameHandler)enumerator.Current;
                handler.yearEnded();
            }
        }
        
        // Turns are ended from the user interface.
        public void endTurn() {
            float numberOfPlayers = (float)players.Count;
            float turnIncrement = 1 / numberOfPlayers;
            this.gameYear = gameYear + turnIncrement;
            Player playerWhoseTurnEnded = this.getCurrentPlayer();
            if (currentPlayer == numberOfPlayers-1) {
                this.endYear();
            } else {
                currentPlayer = currentPlayer + 1;
            }
            System.Collections.IEnumerator enumerator = handlers.GetEnumerator();
            while (enumerator.MoveNext()) {
                IGameHandler handler = (IGameHandler)enumerator.Current;
                handler.turnEnded(playerWhoseTurnEnded);
            }
            turnEnded = true;
        }
        
        private void endGame() {
            System.Collections.IEnumerator enumerator = handlers.GetEnumerator();
            while (enumerator.MoveNext()) {
                IGameHandler handler = (IGameHandler)enumerator.Current;
                handler.gameEnded();
            }
        }
        
        private void checkToEndGame() {
            Array array = players.ToArray();
            int numberOfPlayers = players.Count;
            int inActive = 0;
            for (int i=0; i<numberOfPlayers; i++) {
                Player player = (Player)array.GetValue(i);
                if (! player.isActive()) {
                    inActive = inActive + 1;
                }
            }
            if (inActive == numberOfPlayers) {
                gameOver = true;
            }
        }
        
        private void playGame() {
            while (! gameOver) {
                this.processQueue();
                this.checkToEndGame();                
                if (! gameOver) {
                    this.startTurn();
                    while (! turnEnded) {
                        Thread.Sleep(100);
                    }
                }
            }
            this.endGame();
        }
        
        // Galaxy generation is initiated from the UI.        
        public void generateGalaxy() {
            galaxy.generateGalaxy();
            System.Collections.IEnumerator enumerator = handlers.GetEnumerator();
            while (enumerator.MoveNext()) {
                IGameHandler handler = (IGameHandler)enumerator.Current;
                handler.galaxyCreated(galaxy);
            }
        }

        // Players are added from the UI.
        public void addPlayer(Player player) {
            players.Add(player);
        }
        
        public void addHandler(IGameHandler handler) {
            handlers.Add(handler);
        }
        
        public void launchTroops(Planet from, Planet to, int troops) {
            float distance = galaxy.calculateDistance(from, to);
            float now = this.getGameYear();
            float arrival = now + distance/Launch.SPEED;
            Player owner = from.getOwner();
            from.addTroops(-troops);
            Launch launch = new Launch(from, to, troops, owner, now, arrival);
            launchQueue.Enqueue(launch);
            
            System.Collections.IEnumerator enumerator = handlers.GetEnumerator();
            while (enumerator.MoveNext()) {
                IGameHandler handler = (IGameHandler)enumerator.Current;
                ILaunchHandler launchHandler = handler.getLaunchHandler();
                launch.addHandler(launchHandler);
                launchHandler.launchSent(launch);
            }
        }
        
        private void processQueue() {
            bool arrivals = false;
            Launch launch = null;
            if (launchQueue.Count > 0) {
                launch = (Launch)launchQueue.Peek();
                if (launch.getArrivalDate() <= gameYear) {
                    arrivals = true;
                }
            }
            while (arrivals) {
                arrivals = false;
                launch = (Launch)launchQueue.Dequeue();
                launch.launchArrived();
                
                if (launchQueue.Count > 0) {
                    launch = (Launch)launchQueue.Peek();
                    if (launch.getArrivalDate() <= gameYear) {
                        arrivals = true;
                    }
                }
            }
        }
        
        
        
    }
}
