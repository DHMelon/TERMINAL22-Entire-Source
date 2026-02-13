using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class loadingBar : MonoBehaviour
{
   public int targetLength = 100;
   
   [HideInInspector]
   public char unloaded = '-';
   public char loaded = '█';

   public int progress = 0;

   private Text txt;
   private Random rnd;

   public bool debugMode = true;

   private void Start()
   {
      playerEngine.lockInput = true;
      
      rnd = new Random();
      
      txt = GetComponentInChildren<Text>();
      txt.text = "";
      for (int x = 0; x < targetLength / 5; x++)
      {
         txt.text += unloaded;
      }
      
      if (dataPASS.deepSYSTEM)
      {
         txt.color = Color.black;
         GetComponent<Image>().color = Color.white;
      }
      
      if(debugMode)
      {
         StartCoroutine(loadLaunch(2.5f, failPoint:-1));
      }
      
   }

   public IEnumerator loadLaunch(float targetTime, int failPoint=-1)
   {
      var targetIndex = GameObject.Find("OVERLAY").transform.GetSiblingIndex();
      this.transform.SetSiblingIndex(targetIndex);
      
      float[] timers = new float[targetLength/5];
      for(int x = 0; x < timers.Length; x++)
      {
         timers[x] = targetTime / timers.Length;
      }
      
      for (int x = 1; x < timers.Length; x+=2) // This is to keep the load time consistent in total but varied everytime
      {
         float loadVariety = (float)rnd.Next((int)(targetTime / timers.Length / 2));
         timers[x] -= loadVariety;
         timers[x - 1] += loadVariety;
      }

      int _index = 0;
      foreach (var ct in timers)
      {
         _index++;
         txt.text = "";
         for (int x = 0; x < _index; x++)
         {
            txt.text += loaded;
         }
         for (int x = 0; x < (targetLength / 5) - _index; x++)
         {
            txt.text += unloaded;
         }

         string _LEFT = txt.text;
         for (int x = 0; x < 5; x++)
         {
            txt.text = _LEFT + " %" + ((_index - 1) * 5 + x + 1);
            yield return new WaitForSeconds(ct/5);
         }
      }

      for (int x = 0; x < 3; x++)
      {
         txt.text = "COMPLETE";
         yield return new WaitForSeconds(0.25f);
         txt.text = "";
         yield return new WaitForSeconds(0.25f);
      }

      var T1 = transform.GetChild(1).GetComponent<RectTransform>();
      var T2 = transform.GetChild(2).GetComponent<RectTransform>();
      
      var resMAX = Screen.currentResolution;

      float divisionPoint = 2.0f;
      
      var xPlus = resMAX.width / divisionPoint;
      var yPlus = resMAX.height / divisionPoint;
      
      playerEngine.lockInput = false;
      Destroy(this.gameObject);
   }
}
