using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    //Claude
    const string AIModel = "claude-haiku-4-5-20251001";

    //ElevenLabs
    const string audioFile = @"G:\clax_voice.mp3";
    //Other
    const string memoryPath = @"G:\Clax_memory";
    const int maxMemory = 10;

    public bool Execute()
    {
        string username = args["user"].ToString();
        string question = args["rawInput"].ToString();

        if (username.ToLower() == "aliceinstreamerland")
            username = "alice";

        // Load memory
        var memory = Dedupe(LoadMemory(username));
        memory.Add(
            JObject.FromObject(new { role = "user", content = $"{username} asks: {question}" })
        );

        string claxReply = AskClaude(memory);

        SaveMemory(username, question, claxReply);
        CPH.SendMessage(claxReply);
        TTS(claxReply);
        return true;
    }

    
    private void TTS(string claxReply)
    {
        string elevenKey = CPH.GetGlobalVar<string>("elevenKey", true);
        string voiceId = CPH.GetGlobalVar<string>("voiceId", true);

        // ElevenLabs TTS
        var client = new HttpClient();
        var ttsRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://api.elevenlabs.io/v1/text-to-speech/{voiceId}"
        );
        ttsRequest.Headers.Add("xi-api-key", elevenKey);
        ttsRequest.Content = new StringContent(
            JsonConvert.SerializeObject(
                new
                {
                    text = claxReply,
                    model_id = "eleven_turbo_v2",
                    voice_settings = new { stability = 0.4, similarity_boost = 0.7 },
                }
            ),
            Encoding.UTF8,
            "application/json"
        );
        var ttsResponse = client.SendAsync(ttsRequest).Result;
        byte[] audioBytes = ttsResponse.Content.ReadAsByteArrayAsync().Result;
        File.WriteAllBytes(audioFile, audioBytes);
        ClaxTalk();
        CPH.PlaySound(audioFile, 1.0f);
        int estimatedMs = claxReply.Length * 60; // rough ms per character
        System.Threading.Thread.Sleep(estimatedMs);
        ClaxSilent();
    }

    private void ClaxTalk()
    {
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "ClaxWiggle", true); // show
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "Clax", false); // hide        
    }

    private void ClaxSilent()
    {
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "ClaxWiggle", false); // show
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "Clax", true); // hide  
    }

    private List<JObject> Dedupe(List<JObject> memory)
    {
        // Dedupe
        var seen = new HashSet<string>();
        var deduped = new List<JObject>();
        foreach (var item in memory)
        {
            string key = item.ToString(Formatting.None);
            if (seen.Add(key))
                deduped.Add(item);
        }
        return deduped;
    }

    private string AskClaude(List<JObject> memory)
    {
        string personality = CPH.GetGlobalVar<string>("personality", true);
        string claudeApiKey = CPH.GetGlobalVar<string>("claudeApiKey", true);

        var client = new HttpClient();
        var requestBody = new
        {
            model = AIModel,
            max_tokens = 150,
            system = personality,
            messages = memory,
        };
        var json = JsonConvert.SerializeObject(requestBody);
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.anthropic.com/v1/messages"
        );
        
        request.Headers.Add("x-api-key", claudeApiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = client.SendAsync(request).Result;
        var responseJson = response.Content.ReadAsStringAsync().Result;
        CPH.LogInfo("Clax raw response: " + responseJson);
        JObject responseData = (JObject)JsonConvert.DeserializeObject(responseJson);
        return responseData["content"][0]["text"].ToString();
    }

    private List<JObject> LoadMemory(string username)
    {
        var memory = new List<JObject>();
        string today = DateTime.Now.ToString("MMddyyyy");
        string userFile = $@"{memoryPath}\{username}.txt";
        string todayFile = $@"{memoryPath}\{today}.txt";
        if (File.Exists(userFile))
        {
            var userMemory =
                JsonConvert.DeserializeObject<List<JObject>>(File.ReadAllText(userFile))
                ?? new List<JObject>();
            memory.AddRange(userMemory);
        }

        if (File.Exists(todayFile))
        {
            var todayMemory =
                JsonConvert.DeserializeObject<List<JObject>>(File.ReadAllText(todayFile))
                ?? new List<JObject>();
            memory.AddRange(todayMemory);
        }

        return memory;
    }

    private void SaveMemory(string username, string question, string claxReply)
    {
        var userMessage = JObject.FromObject(
            new { role = "user", content = $"{username} asks: {question}" }
        );
        var claxMessage = JObject.FromObject(new { role = "assistant", content = claxReply });

        string today = DateTime.Now.ToString("MMddyyyy");
        string userFile = $@"{memoryPath}\{username}.txt";
        string todayFile = $@"{memoryPath}\{today}.txt";
        // Load existing
        var userMemory = File.Exists(userFile)
            ? JsonConvert.DeserializeObject<List<JObject>>(File.ReadAllText(userFile))
                ?? new List<JObject>()
            : new List<JObject>();
        var todayMemory = File.Exists(todayFile)
            ? JsonConvert.DeserializeObject<List<JObject>>(File.ReadAllText(todayFile))
                ?? new List<JObject>()
            : new List<JObject>();
        // Add both messages
        userMemory.Add(userMessage);
        userMemory.Add(claxMessage);
        todayMemory.Add(userMessage);
        todayMemory.Add(claxMessage);
        // Trim
        while (userMemory.Count > maxMemory * 2)
            userMemory.RemoveAt(0);
        while (todayMemory.Count > maxMemory * 2)
            todayMemory.RemoveAt(0);
        // Write
        Directory.CreateDirectory(memoryPath);
        File.WriteAllText(userFile, JsonConvert.SerializeObject(userMemory));
        File.WriteAllText(todayFile, JsonConvert.SerializeObject(todayMemory));
    }
}
