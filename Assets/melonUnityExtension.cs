using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = System.Object;

/// <summary>
/// MelonFunctions offers simple easy ways to manage some Unity components and code.
/// </summary>
public class MelonFunctions
{
    /// <summary>
    /// Dictionary of references of objects for quick access
    /// </summary>
    public static Dictionary<string, GameObject> referenceTree = new Dictionary<string, GameObject>();

    /// <summary>
    /// Automatically gets everything in the scene and creates a reference for it in the reference tree
    /// </summary>
    public static void REFERENCE_ALL()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        List<GameObject> allGameObjects = new List<GameObject>();
        foreach (GameObject go in currentScene.GetRootGameObjects())
        {
            allGameObjects.Add(go);
            addChild(allGameObjects, go.transform);
        }

        foreach (GameObject current in allGameObjects)
        {
            referenceTree.Add(current.name, current);
        }
    }
    
    /// <summary>
    /// Helper function for REFERENCE_ALL, no need to look into it nor any usage for anyone
    /// </summary>
    /// <param name="list">Just don't bother</param>
    /// <param name="parent">Touching any of this</param>
    private static void addChild(List<GameObject> list, Transform parent)
    {
        foreach (Transform child in parent)
        {
            list.Add(child.gameObject);
            addChild(list, child);
        }
    }
    
    /// <summary>
    /// Component data keeper
    /// </summary>
    public static Dictionary<string, Component> componentTree = new Dictionary<string, Component>();

    /// <summary>
    /// Sets a custom reference for the object so you can access it later by using simpler commands.
    /// </summary>
    ///  <param name="objectName">Object name in scene</param>
    /// <param name="customCallName">Name that you want to call this object with</param>
    public static void addReference(string objectName, string customCallName = null)
    {
        referenceTree.Add(customCallName ?? objectName, GameObject.Find(objectName));
    }

    /// <summary>
    /// Delete reference from reference tree.
    /// </summary>
    /// <param name="referenceName">Reference name</param>
    public static void deleteReference(string referenceName)
    {
        referenceTree.Remove(referenceName);
    }
    
    /// <summary>
    /// Sets a custom reference for the component so you can access it later by using simpler commands.
    /// </summary>
    ///  <param name="component_">Component</param>
    /// <param name="customCallName">Name that you want to call this object with</param>
    public static void addComponent(Component component_, string customCallName)
    {
        componentTree.Add(customCallName, component_);
    }

    /// <summary>
    /// Delete reference from component tree.
    /// </summary>
    /// <param name="referenceName">Reference name</param>
    public static void deleteComponent(string referenceName)
    {
        referenceTree.Remove(referenceName);
    }
    
    /// <summary>
    /// Get and change the text component of the object
    /// </summary>
    /// <param name="obj"> Target object </param>
    /// <param name="txt"> New text </param>
    public static void SetText(GameObject obj, string txt="")
    {
        obj.GetComponent<Text>().text = txt;
    }

    /// <summary>
    /// Fetch the text component and return the current text value
    /// </summary>
    /// <returns>Current text value</returns>
    public static string GetText(GameObject obj)
    {
        return obj.GetComponent<Text>().text;
    }

    /// <summary>
    /// This sets a variable to a certain value akin to "=" however if the value you are trying to set this variable is smaller than
    /// the current value it will not set it. This function sets values on an upwards trajectory.
    /// </summary>
    /// <param name="yourVariable"></param>
    /// <param name="value">Value you want give to this variable</param>
    /// <typeparam name="T">INT, FLOAT, DOUBLE. Or it won't work</typeparam>
    public static void setUpwards<T>(ref T yourVariable, T value) where T : IComparable<T>
    {
        try
        {
            if (typeof(T) == typeof(int) || typeof(T) == typeof(float) || typeof(T) == typeof(double))
            {
                double yourVariableConverted = Convert.ToDouble(yourVariable);
                double valueConverted = Convert.ToDouble(value);

                if (valueConverted > yourVariableConverted)
                {
                    yourVariable = (T)Convert.ChangeType(value, typeof(T));
                }
            }
            else
            {
                throw new Exception("Cannot use the function if the value and variable " +
                                    "types are not float int or double");
            }
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }
    }
    
    /// <summary>
    /// Turns raw time in seconds to generic HOUR:MINUTE:SECONDS format
    /// </summary>
    /// <param name="totalTime">Time in seconds</param>
    /// <returns>Formatted time</returns>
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

    /// <summary>
    /// Generate random number with a shared exclusion limit (float)
    /// </summary>
    /// <param name="min">minimum</param>
    /// <param name="max">maximum</param>
    /// <param name="excludeShareLimit">Shared exclusion limit</param>
    /// <returns>Returns the generated number</returns>
    public static float generateRandom(float min, float max, float excludeShareLimit)
    {
        float randomCurrent = UnityEngine.Random.Range(Convert.ToSingle(min), Convert.ToSingle(max));
        while (Math.Abs(randomCurrent) < Convert.ToSingle(excludeShareLimit))
        {
            randomCurrent = UnityEngine.Random.Range(Convert.ToSingle(min), Convert.ToSingle(max));
        }
        return randomCurrent;
    }

    /// <summary>
    /// Generate random number with a shared exclusion limit (int)
    /// </summary>
    /// <param name="min">minimum</param>
    /// <param name="max">maximum</param>
    /// <param name="excludeShareLimit">Shared exclusion limit</param>
    /// <returns>Returns the generated number</returns>
    public static int generateRandom(int min, int max, int excludeShareLimit)
    {
        int randomCurrent = UnityEngine.Random.Range(min, max);
        while (Math.Abs(randomCurrent) < Convert.ToSingle(excludeShareLimit))
        {
            randomCurrent = UnityEngine.Random.Range(min, max);
        }
        return randomCurrent;
    }

    /// <summary>
    /// Allows basic saving functions. Works with OBJECT arrays, turns them into JSON and loads them.
    /// </summary>
    public static class MelonSave
    {
        /// <summary>
        /// Data kept on the save data list is the one that will be written to the save file
        /// </summary>
        private static List<object> saveData = new List<object>();
        
        /// <summary>
        /// Path to process everything save related
        /// </summary>
        private static string pathToSave = Application.persistentDataPath + "save.data";

        
        /// <summary>
        /// Writes the currently kept data on the saveData variable to file
        /// </summary>
        public static void SAVE()
        {
            string data = JsonUtility.ToJson(saveData);
            data = EncryptToBase64(data);
            File.WriteAllText(pathToSave, data);
        }

        /// <summary>
        /// Loads the data from the save file.
        /// </summary>
        /// <returns>Data in the file in a list of objects format.</returns>
        /// <exception cref="FileNotFoundException">Throws when the save file cannot be found</exception>
        public static List<object> LOAD()
        {
            if (!File.Exists(pathToSave)) 
                throw new FileNotFoundException("No save file could be found, try using the SAVE() function first");
            
            string dataRead = File.ReadAllText(pathToSave);
            dataRead = DecryptFromBase64(dataRead);
            return JsonUtility.FromJson<List<object>>(dataRead);
        }
        
        /// <summary>
        /// Change the path of the save file. (Does not move the actual file)
        /// </summary>
        /// <param name="path">New path</param>
        /// <returns>Updated path</returns>
        public static string setSavePath(string path)
        {
            pathToSave = path;
            return path;
        }
        
        /// <summary>
        /// Gets current save file path.
        /// </summary>
        /// <returns>Path</returns>
        public static string getSavePath()
        {
            return pathToSave;
        }
        
        /// <summary>
        /// Add data to the save list (AUTO-CONVERTED TO A RAW OBJECT)
        /// </summary>
        /// <param name="item">ITEM to add</param>
        public static void addData(object item)
        {
            saveData.Add(item);
        }
        
        /// <summary>
        /// Clears the current "To Save" memory.
        /// </summary>
        public static void clearLocalData()
        {
            saveData.Clear();
        }
        
        
        /// <summary>
        /// Saves class and all of class properties into a file
        /// </summary>
        /// <param name="toSave">Class to be saved</param>
        /// <param name="savename">The name that will be given to the file written</param>
        /// <typeparam name="classtype">Class type used accept generic parameter</typeparam>
        /// <returns>Path that the file was saved into</returns>
        public static string saveClass<classtype>(classtype toSave, string savename)
        {
            var allProperties = toSave.GetType().GetProperties();
            var savedObject = new ExpandoObject() as IDictionary<string, Object>;
            
            foreach(var prop in allProperties)
            {
                savedObject.Add(prop.Name, prop.GetValue(toSave));
            }

            string data = JsonUtility.ToJson(savedObject);
            data = EncryptToBase64(data);
            File.WriteAllText(Application.persistentDataPath + "\\" + savename + ".melondata", data);
            return Application.persistentDataPath + "\\" + savename + ".melondata";
        }
    }
    
    /// <summary>
    /// The MelonArray, a special array-like List structure that contains many useful functions to make small things easier.
    /// </summary>
    /// <typeparam name="T">Type of the object contained by the array</typeparam>
    public class MelonArray<T>
    {
        private List<T> data;
        public MelonArray()
        {
            data = new List<T>();
        }
        
        /// <summary>
        /// Get current size of the list.
        /// </summary>
        public int Length => data.Count;
        
        /// <summary>
        /// Simple index based access to values in the array
        /// </summary>
        /// <param name="index">Access Index</param>
        /// <exception cref="IndexOutOfRangeException">Self explanatory</exception>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Length) throw new IndexOutOfRangeException("Index is out of range");
                return data[index];
            }
            set
            {
                if (index < 0 || index >= Length) throw new IndexOutOfRangeException("Index is out of range");
                data[index] = value;
            }
        }
        
        /// <summary>
        /// Add ITEM to the end of Array
        /// </summary>
        /// <param name="item">ITEM</param>
        public void Add(T item)
        {
            data.Add(item);
        }

        /// <summary>
        /// Remove ITEM from the Array
        /// </summary>
        /// <param name="item">ITEM</param>
        public void Remove(T item)
        {
            data.Remove(item);
        }

        /// <summary>
        /// Remove from INDEX
        /// </summary>
        /// <param name="index">INDEX</param>
        /// <exception cref="IndexOutOfRangeException">Index does not exist</exception>
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= data.Count) throw new IndexOutOfRangeException("Index is out of range.");
            data.RemoveAt(index);
        }

        /// <summary>
        /// Cleans the list of any null references
        /// </summary>
        /// <returns>If there was anything removed from the cleaned list</returns>
        public bool clearNullReference()
        {
            var beginData = data;
            var tempClone = new List<T>();
            tempClone.AddRange(data.Where(currentOBJ => currentOBJ != null));
            data = tempClone;
            return data != beginData;
        }

        /// <summary>
        /// Get an array of components from the melonArray if it is an array of GameObjects
        /// </summary>
        /// <param name="type">Type of component you want to get</param>
        /// <returns>The array of components</returns>
        /// <exception cref="InvalidCastException">If it is not an array of GameObjects</exception>
        public Component[] getComponentArray(Type type)
        {
            if (data[0] is GameObject)
            {
                List<Component> mBHV = new List<Component>();
                foreach(T x in data)
                {
                    var objCurrent = (GameObject)(object)x;
                    var comp = objCurrent.GetComponent(type);
                    mBHV.Add(comp);
                }

                return mBHV.ToArray();
            }
            else
            {
                throw new InvalidCastException("You can't fetch components from a non-gameobject array");
            }
        }
        
    }

    /// <summary>
    /// Custom eventTree implementation that allows automatic calls whenever conditions are met!
    /// You can also events by id if you don't want to implement conditional checks.
    /// </summary>
    /// <typeparam name="T">Generic type for keys if you want to call events by id</typeparam>
    public class eventTree<T>
    {
        private Dictionary<T, Action> tree = new Dictionary<T, Action>();
        private MonoBehaviour mb;

        /// <summary>
        /// Adds a reference to the scene to class to allow
        /// certain MonoBehaviour stuff to be called
        /// </summary>
        /// <param name="referenceToScene"></param>
        public eventTree(GameObject referenceToScene)
        {
             this.mb = referenceToScene.GetComponent<MonoBehaviour>();
        }

        /// <summary>
        /// Adds function to event tree with just ID, no conditional event checker.
        /// [NOT COMPLETE - DOES NOT WORK FOR NOW]
        /// </summary>
        /// <param name="id">ID of function for direct calls</param>
        /// <param name="function">Function we want to add</param>
        public void Add(T id, Action function)
        {
            tree.Add(id, function);
        }

        /// <summary>
        /// Adds a function to event tree with ID and conditional that auto-runs
        /// the function if it's met.
        /// </summary>
        /// <param name="id">ID of function for direct calls</param>
        /// <param name="function">Function we want to have</param>
        /// <param name="conditional">Conditional function [LAMBDA, it will probably not work if it's not]</param>
        public void Add(T id, Action function, ref Func<bool> conditional)
        {
            tree.Add(id, function);
            mb.StartCoroutine(scheduleConition(conditional, id));
        }

        IEnumerator scheduleConition(Func<bool> condition, T id)
        {
            yield return new WaitUntil(condition);
            tree[id]();
        }
    }
    
    /// <summary>
    /// Basic encryption to base64, use it for whatever but I added it for the saving feature.
    /// </summary>
    /// <param name="data">String to encrypt</param>
    /// <returns>Encrypted data</returns>
    public static string EncryptToBase64(string data)
    {
        byte[] bytesToEncode = Encoding.UTF8.GetBytes(data);
        string base64String = Convert.ToBase64String(bytesToEncode);
        return base64String;
    }
    
    /// <summary>
    /// Basic decryption from base64, use it for whatever but I added it for the saving feature.
    /// </summary>
    /// <param name="base64Data">string to be decrypted</param>
    /// <returns>decrypted string</returns>
    public static string DecryptFromBase64(string base64Data)
    {
        byte[] bytesToDecode = Convert.FromBase64String(base64Data);
        string decryptedData = Encoding.UTF8.GetString(bytesToDecode);
        return decryptedData;
    }

    /// <summary>
    /// Multiply char in a python style way.
    /// </summary>
    /// <param name="msg">char to multiply</param>
    /// <param name="multiply">the number to multiply by</param>
    /// <returns>Result</returns>
    public static string charMult(char msg, int multiply)
    {
        string build = "";
        for (; multiply > 0; multiply--)
        {
            build += msg;
        }

        return build;
    }

    public static Vector2 normalizeVectorLimited(Vector2 toNormalize, float vectorLimit)
    {
        return toNormalize.normalized * vectorLimit;
    }
    
}