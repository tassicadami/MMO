using Palmmedia.ReportGenerator.Core.Common;
using System;
using System.Text;
using System.Text.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;


public class Test : MonoBehaviour
{
    public Data data;
    /*public void test()
    {
        Debug.Log(data.AllItems[0].Type);
    }
    public class _Item
    {
        public int ID;
        public string name;
        public int MaxStack;
        public Sprite Sprite;
        public GameObject Reference;
        public TypeItem Type;
    }
    [System.Serializable]
    public class Items_
    {
        public List<Item> Torch;
        public List<Item> Torch2;
    }
    
    [System.Serializable]
    public class Syr
    {
        public _Item Torch;
        
    }
    public void DeSerializersJson()
    {
        string fileName = "Assets/Yaml_Files/testJson.json";
        using FileStream openStream = File.OpenRead(fileName);
        var object_ = JsonUtility.FromJson<Syr>(fileName);
        
        Debug.Log($"ID: {object_.Torch.ID}");
        Debug.Log($"name: {object_.Torch.name}");
        Debug.Log($"MaxStack: {object_.Torch.MaxStack}");
    }
    public void DeSerializersYml()
    { 
        var deSerializer = new DeserializerBuilder().Build();
        string path = Path.Combine("Assets/Yaml_Files/", "test.yml");
        var reader = new StreamReader(path);
        var object_ = deSerializer.Deserialize<Syr>(reader);
        Debug.Log($"{object_.Torch.ID}\n{object_.Torch.name}\n{object_.Torch.MaxStack}\n{object_.Torch.Sprite}\n{object_.Torch.Reference}\n{object_.Torch.Type}\n");
        
    }
    public void SerializersYml()
    {
        Syr syr = new Syr()
        {
            Torch = { name = "ad",ID=0,MaxStack=10,
                Reference =Resources.Load<GameObject>("Assets/Prefabs/Items/Torcher/Torcher.obj"),
                Sprite = Resources.Load<Sprite>("Assets/Prefabs/Items/Torcher/TorcherSprite.png"),
                Type = (TypeItem)0}
        };
        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();
        var yml = serializer.Serialize(syr);
        string path = Path.Combine("Assets/Yaml_Files/", "test.yml");
        File.WriteAllText(path, yml+ File.ReadAllText(path));
        
        Debug.Log(File.ReadAllText(path));
        
    }*/

    
}
