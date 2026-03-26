using System;
using System.Collections.Generic;

public class CPHInline
{
    public bool Execute()
    {
        var rng = new Random();
        string[] races =
        {
            "Human",
            "Elf",
            "Dwarf",
            "Halfling",
            "Gnome",
            "Half-Orc",
            "Tiefling",
            "Dragonborn",
            "Half-Elf",
            "Aasimar",
            "Tabaxi",
            "Kenku",
            "Firbolg",
            "Goliath",
            "Lizardfolk",
            "Tortle",
            "Changeling",
            "Warforged",
            "Kobold",
            "Goblin",
            "Orc",
            "Bugbear",
            "Hobgoblin",
            "Yuan-Ti Pureblood",
            "Minotaur",
            "Centaur",
            "Harpy",
            "Gnoll",
            "Skeleton",
            "Zombie",
            "Owlbear (somehow)",
            "Gelatinous Cube (don't ask)",
            "Beholder (very ambitious)",
        };
        string[] classes =
        {
            "Barbarian",
            "Bard",
            "Cleric",
            "Druid",
            "Fighter",
            "Monk",
            "Paladin",
            "Ranger",
            "Rogue",
            "Sorcerer",
            "Warlock",
            "Wizard",
            "Artificer",
        };
        var subclasses = new Dictionary<string, string[]>
        {
            {
                "Barbarian",
                new[]
                {
                    "Path of the Berserker",
                    "Path of the Totem Warrior",
                    "Path of the Storm Herald",
                    "Path of the Zealot",
                    "Path of Wild Magic",
                    "Path of the Beast",
                    "Path of the Ancestral Guardian",
                    "Path of the Juggernaut",
                    "Path of the Giant",
                    "Path of the Dragon",
                    "Path of the Broken Door",
                    "Path of the Unsupervised Toddler",
                    "Path of the Screaming Mountain",
                    "Path of the Suspiciously Wet Bear",
                    "Path of the Mild Inconvenience",
                }
            },
            {
                "Bard",
                new[]
                {
                    "College of Lore",
                    "College of Valor",
                    "College of Glamour",
                    "College of Whispers",
                    "College of Eloquence",
                    "College of Creation",
                    "College of Spirits",
                    "College of Swords",
                    "College of Satire",
                    "College of Tragedy",
                    "College of Screaming",
                    "College of Bad Decisions",
                    "College of Karaoke",
                    "College of Questionable Poetry",
                    "College of Emotional Damage",
                }
            },
            {
                "Cleric",
                new[]
                {
                    "Life Domain",
                    "Light Domain",
                    "Trickery Domain",
                    "War Domain",
                    "Death Domain",
                    "Nature Domain",
                    "Tempest Domain",
                    "Grave Domain",
                    "Forge Domain",
                    "Order Domain",
                    "Peace Domain",
                    "Twilight Domain",
                    "Blood Domain",
                    "Paperwork Domain",
                    "Oops Domain",
                    "Customer Service Domain",
                    "Mild Panic Domain",
                }
            },
            {
                "Druid",
                new[]
                {
                    "Circle of the Land",
                    "Circle of the Moon",
                    "Circle of Spores",
                    "Circle of Stars",
                    "Circle of Wildfire",
                    "Circle of Dreams",
                    "Circle of the Shepherd",
                    "Circle of the Dragon",
                    "Circle of the Depths",
                    "Circle of the Moss",
                    "Circle of the Questionable Mushroom",
                    "Circle of the Vibes",
                    "Circle of the Unreasonably Large Frog",
                    "Circle of the Slightly Damp Stick",
                }
            },
            {
                "Fighter",
                new[]
                {
                    "Battle Master",
                    "Champion",
                    "Eldritch Knight",
                    "Samurai",
                    "Arcane Archer",
                    "Psi Warrior",
                    "Rune Knight",
                    "Echo Knight",
                    "Gunslinger",
                    "Dragon Knight",
                    "Warlord",
                    "Door Kicker",
                    "Professional Chair Thrower",
                    "Knight of the Parking Lot",
                    "Battle Intern",
                }
            },
            {
                "Monk",
                new[]
                {
                    "Way of the Open Hand",
                    "Way of Shadow",
                    "Way of the Four Elements",
                    "Way of the Drunken Master",
                    "Way of the Astral Self",
                    "Way of Mercy",
                    "Way of the Kensei",
                    "Way of the Long Death",
                    "Way of the Cobalt Soul",
                    "Way of the Unnecessary Backflip",
                    "Way of the Extremely Loud Footstep",
                    "Way of the Squirrel",
                    "Way of the Broken Staircase",
                }
            },
            {
                "Paladin",
                new[]
                {
                    "Oath of Devotion",
                    "Oath of the Ancients",
                    "Oath of Vengeance",
                    "Oath of Conquest",
                    "Oathbreaker",
                    "Oath of Glory",
                    "Oath of Redemption",
                    "Oath of the Crown",
                    "Oath of the Open Sea",
                    "Oath of the Watchers",
                    "Oath of Mild Disappointment",
                    "Oath of Spite",
                    "Oath of the Group Project",
                    "Oath of Aggressive Kindness",
                }
            },
            {
                "Ranger",
                new[]
                {
                    "Beast Master",
                    "Hunter",
                    "Gloom Stalker",
                    "Fey Wanderer",
                    "Swarmkeeper",
                    "Horizon Walker",
                    "Monster Slayer",
                    "Drakewarden",
                    "Dragon Rider",
                    "Beast Befriender",
                    "Raccoon Wrangler",
                    "Swarmkeeper (Bees)",
                    "Swarmkeeper (More Bees)",
                    "Swarmkeeper (Oh No Too Many Bees)",
                }
            },
            {
                "Rogue",
                new[]
                {
                    "Thief",
                    "Assassin",
                    "Arcane Trickster",
                    "Inquisitive",
                    "Phantom",
                    "Soulknife",
                    "Mastermind",
                    "Scout",
                    "Swashbuckler",
                    "Revived",
                    "Professional Sneaker",
                    "Knife Juggler",
                    "Tax Evader",
                    "Suspicious Acrobat",
                }
            },
            {
                "Sorcerer",
                new[]
                {
                    "Draconic Bloodline",
                    "Wild Magic",
                    "Shadow Magic",
                    "Divine Soul",
                    "Aberrant Mind",
                    "Clockwork Soul",
                    "Storm Sorcery",
                    "Phoenix Sorcery",
                    "Runechild",
                    "Lunar Sorcery",
                    "Accidental Magic",
                    "Extremely Cursed Bloodline",
                    "Probably Fine Magic",
                    "Unstable Vibes",
                }
            },
            {
                "Warlock",
                new[]
                {
                    "The Fiend",
                    "The Great Old One",
                    "The Archfey",
                    "The Celestial",
                    "The Undead",
                    "The Hexblade",
                    "The Genie",
                    "The Fathomless",
                    "The Raven Queen",
                    "The Seeker",
                    "The Weird Little Guy",
                    "The Mysterious Accountant",
                    "The Sentient Rock",
                    "The Concept of Tuesday",
                }
            },
            {
                "Wizard",
                new[]
                {
                    "School of Evocation",
                    "School of Abjuration",
                    "School of Illusion",
                    "School of Necromancy",
                    "School of Divination",
                    "Bladesinger",
                    "School of Chronurgy",
                    "School of Graviturgy",
                    "School of Invention",
                    "School of Dunamancy",
                    "School of Vibes",
                    "School of Extremely Specific Magic",
                    "School of Poor Life Choices",
                    "School of Mildly Explosive Experiments",
                }
            },
            {
                "Artificer",
                new[]
                {
                    "Alchemist",
                    "Armorer",
                    "Artillerist",
                    "Battle Smith",
                    "Homunculus Specialist",
                    "Archivist",
                    "Forge Adept",
                    "Gadgeteer",
                    "Runesmith",
                    "Golemancer",
                    "Tape and Hope Engineer",
                    "Certified Button Pusher",
                    "Professional Overthinker",
                    "Suspicious Gadget Maker",
                }
            },
        };
        string[] backgrounds =
        {
            "Acolyte",
            "Criminal",
            "Folk Hero",
            "Noble",
            "Sage",
            "Soldier",
            "Outlander",
            "Charlatan",
            "Entertainer",
            "Guild Artisan",
            "Hermit",
            "Sailor",
            "Urchin",
            "Haunted One",
            "Far Traveler",
            "Archaeologist",
        };
        // {p}    = possessive (his/her/their/xir/zir)
        // {ps}   = subject (he/she/they/xe/ze)
        // {pobj} = object (him/her/them/xem/zem)
        // {are}  = verb agreement (is/are)
        // {were} = past verb agreement (was/were)
        string[] personalityTraits =
        {
            "speak{s} only in questions",
            "ha{s} never told the truth in {p} life",
            "collect{s} teeth from defeated enemies",
            "{are_cap} convinced {ps} {are} royalty",
            "narrate{s} {p} own actions out loud",
            "{are_cap} terrified of birds",
            "write{s} everything down in a tiny journal",
            "ha{s} a different accent every morning",
            "insist{s} on being called by a different name each day",
            "believe{s} {ps} {are} being followed ({ps} {are} right)",
            "{are_cap} afraid of doors",
            "refuse{s} to blink during conversations",
            "count{s} everything out loud",
            "keep{s} a jar of mysterious dirt",
            "cannot whisper",
            "whisper{s} everything",
            "laugh{s} at extremely bad times",
            "apologize{s} to inanimate objects",
            "name{s} every weapon {ps} find",
            "refuse{s} to use chairs",
            "only walk{s} backwards indoors",
            "eat{s} rations like fine cuisine",
            "hoard{s} shiny rocks",
            "think{s} mirrors steal memories",
            "never make{s} eye contact",
            "stare{s} intensely at everyone",
            "always assume{s} a trap",
            "never assume{s} a trap",
            "talk{s} to {p} weapons",
            "pet{s} every animal",
            "pet{s} clearly dangerous animals",
            "refuse{s} to touch gold",
            "cannot resist pushing buttons",
            "always flip{s} a coin for decisions",
            "refuse{s} to use doors",
            "overuse{s} dramatic pauses",
            "always clap{s} after speeches",
            "believe{s} hats grant power",
            "refuse{s} to wear shoes",
            "collect{s} buttons",
            "collect{s} hats",
            "collect{s} spoons",
            "refuse{s} to run",
            "run{s} everywhere",
            "laugh{s} during danger",
            "take{s} naps in strange places",
            "keep{s} asking about snacks",
            "eat{s} during serious moments",
            "trie{s} to befriend enemies",
            "applaud{s} good attacks",
            "talk{s} to ghosts politely",
            "refuse{s} to break pinky promises",
            "salute{s} random authority figures",
            "pretend{s} to be mysterious",
            "overexplain{s} simple things",
            "whisper{s} battle plans",
            "forget{s} names instantly",
            "remember{s} grudges forever",
            "never trust{s} maps",
            "always trust{s} maps",
            "refuse{s} to swim",
            "refuse{s} to climb ladders",
            "talk{s} during stealth",
            "take{s} stealth very seriously",
            "check{s} behind every door",
            "bow{s} after introductions",
            "wave{s} at suspicious strangers",
            "refuse{s} to hurry",
            "never stop{s} pacing",
            "tap{s} everything twice",
            "refuse{s} to step on cracks",
            "always expect{s} applause",
            "write{s} dramatic letters home",
            "dramatically sigh{s} often",
            "believe{s} luck {are} on {p} side",
            "think{s} {ps} {are} cursed",
        };
        string[] backstoryHooks =
        {
            "was raised by wolves but insists {ps} {were} raised by slightly fancier wolves",
            "owes an unpayable debt to a god who keeps sending {pobj} increasingly passive-aggressive omens",
            "was prophecied to save the world but misread the prophecy and saved a moderately nice bakery instead",
            "accidentally married into a crime family and has been too polite to leave",
            "is the last surviving member of an order that nobody else remembers existing",
            "was cursed by a witch to always arrive exactly five minutes late",
            "once beat a dragon at cards and has been running ever since",
            "{p} entire village believes {pobj} to be dead, which is honestly fine by {pobj}",
            "is searching for a sibling who may or may not be a lich now",
            "was fired from a prestigious wizard academy for 'asking too many questions'",
            "was bitten by a radioactive goblin and gained all of a goblin's powers, which are not good",
            "technically owns a castle due to a paperwork error and is too scared to ask about it",
            "killed a god by accident and has been pretending it wasn't {pobj} ever since",
            "went on a quest, forgot what the quest was, and is too embarrassed to ask",
            "was raised by a dragon who was also bad at raising children",
            "has a nemesis who doesn't know {ps} {are} {p} nemesis and keeps trying to be friends",
            "once ate a cursed sandwich and has had disadvantage on Wisdom saves ever since",
            "is the chosen one according to a prophecy that everyone agrees is worded really badly",
            "briefly became a god for about 45 minutes and has been insufferable about it ever since",
            "escaped from prison three times, returned voluntarily twice, still unclear on why",
            "accidentally started a religion and the followers keep finding {pobj}",
            "owes money to a duck. Not a magic duck. Just a regular duck who remembers.",
            "was the villain in someone else's backstory and is trying to do better",
            "got lost on the way to a different adventure and never corrected course",
            "{p} familiar is smarter than {pobj} and everyone knows it including the familiar",
            "was cursed to always speak in rhyme for a week, the week ended, kept doing it anyway",
            "has died before and came back wrong in a way that's hard to explain but everyone notices",
            "is technically wanted in seven kingdoms for the same incident, which was not {p} fault, mostly",
            "once accidentally started a cult and now {ps} {are} too polite to correct the followers",
            "claims {ps} {were} cursed by a witch but the witch insists it was just a mild suggestion",
            "stole a magical sword that only speaks in extremely disappointed sighs",
            "insists {ps} {were} the chosen one until the real chosen one showed up and asked for the hat back",
            "once tried to multiclass in real life and now {ps} {are} banned from three monasteries",
            "has a nemesis who is a goose with excellent tactical instincts",
            "won a duel against a wizard purely because the wizard tripped",
            "accidentally married a minor demon during a clerical error at city hall",
            "once ate a prophecy scroll and now {ps} occasionally burp{s} cryptic warnings",
            "has a magical tattoo that gives helpful advice but only while insulting {pobj}",
            "was briefly the ruler of a small kingdom after a misunderstanding involving a hat",
            "found a cursed amulet that whispers dark secrets but mostly complains about the weather",
            "owes money to a dragon who keeps sending very professional invoices",
            "was once turned into a frog but kept the frog attitude",
            "insists {ps} {were} trained by a legendary master who later clarified it was a weekend workshop",
            "accidentally became the patron saint of bad decisions",
            "once punched a ghost and now the ghost follows {pobj} around out of respect",
            "claims {ps} {were} exiled from a secret society but nobody else remembers the society",
            "has prophetic dreams that are always slightly out of date",
            "once stole a horse that turned out to be a wizard on vacation",
            "insists {ps} {were} raised by royalty but the royalty insist it was more of a summer internship",
            "was cursed so that dramatic music plays whenever {ps} enter a room",
            "accidentally summoned a demon who now works as {p} life coach",
            "owes {p} life to a raccoon with unclear motives",
            "once opened a mysterious tome and now {ps} {are} legally considered haunted",
            "has an evil twin who is significantly more responsible",
            "once tried to adopt a mimic and now {ps} {are} banned from several furniture stores",
            "was declared legally dead but forgot to stop adventuring",
            "claims {ps} {were} the villain of a prophecy but misunderstood the tone",
            "found a magical ring that grants wishes but only sarcastically",
            "has a sword that refuses to fight anyone it considers 'cringe'",
            "once challenged a mountain to a duel and technically lost",
            "owes a favor to a talking skull who keeps asking for increasingly weird errands",
            "accidentally joined an ancient prophecy halfway through and nobody noticed",
            "was cursed so that every plan {ps} make becomes dramatically overcomplicated",
            "once got into a drinking contest with a lich and won due to a rules dispute",
            "has a mysterious scar that {ps} absolutely do not remember getting but it looks cool",
            "once impersonated a wizard and is still receiving spellcasting mail",
            "claims {ps} {were} blessed by the gods but the gods keep leaving 'seen' on prayers",
            "has a cloak that billows dramatically even when there is no wind",
            "once tried to steal from a mimic and now the mimic sends birthday cards",
            "has recurring nightmares where {ps} forget {p} spell components",
            "once broke a magical mirror and now seven years of mildly inconvenient luck follow {pobj}",
            "insists {ps} {were} part of an elite strike force that mostly did paperwork",
            "accidentally became the arch-nemesis of a very sensitive wizard",
            "once attempted to tame a dragon and now the dragon occasionally checks on {pobj}",
            "was cursed so that doors dramatically burst open when {ps} try to sneak",
            "once tried to sell {p} soul but the buyer returned it for quality issues",
            "has a mysterious map that definitely leads somewhere but probably not safely",
            "once defeated an evil warlord but only because the warlord mistook {pobj} for someone else",
            "accidentally adopted a cursed artifact that now refuses to leave",
            "has a prophecy written about {pobj} but it reads like a Yelp review",
            "once fell into a portal and came back with strong opinions about alternate timelines",
            "was briefly worshipped as a god due to a translation error",
            "once tried to learn forbidden magic and now {ps} occasionally glow{s} ominously",
            "has a shadow that sometimes disagrees with {pobj}",
            "once promised to save the world but forgot to write down the details",
            "owes a life debt to someone who absolutely should not have that power",
            "accidentally started a war by misdelivering a sandwich",
            "once opened a treasure chest that turned out to contain an extremely judgmental ghost",
            "has a mysterious rival who keeps challenging {pobj} to increasingly niche competitions",
        };
        string[] genders =
        {
            "Male",
            "Male",
            "Male",
            "Male",
            "Male",
            "Male",
            "Female",
            "Female",
            "Female",
            "Female",
            "Female",
            "Female",
            "Non-binary",
            "Non-binary",
            "Non-binary",
            "Genderfluid",
            "Agender",
            "Transmasc",
            "Transmasc",
            "Transfem",
            "Transfem",
            "Questioning",
            "Pangender",
        };
        // Resolve pronouns based on gender
        string p,
            ps,
            pobj,
            are,
            were,
            s,
            es,
            are_cap;
        string gender = genders[rng.Next(genders.Length)];
        if (gender == "Male" || gender == "Transmasc")
        {
            p = "his";
            ps = "he";
            pobj = "him";
            are = "is";
            were = "was";
            s = "s";
            es = "es";
            are_cap = "Is";
        }
        else if (gender == "Female" || gender == "Transfem")
        {
            p = "her";
            ps = "she";
            pobj = "her";
            are = "is";
            were = "was";
            s = "s";
            es = "es";
            are_cap = "Is";
        }
        else
        {
            string[][] neutralOptions = new[]
            {
                new[] { "their", "they", "them", "are", "were" },
                new[] { "their", "they", "them", "are", "were" },
                new[] { "their", "they", "them", "are", "were" },
                new[] { "xir", "xe", "xem", "is", "was" },
                new[] { "zir", "ze", "zem", "is", "was" },
            };
            var pick = neutralOptions[rng.Next(neutralOptions.Length)];
            p = pick[0];
            ps = pick[1];
            pobj = pick[2];
            are = pick[3];
            were = pick[4];
            s = (ps == "they") ? "" : "s";
            es = (ps == "they") ? "" : "es";
            are_cap = (ps == "they") ? "Are" : "Is";
        }

        string race = races[rng.Next(races.Length)];
        string cls = classes[rng.Next(classes.Length)];
        string subclass = subclasses[cls][rng.Next(subclasses[cls].Length)];
        string background = backgrounds[rng.Next(backgrounds.Length)];
        string[] vibes =
        {
            "anxious",
            "nervously optimistic",
            "deeply nerdy",
            "aggressively confident",
            "quietly proud",
            "chaotically enthusiastic",
            "suspiciously cheerful",
            "perpetually exhausted",
            "surprisingly wholesome",
            "menacingly polite",
            "extremely online",
            "catastrophically clumsy",
            "disturbingly calm",
            "hopelessly romantic",
            "aggressively average",
            "surprisingly buff",
            "painfully awkward",
            "dangerously curious",
            "unreasonably lucky",
            "professionally dramatic",
            "aggressively mediocre",
            "suspiciously well-rested",
            "chronically late",
            "pathologically honest",
            "alarmingly enthusiastic",
            "feral",
            "unhinged",
            "gremlin-coded",
            "chaotic",
            "sleepy",
            "dramatic",
            "vibing",
            "haunted",
            "caffeinated",
            "deranged",
            "reckless",
            "scrappy",
            "confused",
            "unbothered",
            "radiant",
            "brooding",
            "cryptic",
            "ferocious",
            "chaos-adjacent",
            "blursed",
            "cursed",
            "doomed",
            "thriving",
            "unlucky",
            "glorious",
            "mysterious",
            "questionable",
            "heroic-ish",
            "overconfident",
            "underprepared",
            "ragged",
            "determined",
            "legendary",
            "nervous",
            "shiny",
            "ancient",
            "goblin-coded",
            "wizardly",
            "bardic",
            "barbaric",
            "roguish",
            "paladin-ish",
            "clerical",
            "druidic",
            "arcane",
            "cosmic",
            "ominous",
            "friendly",
            "delusional",
            "radiantly tired",
            "vaguely heroic",
            "mildly cursed",
            "barely stable",
            "ethically flexible",
            "battle-ready",
            "socially doomed",
            "accident-prone",
            "danger-flavored",
            "problematic",
            "emotionally fragile",
            "theatrical",
            "legend-adjacent",
        };
        string vibe = vibes[rng.Next(vibes.Length)];
        vibe = char.ToUpper(vibe[0]) + vibe.Substring(1);
        string rawTrait = personalityTraits[rng.Next(personalityTraits.Length)];
        string trait = rawTrait
            .Replace("{p}", p)
            .Replace("{ps}", ps)
            .Replace("{pobj}", pobj)
            .Replace("{are}", are)
            .Replace("{were}", were)
            .Replace("{s}", s)
            .Replace("{es}", es)
            .Replace("{are_cap}", are_cap);
        string rawHook = backstoryHooks[rng.Next(backstoryHooks.Length)];
        string hook = rawHook
            .Replace("{p}", p)
            .Replace("{ps}", ps)
            .Replace("{pobj}", pobj)
            .Replace("{are}", are)
            .Replace("{were}", were)
            .Replace("{s}", s)
            .Replace("{es}", es)
            .Replace("{are_cap}", are_cap);
        string redeemedUser = args["userName"].ToString();
        string psCapital = char.ToUpper(ps[0]) + ps.Substring(1);
        string message =
            $"🎲 {redeemedUser}'s character: {vibe} {gender} {race} {cls} ({subclass}), {background} background. {psCapital} {trait}. Backstory: This hero {hook}.";
        CPH.SendMessage(message);
        return true;
    }
}
