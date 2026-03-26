using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    public bool Execute()
    {
        string username = args["user"].ToString();
        var userInfo = CPH.TwitchGetExtendedUserInfoByLogin(username);

        string displayName = userInfo.UserName;
        string game = string.IsNullOrEmpty(userInfo.Game) ? "" : userInfo.Game;
        string image = userInfo.ProfileImageUrl;

        var claxReply =
            $"{displayName} is raiding the grove! Give them some love! And none of Clax Beefaronis!";

        if (args["viewers"] != null && game != null && game != "")
        {
             claxReply =
                $"{displayName} is raiding the grove with a party of {args["viewers"]}! They're after Clax's Beefaroni stash! They were last seen playing **{game}**! Give them some love! And none of Clax Beefaronis!";
        }

        CPH.SendMessage(claxReply);

        return true;
    }
}
