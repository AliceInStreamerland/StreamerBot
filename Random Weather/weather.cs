using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    private enum WeatherEffect
    {
        Rain,
        Snow,
        Bees,
        Blossoms,
        Leaves,
        Fireflies,
        Butterflies,
        Bubbles,
    }

    public bool Execute()
    {
        string username = args["user"].ToString();

        // Step 1: Start everything at zero/off
        int rain = 0,
            snow = 0,
            blossoms = 0,
            leaves = 0,
            fireflies = 0,
            butterflies = 0,
            bubbles = 0;
        bool lightning = false;
        string bees = "0";

        // Step 2: Pick a random effect and level
        var rng = new Random();
        var effect = (WeatherEffect)rng.Next(0, Enum.GetValues(typeof(WeatherEffect)).Length);
        int level = rng.Next(1, 10); // 1-3, never 0
        if (level >= 1 && level <= 5)
            level = 1;
        else if (level >= 6 && level <= 8)
            level = 2;
        else
            level = 3;

        // Step 3: Apply level to the chosen effect
        switch (effect)
        {
            case WeatherEffect.Rain:
                rain = level;
                lightning = rng.Next(0, 2) == 1; // 50% chance of lightning with rain
                break;
            case WeatherEffect.Snow:
                snow = level;
                break;
            case WeatherEffect.Bees:
                bees = level == 1 ? "cozy" : "chaos";
                CPH.PlaySound(@"G:\snippets\htmls\not-the-bees.mp3", 1.0f);
                break;
            case WeatherEffect.Blossoms:
                blossoms = level;
                break;
            case WeatherEffect.Leaves:
                leaves = level;
                break;
            case WeatherEffect.Fireflies:
                fireflies = level;
                break;
            case WeatherEffect.Butterflies:
                butterflies = level;
                break;
            case WeatherEffect.Bubbles:
                bubbles = level;
                break;
        }

        // Step 4: Write the JSON
        string json =
            $"{{\"snow\":{snow},\"rain\":{rain},\"lightning\":{lightning.ToString().ToLower()},\"bees\":\"{bees}\",\"blossoms\":{blossoms},\"leaves\":{leaves},\"fireflies\":{fireflies},\"butterflies\":{butterflies},\"bubbles\":{bubbles}}}";
        File.WriteAllText(@"G:\snippets\htmls\weathereffects.json", json);

        // Step 5: Show the OBS source, wait for browser to pick up the new JSON
        CPH.Wait(2500);
        CPH.ObsShowSource("[NS] Generic Things", "Weather");

        // Step 6: Clax comments on the weather
        // TODO: pass effect name + level to Clax
        ClaudeWeatherReport(effect, level);

        // Step 7: Wait then hide and reset to blank
        CPH.Wait(60000);
        CPH.ObsHideSource("[NS] Generic Things", "Weather");

        // Reset JSON back to all zeros
        string reset =
            "{\"snow\":0,\"rain\":0,\"lightning\":false,\"bees\":\"0\",\"blossoms\":0,\"leaves\":0,\"fireflies\":0,\"butterflies\":0,\"bubbles\":0}";
        File.WriteAllText(@"G:\snippets\htmls\weathereffects.json", reset);

        return true;
    }

    //Claude
    const string AIModel = "claude-haiku-4-5-20251001";

    private void ClaudeWeatherReport(WeatherEffect effect, int level)
    {
        switch (effect)
        {
            case WeatherEffect.Rain:
                WeatherReport(
                    level == 1 ? "Drizzle"
                    : level == 2 ? "Light Rain"
                    : "Rain"
                );
                return;
            case WeatherEffect.Snow:
                WeatherReport(
                    level == 1 ? "Snow Flurries"
                    : level == 2 ? "Light Snow"
                    : "Snow"
                );
                return;
            case WeatherEffect.Bees:
                BeesReport(level);
                return;
            case WeatherEffect.Blossoms:
                AutumnReport(
                    level == 1 ? "Pretty Flowers"
                    : level == 2 ? "Pretty Flowers"
                    : "Pretty Flowers"
                );
                return;
            case WeatherEffect.Leaves:
                AutumnReport(
                    level == 1 ? "Pretty Leaves"
                    : level == 2 ? "Pretty Leaves"
                    : "Pretty Leaves"
                );
                return;
            case WeatherEffect.Fireflies:
                BugsReport(
                    level == 1 ? "Pretty Fireflies"
                    : level == 2 ? "Pretty Fireflies"
                    : "Pretty Fireflies"
                );
                return;
            case WeatherEffect.Butterflies:
                BugsReport(
                    level == 1 ? " Butterflies"
                    : level == 2 ? "Pretty Butterflies"
                    : "Pretty Butterflies"
                );
                return;
            case WeatherEffect.Bubbles:
                BugsReport(
                    level == 1 ? " Bubbles"
                    : level == 2 ? "Pretty Bubbles"
                    : "Many Bubbles"
                );
                return;
        }
    }

    private void BugsReport(string message)
    {
        var memory = new List<JObject>();
        memory.Add(
            JObject.FromObject(new { role = "user", content = $"There's {message}, please react" })
        );
        var claxReply = AskClaude(memory);

        CPH.SendMessage(claxReply);
    }

    private void AutumnReport(string message)
    {
        var memory = new List<JObject>();
        memory.Add(
            JObject.FromObject(new { role = "user", content = $"There's {message}, please react" })
        );
        var claxReply = AskClaude(memory);

        CPH.SendMessage(claxReply);
    }

    private void BeesReport(int level)
    {
        var levelString = level == 1 ? "" : "Lots of";
        var memory = new List<JObject>();
        memory.Add(
            JObject.FromObject(
                new
                {
                    role = "user",
                    content = $"There's {levelString} bees, please react in terror. Oh god, oh no! Bees! Not the bees! They're in my eyes!",
                }
            )
        );

        var claxReply = AskClaude(memory);
        CPH.SendMessage(claxReply);
    }

    private void WeatherReport(string message)
    {
        var memory = new List<JObject>();
        memory.Add(
            JObject.FromObject(
                new
                {
                    role = "user",
                    content = $"Clax is giving a weather report. Current Conditions: {message}",
                }
            )
        );
        var claxReply = AskClaude(memory);

        CPH.SendMessage(claxReply);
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
