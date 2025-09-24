using System;
using UnityEngine;

public static class FortuneOracle
{
    static readonly string[] veryGood = {
        "Great Luck: Winds clear, all wishes align.",
        "Great Luck: Right time, right people, right place.",
        "Great Luck: A benefactor appears; worries dissolve.",
        "Great Luck: Where your mind points, things follow."
    };

    static readonly string[] good = {
        "Good: Steady steps lead upward.",
        "Good: Chances gather！be ready.",
        "Good: Effort brings modest gains！be grateful.",
        "Good: Keep moving！you will see light."
    };

    static readonly string[] neutral = {
        "Neutral: Hold and refine your craft.",
        "Neutral: Slow first, swift later.",
        "Neutral: Watch and wait for the turn.",
        "Neutral: Sharpening the axe spares the wood."
    };

    static readonly string[] bad = {
        "Minor Ill: Avoid gossip and hasty words.",
        "Minor Ill: Rushing spoils the core.",
        "Minor Ill: Strength outside, thin within！restore energy.",
        "Minor Ill: Revise plans; do not force."
    };

    static readonly string[] veryBad = {
        "Great Ill: Not a day to push！withdraw and guard.",
        "Great Ill: Timing not yet！be still.",
        "Great Ill: Cut losses first; let go of stale ground.",
        "Great Ill: Close the door; store your edge."
    };

    const int MixConst = unchecked((int)0x9e3779b9);

    public static string Draw(string question, DateTime now)
    {
        int slot = now.Hour;
        int weekdayBias = ((int)now.DayOfWeek + 7) % 7;
        int daySeed = now.Year * 10000 + now.Month * 100 + now.Day;
        int hash = StableHash(question + "|" + daySeed + "|" + slot + "|" + weekdayBias);

        var bak = UnityEngine.Random.state;
        UnityEngine.Random.InitState(hash);

        float timePhase = Mathf.PingPong(slot + weekdayBias * 0.73f, 24f) / 24f;
        float roll = UnityEngine.Random.value * 0.6f + timePhase * 0.4f;

        string line;
        if (roll > 0.85f) line = veryGood[UnityEngine.Random.Range(0, veryGood.Length)];
        else if (roll > 0.65f) line = good[UnityEngine.Random.Range(0, good.Length)];
        else if (roll > 0.35f) line = neutral[UnityEngine.Random.Range(0, neutral.Length)];
        else if (roll > 0.15f) line = bad[UnityEngine.Random.Range(0, bad.Length)];
        else line = veryBad[UnityEngine.Random.Range(0, veryBad.Length)];

        string omen = OmenDetail(now, question, hash);

        UnityEngine.Random.state = bak;
        return $"Hour-Lot: {now:yyyy-MM-dd HH}:00\nQuestion: {question}\nLot: {line}\nReading: {omen}";
    }

    static int StableHash(string s)
    {
        unchecked
        {
            int h1 = 5381;
            foreach (char c in s) h1 = ((h1 << 5) + h1) ^ c;
            int h2 = 0;
            for (int i = 0; i < s.Length; i += 2) h2 = (h2 * 33) ^ s[i];
            return h1 ^ (h2 << 1);
        }
    }

    static string OmenDetail(DateTime now, string q, int seed)
    {
        string[] focus = { "Favor", "Avoid", "Wealth", "Travel", "People", "Study", "Health" };
        string[] acts = {
            "Sleep early and rise early","Write a plan","Reach out first","Quiet meditation",
            "Cut losses","Observe and wait","Stabilize within",
            "Practice for 30 minutes","Simplify workflow","Review your week",
            "Reduce social media","Declutter space","Track expenses","Light jog"
        };
        string[] warns = {
            "Do not quarrel","Do not rush","Guard focus","Avoid temptations","Be careful with promises","Know your limits","No late nights"
        };

        var bak = UnityEngine.Random.state;
        UnityEngine.Random.InitState(seed ^ MixConst);
        string f = focus[UnityEngine.Random.Range(0, focus.Length)];
        string a = acts[UnityEngine.Random.Range(0, acts.Length)];
        string w = warns[UnityEngine.Random.Range(0, warns.Length)];
        string hourHint = HourHint(now.Hour);
        UnityEngine.Random.state = bak;

        return $"{f}: {a}; {w}. Hour hint: {hourHint}";
    }

    static string HourHint(int h)
    {
        if (h < 5) return "Deep night！store energy.";
        if (h < 9) return "Fresh morning！start new things.";
        if (h < 13) return "Midday！mind measure and balance.";
        if (h < 17) return "Afternoon！grow with rhythm.";
        if (h < 21) return "Dusk！wrap unfinished tasks.";
        return "Late night！calm mind, steady hands.";
    }
}