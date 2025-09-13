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
    public interface IGameHandler {
		//void setupGame();
		void galaxyCreated(Galaxy gal);
		void gameStarted();
		void turnStarted(Player player);
		void turnEnded(Player player);
		void yearEnded();		
		void playerGone(Player player);
		void gameEnded();
		
		ILaunchHandler getLaunchHandler();
    }
}
