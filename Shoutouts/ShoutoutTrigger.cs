using System;
using System.Net;
using Newtonsoft.Json;

public class CPHInline
{
    public bool Execute()
    {
        // Get username from args, strip @ if present
        string username = args["targetUserLogin"].ToString();
        CPH.LogInfo($"args: {Newtonsoft.Json.JsonConvert.SerializeObject(args)}");

        if (string.IsNullOrEmpty(username))
        {
            CPH.LogWarn("Shoutout: no username provided");
            return false;
        }
        username = username.TrimStart('@');

        // Fetch their info
        var userInfo = CPH.TwitchGetExtendedUserInfoByLogin(username);
        if (userInfo == null)
        {
            CPH.LogWarn($"Shoutout: could not find user {username}");
            return false;
        }

        string displayName = userInfo.UserName;
        string game = string.IsNullOrEmpty(userInfo.Game) ? "something mysterious" : userInfo.Game;
        string image = userInfo.ProfileImageUrl;

        // Build the URL
        string url = @"G:/snippets/htmls/shoutout_card.html";

        string json =
            $"{{\"username\":\"{displayName}\",\"game\":\"{game}\",\"image\":\"{image}\"}}";
        System.IO.File.WriteAllText(@"G:\snippets\htmls\shoutout.json", json);

        CPH.LogInfo($"Shoutout URL: {url}");

        // Push to OBS
        CPH.ObsSetBrowserSource("[NS] Alerts", "Shoutout", url);
        CPH.ObsShowSource("[NS] Alerts", "Shoutout");

        // Wait then hide
        CPH.Wait(15000);
        CPH.ObsHideSource("[NS] Alerts", "Shoutout");

        return true;
    }
}
