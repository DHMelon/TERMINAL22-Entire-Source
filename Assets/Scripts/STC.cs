using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class STC : MonoBehaviour // Static terminal commands
{
   public static string[] suggestionONE = new[]{ "hint", "quit-game", "crack", "device", "connect", 
      "disconnect", "network", "view", "play", "exit", "filescan", "save", "savedpasswords", "clear", "help", "echo"};
   
   public static string[] suggestionONEdeepSYSTEM = new[]
   {
      "neuralnode", "connect", "neuralscan", "disconnect", "memoryscan",
      "help", "play", "view", "clear", "save", "quit-game"
   };
   
   public static string suggestComplete(string input)
   {
      var allSet = input.Split(" ");
      if(input.Length >= 2 && !terminal.inFile)
      {
         input = input.Substring(1, input.Length - 1);
         if (input.Length >= 1)
         {
            var SUGGESTION_FINAL = suggestionONE;
            if (dataPASS.deepSYSTEM)
            {
               SUGGESTION_FINAL = suggestionONEdeepSYSTEM;
            }
            
            bool skipLengthLimit = false;
            if (allSet.Length == 2)
            {
               skipLengthLimit = true;
               if (allSet[1].Length >= 1)
               {
                  skipLengthLimit = false;
               }
               
               SUGGESTION_FINAL = new[] { "device scan", "device info", 
                  "device connect", "network scan", "network switch", "network current",
               };
               
               if(dataPASS.deepSYSTEM)
               {
                  SUGGESTION_FINAL = new[] { "neuralnode scan", "neuralnode info",
                     "neuralnode connect" };
               }

               if (GameObject.Find("TERMINAL22").GetComponent<terminal>().connectedTo != null) //Special shit
               {
                  var first_ = allSet[0].Replace(">", "");
                  switch (allSet[0])
                  {
                     case ">view":
                        SUGGESTION_FINAL = fileFETCH(first_ + " ", 0);
                        break;
                     case ">play":
                        SUGGESTION_FINAL = fileFETCH(first_ + " ", 1);
                        break;
                  }
               }
               else
               {
                  var first_ = allSet[0].Replace(">", "");
                  switch (allSet[0])
                  {
                     case ">crack":
                     case ">connect":
                        SUGGESTION_FINAL = networkAutoCorrect(first_ + " ");
                        break;
                  }
               }
            }
            else if (allSet.Length == 3)
            {
               if (GameObject.Find("TERMINAL22").GetComponent<terminal>().connectedTo == null) //Special shit
               {
                  var first_ = allSet[0].Replace(">", "") + " " + allSet[1];
                  switch (first_)
                  {
                     case "device connect":
                        SUGGESTION_FINAL = networkAutoCorrect(first_ + " ");
                        break;
                  }
               }
            }
            
            if(!skipLengthLimit)
            {
               foreach (var x in SUGGESTION_FINAL)
               {
                  if (x.Length > input.Length && input == x[..(input.Length)])
                  {
                     return x;
                  }
               }
            }
            
         }
      }
      else if (terminal.inFile)
      {
         return "exit";
      }
      
      if (GameObject.Find("TERMINAL22").GetComponent<terminal>().attemptingConnection)
      {
         return checkSavedPasswords();
      }
      
      return null;
   }

   private static string checkSavedPasswords()
   {
      try
      {
         string path = Path.Combine(Application.persistentDataPath, "savedPasswords.json");
         string content = File.ReadAllText(path);
         var allPasswordsWithName = content.Split(" ");
         npcPC connectingTo = GameObject.Find("TERMINAL22").GetComponent<terminal>().connectedTo;
         foreach (var x in allPasswordsWithName)
         {
            var split_format = x.Split(":");
            if (split_format[0] == connectingTo.name)
            {
               return split_format[1];
            }
         }
         
      }
      catch (Exception e)
      {
         return null;
      }

      return null;
   }

   private static string[] networkAutoCorrect(string prev)
   {
      var allNetworkDevices = 
         GameObject.Find("TERMINAL22").GetComponent<terminal>().networkGetDevices();
      List<string> str = new List<string>();
      foreach (var VARIABLE in allNetworkDevices)
      {
         str.Add(prev + VARIABLE.name);
      }

      return str.ToArray();
   }
   
   private static string[] fileFETCH(string prev, int id = 0)
   {
      var x = GameObject.Find("TERMINAL22").GetComponent<terminal>().connectedTo;
      List<string> str = new List<string>();
      switch (id)
      {
         case 0: //text files
            foreach (var VARIABLE in x.textFiles)
            {
               if (!VARIABLE.name.Contains("[HIDDEN]"))
               {
                  str.Add(prev + VARIABLE.name);
               }
            }
            break;
         case 1: // video-audio files
            foreach (var VARIABLE in x.videoFiles)
            {
               if (!VARIABLE.name.Contains("[HIDDEN]"))
               {
                  str.Add(prev + VARIABLE.name);
               }
            }
            foreach (var VARIABLE in x.audioFiles)
            {
               if (!VARIABLE.name.Contains("[HIDDEN]"))
               {
                  str.Add(prev + VARIABLE.name);
               }
            }
            break;
      }
      
      return str.ToArray();
   }
   
   public static string jibberishGenerate(string mode)
   {
      string[] generated = null;
      
      switch (mode)
      {
         case "video":
            generated = new string[]
            {
               "\n\n>Launching the engine#221...",
               "Engine#221 core process started.",
               "Engine#221 engine v2.332.39 launched sucessfully.",
               "Frame buffer loading...",
               "Buffer load completed.",
               "Frame aspect processing...",
            };
            break;
      }

      return String.Join("\n\n>", generated);
   }

   public static IEnumerator glitchText(float doAfter, float stay, string toGlitch)
   {
      yield return new WaitForSeconds(doAfter);
      GameObject.Find("text").GetComponent<Text>().text = toGlitch;
      yield return new WaitForSeconds(stay);
      GameObject.Find("text").GetComponent<Text>().text = GameObject.Find("textManager").GetComponent<textEngine>().targetText;
   }

   private static bool releaseTEXT = false;
   public static IEnumerator bigTextGlitch(float doAfter, float stay, string toGlitch, bool doNotKill=false)
   {
      yield return new WaitForSeconds(doAfter);

      var x = GameObject.Find("textManager");
      if (x != null)
      {
         x.GetComponents<AudioSource>()[2].Play();
      }
      
      var overlay = GameObject.Find("OVERLAY").GetComponent<Image>();
      var textLmao = GameObject.Find("TEXT_LARGE").GetComponent<Text>();
      yield return new WaitUntil(() => textLmao.enabled == false || releaseTEXT);
      releaseTEXT = false;
      glitchBegin();

      //dataPASS.activeMusicHandle.GetComponent<musicProgress>().frameMute();
      textLmao.text = toGlitch;
      textLmao.enabled = true;
      overlay.enabled = true;
      yield return new WaitForSeconds(stay);
      if (x != null)
      {
         x.GetComponents<AudioSource>()[2].Stop();
      }
      
      if(!doNotKill)
      {
         overlay.enabled = false;
         textLmao.enabled = false;
         textLmao.text = "";
         glitchEnd();
         if (toGlitch == "IT WAS ALL YOUR FAULT.")
         {
            textCommands.switchMusic("deepSystem");
         }
         
         //dataPASS.activeMusicHandle.GetComponent<musicProgress>().unmuteFrame();

      }
      releaseTEXT = true;
   }

   public static IEnumerator glitchChange(float doAt, float stayFor, string changeTo, string changeBack)
   {
      var textLmao = GameObject.Find("TEXT_LARGE").GetComponent<Text>();
      yield return new WaitForSeconds(doAt);
      textLmao.text = changeTo;
      yield return new WaitForSeconds(stayFor);
      textLmao.text = changeBack;
   }

   public static void glitchBegin() //Defaults: 0.002 111
   {
      GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>().flickeringStrength = 10;
      GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>().flickeringCycle = 250; 
   }

   public static void glitchEnd() //Defaults: 0.002 111
   {
      GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>().flickeringStrength = 0.002f;
      GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>().flickeringCycle = 111;
   }

   public static string formatTime(float totalTime)
   {
      int hours = (int) (totalTime / 60 / 60);
      int minutes = (int) ((totalTime - hours * 60 * 60) / 60);
      int seconds = (int)((totalTime - (hours * 60 * 60) - (minutes * 60)));

      var sHour = hours.ToString();
      var sMinute = minutes.ToString();
      var sSecond = seconds.ToString();

      if (sHour.Length < 2) sHour = "0" + sHour;
      if (sMinute.Length < 2) sMinute = "0" + sMinute;
      if (sSecond.Length < 2) sSecond = "0" + sSecond;
      
      
      return sHour + ":" + sMinute + ":" + sSecond;
   }

   public static IEnumerator brokeIn(string loadScene = "mainGame")
   {
      CRTPostEffecter crt = GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>();
      if(crt != null)
      {
         crt.flickeringStrength = 999;
         crt.flickeringCycle = 120;
      }
      yield return new WaitForSeconds(1.0f);
      SceneManager.LoadScene(loadScene);
   }
   
   public static IEnumerator brokeIn(float secondWait, string loadScene = "mainGame")
   {
      CRTPostEffecter crt = GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>();
      crt.flickeringStrength = 999;
      crt.flickeringCycle = 120;
      yield return new WaitForSeconds(secondWait);
      SceneManager.LoadScene(loadScene);
   }
}
