using System.Linq;

namespace UnwrittenMemories
{
    public enum PaperKind { Typed, Notes, Photo, Card }

    /// One thing Claire can recover: a page, the author's notes, a photograph, a card. Read once, it joins the manuscript on the cabin desk.
    public class FragmentDef
    {
        public string id, title, text, voice, subtitle, photo, after; public PaperKind kind; public int order;
        public FragmentDef(string id, int order, PaperKind kind, string title, string text, string voice = null, string subtitle = null, string photo = null, string after = null)
        { this.id = id; this.order = order; this.kind = kind; this.title = title; this.text = text; this.voice = voice; this.subtitle = subtitle; this.photo = photo; this.after = after; }
    }

    /// Chapter One, "The First Draft". Every word Claire can find, in the order the author would file them. Story.cs decides when.
    /// Pencil = the author's hand over the typescript. Strikethrough = what was written and then unwritten.
    public static class Chapter
    {
        public const string Title = "Chapter One", Subtitle = "The First Draft";
        const string P = "<color=#5a2e24>", E = "</color>";   // pencil
        public static readonly FragmentDef[] All =
        {
            new("mirror", 1, PaperKind.Typed, "p. 1",
                "THE UNWRITTEN LIFE\n<size=80%>first draft</size>\n\nClaire had been stressed for far too long. She stood at the bathroom mirror and told herself so. <i>You look like a zombie.</i>\n\n<s>She turned off the tap and went back to bed.</s>\nShe turned off the tap, opened the door, and it was the wrong door.",
                "vo_u2_mirror", "That's... what I said. In the mirror. Word for word."),
            new("notes", 2, PaperKind.Notes, "Notes",
                "CLAIRE\n\nAge: <s>34</s> <s>41</s> thirties?\nLives alone, by a lake. Writes. (Too close to me? Fine.)\nParents: yes. Names later.\nSomeone she loved. Decide who.\nAfraid of: the dark. Water. Being forgotten.\n\nThe earlier Claires didn't work. Keep them out of the way.\nThey are still around somewhere.",
                "vo_u2_notes", "My notes. For the book... Aren't they?", after: "shadow"),
            new("device", 3, PaperKind.Notes, "Notes",
                "PROPS\n\n— the cabin, the lake, the typewriter (hers)\n— a little hand-held thing that hums when the old drafts come near. She has always carried it. Don't explain it.\n— photographs. Faces later.",
                "vo_u2_device", "I've always carried it. ...Haven't I?", after: "ghost"),
            new("photo_family", 10, PaperKind.Photo, "Photograph",
                P + "Sunday. <s>June.</s> Her birthday. Everyone came." + E, "vo_u2_photo_family", "I know them. I love them. I just... can't see their faces.", photo: "photo_family_a"),
            new("card", 11, PaperKind.Card, "Birthday card",
                "Happy Birthday, darling!\n\nAll our love,\n\n________   &   ________", "vo_u2_card", "They never signed it. ...Or nobody finished it."),
            new("photo_family_b", 12, PaperKind.Photo, "Photograph",
                P + "Sunday. Her birthday. <s>Everyone came.</s> They came." + E, photo: "photo_family_b"),
            new("candles", 13, PaperKind.Typed, "p. 23",
                "p. 23    Sunday (again)\n\nHer father lit the candles.\n<s>Her father lit the candles.</s> Her mother lit the candles.\n<s>Her mother lit the candles.</s>\nSomeone lit the candles, and Claire was happy, and that was enough.\n\n" + P + "(Do we need the parents at all?)" + E,
                "vo_u2_candles", "Someone lit the candles. ...Someone."),
            new("start_again", 20, PaperKind.Typed, "p. 31",
                "p. 31\n\nClaire walked past the shed and did not stop. She walked down to the water and kept walking, <s>and the lake closed over her, and that was the end of</s>\n\n" + P + "No. Too soon. Start again." + E,
                "vo_u2_start_again", "Start again. ...How many times?", after: "shadow"),
            new("not_decided", 21, PaperKind.Typed, "p. 12",
                "p. 12\n\nShe wakes and cannot move. Something is in the room with her.\n\n" + P + "She cannot move because I have not decided what she does next.\nLeave her there for now." + E,
                "vo_u2_not_decided", "\"I have not decided.\" ...Who is \"I\"?", after: "ghost"),
            new("alt_opening", 22, PaperKind.Typed, "Alternative opening",
                "ALTERNATIVE OPENING\n\nClaire wakes in a hospital bed. There has been an accident. She remembers none of it, and nobody comes.\n\n" + P + "Too bleak. She deserves better than this.\nKeep it, in case." + E,
                "vo_u2_in_case", "In case. In case of what?"),
            new("photo_couple", 30, PaperKind.Photo, "Photograph",
                P + "Us. That summer.\n<s>Daniel</s>  <s>Tom</s>  ——" + E, "vo_u2_him", "We were happy here. I remember being happy. I don't remember him.", photo: "photo_couple"),
            new("typed", 40, PaperKind.Typed, "The page in the typewriter", Typed1 + "\n\n" + Typed2),
        };
        public const string Typed1 = "Claire came home through the bathroom door, the way she always did now.\nShe crossed the room to the desk, and there was a page in the typewriter that she had not written.\nShe read it. She understood, not all of it and not yet, but enough:\nevery word of her had been written by somebody else.\n\nShe is reading this now.";
        public const string Typed2 = "Tomorrow she will open door 5224.\nShe will not like what she finds there.";
        /// Beyond chapter one: the first page of what comes next, so the prophecy has somewhere to land.
        public static readonly FragmentDef Next = new("chapter_two", 50, PaperKind.Typed, "p. 40", "p. 40\n\nShe went through door 5224, exactly as I wrote she would.\nGood.\n\n" + P + "Now let us see what she does when she knows." + E);

        public static FragmentDef Of(string id) => id == Next.id ? Next : All.FirstOrDefault(f => f.id == id);
        public static int Count => All.Length;

        /// The Hall's doors in chapter one: which open, and on what. The rest are numbers on doors with nothing behind them yet.
        public static EnvironmentId? Door(string number, int stage) => number switch
        {
            "4711" => EnvironmentId.HospitalRoom, "4712" => EnvironmentId.Sunday, "4713" => EnvironmentId.SleepParalysis, "4715" => EnvironmentId.Forest,
            "5224" when stage >= 4 => EnvironmentId.BurnWard, _ => null,
        };
        /// The page that waits outside a door when she comes back out of it.
        public static string PageAfter(string number) => number switch { "4715" => "start_again", "4713" => "not_decided", "4711" => "alt_opening", "5224" => Next.id, _ => null };
    }
}
