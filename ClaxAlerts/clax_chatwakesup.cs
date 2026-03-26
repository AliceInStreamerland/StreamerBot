using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    //Other
    const string memoryPath = @"G:\Clax_memory";
    const int maxMemory = 10;

    public bool Execute()
    {
        string username = args["user"].ToString();
        string comment = args["rawInput"].ToString();

        //Don't do anything when it's me talking to myself.
        if (username.ToLower() == "aliceinstreamerland")
            return true;
        if (username.ToLower() == "claxthekobold")
            return true;

        var lastMessageDate = GetLastMessageDate();

        if (lastMessageDate == null || (DateTime.Now - lastMessageDate).TotalMinutes >= 10)
        {
            var memory = new List<JObject>();
            memory.Add(
                JObject.FromObject(
                    new { role = "user", content = $"Tell Alice to check the chat!" }
                )
            );

            string claxReply = AskClaude(memory);
            TTS(claxReply);
        }

        SetLastMessageDate();
        return true;
    }

    private DateTime GetLastMessageDate()
    {
        return CPH.GetGlobalVar<DateTime>("lastMessageDate", true);
    }

    private void SetLastMessageDate()
    {
        CPH.SetGlobalVar("lastMessageDate", DateTime.Now, true);
    }
}
