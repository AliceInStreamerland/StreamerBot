using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    //ElevenLabs
    const string audioFile = @"G:\clax_voice.mp3";

    //Other
    const string memoryPath = @"G:\Clax_memory";
    const int maxMemory = 10;

    public bool Execute()
    {
        if (!CPH.ObsIsStreaming())
            return true;

        var m = CPH.TwitchGetExtendedUserInfoByLogin("aliceinstreamerland");

        var lastMessageDate = GetLastMessageDate();
        var lastFunFactDate = GetLastFunFactDate();
        bool chatQuiet = (DateTime.Now - lastMessageDate).TotalMinutes >= 10;
        bool funFactReady =
            lastFunFactDate == default(DateTime)
            || (DateTime.Now - lastFunFactDate).TotalMinutes >= 15;
        if (chatQuiet && funFactReady)
        {
            var memory = new List<JObject>();
            memory.Add(
                JObject.FromObject(
                    new
                    {
                        role = "user",
                        content = $"Say something unhinged and silly. Maybe something about {m.Game}.",
                    }
                )
            );
            string claxReply = AskClaude(memory);
            CPH.SendMessage(claxReply);
            TTS(claxReply);
            SetLastFunFactDate();
        }

        return true;
    }

    private DateTime GetLastMessageDate()
    {
        return CPH.GetGlobalVar<DateTime>("lastMessageDate", true);
    }

    private DateTime GetLastFunFactDate()
    {
        return CPH.GetGlobalVar<DateTime>("lastFunFactDate", true);
    }

    private void SetLastFunFactDate()
    {
        CPH.SetGlobalVar("lastFunFactDate", DateTime.Now, true);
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
}
