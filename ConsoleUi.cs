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
    class ConsoleUi {
        private static ConsoleUi consoleUi;
        private Queue msgQueue; 
        
        private ConsoleUi() {
            msgQueue = new Queue();            
        }

        public static ConsoleUi getInstance() {
            if (consoleUi == null) {
                consoleUi = new ConsoleUi();
            }
            return consoleUi;
        }
        
        public void drawGalaxy(Galaxy gal) {
            ConsoleEx.Clear();
            Planet[] planets = gal.getPlanets();
            int maxX = gal.getMaxX();
            int maxY = gal.getMaxY();
            float xDiv = maxX / 80;
            float yDiv = maxY / 24;

            for (int i=0; i < planets.Length; i++) {
                char c = planets[i].getCharName();
                int x = planets[i].getXCoordinate();
                int y = planets[i].getYCoordinate(); 

                // Available console screen coordinates (0,0) to (79, 23)
                int row = (int)(Math.Floor(y / yDiv));
                if (row > 23) {
                    row = 23;
                }
                if (row < 0) {
                    row = 0;
                }
                int col = (int)(Math.Floor(x / xDiv));
                if (col > 79) {
                    col = 79;
                }
                if (col < 0) {
                    col = 0;
                }

                String name = "" + c;
                //Console.Write(name + ":  " + col + ", " + row + "\n");
                ConsoleEx.WriteAt(col, row, name);
            }
            ConsoleEx.CursorX = 0;
            ConsoleEx.CursorY = 24;
        }

        
        public void pause() {
            char c = ConsoleEx.ReadChar();
        }
        
        public String readLine() {
            String input = "";
            char c = ConsoleEx.ReadChar();
            while ((int)c != 10 && (int)c != 13) {
                ConsoleEx.WriteAt(ConsoleEx.CursorX, ConsoleEx.CursorY, ""+c);
                input = input + c;
                c = ConsoleEx.ReadChar();
            }
            return input;
        }

        public String readLineNoEcho() {
            String input = "";
            char c = ConsoleEx.ReadChar();
            while ((int)c != 10 && (int)c != 13) {
                input = input + c;
                c = ConsoleEx.ReadChar();
            }
            return input;
        }

        public void clearLine(int line) {
            ConsoleEx.WriteAt(0, line, "                                                                               ");
        }

        public void clearLine() {
            this.clearLine(24);
        }
     
        public void queueMessage(String message) {
            msgQueue.Enqueue(message);
        }

        public bool isQueueEmpty() {
            bool empty = true;
            if (msgQueue.Count > 0) {
                empty = false;
            }
            return empty;
        }
        
        public void writeMessage(String message) {
            this.clearLine();
            ConsoleEx.WriteAt(0, 24, message);
        }
        
        public void processMsgQueue() {
            while (msgQueue.Count > 0) {
                String message = (String)msgQueue.Dequeue();
                this.clearLine();
                ConsoleEx.WriteAt(0, 24, message);
                char c = ConsoleEx.ReadChar();
            }
        }
        
    }
}
