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
        var request = new List<JObject>();

        request.Add(
            JObject.FromObject(
                new
                {
                    role = "user",
                    content = $"There's an ad incoming! Two minute warning for ads! Warn Alice and the chat!",
                }
            )
        );

        string claxReply = AskClaude(request);

        CPH.SendMessage("Clax Says: " + claxReply);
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
        CPH.PlaySound(audioFile, 1.0f);
    }

    private string AskClaude(List<JObject> memory)
    {
        string personality = CPH.GetGlobalVar<string>("personality", true);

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

        string claudeApiKey = CPH.GetGlobalVar<string>("claudeApiKey", true);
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
