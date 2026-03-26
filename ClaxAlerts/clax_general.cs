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

    public void ClaxTalk()
    {
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "ClaxWiggle", true); // show
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "Clax", false); // hide
    }

    public void ClaxSilent()
    {
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "ClaxWiggle", false); // show
        CPH.ObsSetSourceVisibility("[NS] Generic Things", "Clax", true); // hide
    }

    public void TTS(string claxReply)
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

    public string AskClaude(List<JObject> memory)
    {
        string personality = CPH.GetGlobalVar<string>("personality", true);
        string claudeApiKey = CPH.GetGlobalVar<string>("claudeApiKey", true);
        string aiModel = CPH.GetGlobalVar<string>("aiModel", true);

        var client = new HttpClient();
        var requestBody = new
        {
            model = aiModel,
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
