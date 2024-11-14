using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using YamlDotNet.Serialization;

public class Test : MonoBehaviour
{
    public Data data;
    public void test()
    {
        Debug.Log(data.AllItems[0].Type);
    }

    [System.Serializable]
    public class Items_
    {
        public List<Item> Torch;
        public List<Item> Torch2;
    }
    
    public void LoadConfig()
    {
        string path = Path.Combine("Assets/Yaml_Files/", "test.yml");
        if (File.Exists(path))
        {
            var deserializer = new DeserializerBuilder().Build();
            using (var reader = new StreamReader(path))
            {
                
                Items_ config = deserializer.Deserialize<Items_>(reader);
                Debug.Log(config.Torch.Count);
                
                foreach (var item in config.Torch)
                {
                    Debug.Log($"ID{item.ID}");
                    Debug.Log($"Name{item.name}");
                    Debug.Log($"Type{item.Type}");
                }
                
                
            }
        }
        else
        {
            Debug.LogError("Config file not found.\n"+path);
        }
    }
}
