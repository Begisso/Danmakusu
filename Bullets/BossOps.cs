using System;
using System.Collections.Generic;
using System.Linq;
using osu.Game.Rulesets.Danmakusu.Bosses;
using osu.Game.Rulesets.Danmakusu.UI;
using osuTK;

namespace osu.Game.Rulesets.Danmakusu.Bullets
{
    /// <summary>
    /// What the bosses' mechanics do to the bullets and beams that are already flying (freeze them, mirror them, send them to the centre...).
    /// Every such thing is a <see cref="TrajectoryOp"/>, which keeps the flight of a bullet a closed form of time. The ops are shared by all rings and beams of a field.
    /// </summary>
    public static class BossOps
    {
        /// <summary>A bullet that has bounced off the border during Seija's reversal.</summary>
        public static readonly BulletLook Red = new BulletLook { Overlay = BulletRenderer.TINT_RED, OverlayAmount = 1f };

        /// <summary>What has turned round in Kanako's section (2026-11-20; blue since 2026-11-26, "returned ones blue").</summary>
        public static readonly BulletLook DarkBlue = new BulletLook { Overlay = BulletRenderer.TINT_DARK_BLUE, OverlayAmount = 1f };

        /// <summary>Kanako (2026-11-26, "all boss bullets are colored red, returned ones blue"): what a boss shoots in her section, until it turns round; and what has turned round.</summary>
        public static readonly BulletLook KanakoRed = new BulletLook { Overlay = BulletRenderer.TINT_RED, OverlayAmount = 1f };

        public static readonly BulletLook KanakoBlue = new BulletLook { Overlay = BulletRenderer.TINT_BLUE, OverlayAmount = 1f };

        /// <summary>
        /// Kokoro's moods (2026-11-20), in turn: purple arrowheads, blue ellipses, aquamarine stars, orange (each its own shape), every one glowing in its colour.
        /// </summary>
        public static readonly BulletLook[] MoodLooks =
        {
            new BulletLook { Shape = BulletShape.Triangle, Overlay = BulletRenderer.TINT_PURPLE, OverlayAmount = 0.8f, Bloom = DanmakusuBalance.KOKORO_BLOOM },
            new BulletLook { Shape = BulletShape.Ellipse, Overlay = BulletRenderer.TINT_BLUE, OverlayAmount = 0.8f, Bloom = DanmakusuBalance.KOKORO_BLOOM },
            new BulletLook { Shape = BulletShape.Star, Overlay = BulletRenderer.TINT_AQUAMARINE, OverlayAmount = 0.8f, Bloom = DanmakusuBalance.KOKORO_BLOOM },
            new BulletLook { Overlay = BulletRenderer.TINT_ORANGE, OverlayAmount = 0.8f, Bloom = DanmakusuBalance.KOKORO_BLOOM },
        };

        /// <summary>
        /// When a freeze of another boss (holding from <paramref name="start"/> to <paramref name="end"/>) lets go, with Kokoro on the map (2026-11-20, the user): if one of her falls begins while it holds,
        /// the one of the two who has priority then decides. The one chosen first (the lower rank) has it first, the other for the next 32 beats, and so on, counted from when Kokoro first shoots. Kokoro
        /// first: the freeze lets go when her fall begins, and what comes after it begins then (Cirno's bursts, Yukari's talismans flying at the middle, Sakuya's mirror). The other first: the freeze lasts,
        /// and what it lets go falls as well (<c>Falls</c>).
        /// </summary>
        public static (double End, bool Falls) UnfreezeAt(IEnumerable<BossPeriod> bosses, BossPeriod freezer, double start, double end)
        {
            foreach (var kokoro in bosses)
            {
                if (kokoro.Boss?.Mechanic != BossMechanic.Masks || kokoro == freezer)
                    continue;

                double priority = Math.Max(kokoro.BeatLength, 1) * DanmakusuBalance.KOKORO_PRIORITY_BEATS;

                foreach (var (moodStart, _, mood) in MaskMoods(kokoro))
                {
                    if (mood != 3 || moodStart <= start || moodStart >= end)
                        continue;

                    long block = (long)Math.Floor((moodStart - kokoro.ShootStart) / priority);
                    bool kokoroChosenFirst = kokoro.Rank < freezer.Rank || (kokoro.Rank == freezer.Rank && kokoro.Start <= freezer.Start);
                    bool kokoroLeads = (block % 2 == 0) == kokoroChosenFirst;
                    return kokoroLeads ? (moodStart, false) : (end, true);
                }
            }

            return (end, false);
        }

        /// <summary>What a freeze has let go falls as Kokoro's orange does, when the freezing boss had priority over her fall (see <see cref="UnfreezeAt"/>).</summary>
        private static TrajectoryOp fallAfter(TrajectoryOp freeze) => new TrajectoryOp
        {
            Kind = TrajectoryOpKind.Gravity, Time = freeze.End, End = freeze.End + 1, BornBefore = freeze.BornBefore, EveryOther = freeze.EveryOther, OfEight = freeze.OfEight,
            OrEverySecondRing = freeze.OrEverySecondRing, SkipBursts = freeze.SkipBursts, Push = DanmakusuBalance.KOKORO_GRAVITY, After = MoodLooks[3],
        };

        /// <summary>Kokoro's moods in her section: every eight beats from when she first shoots to when she goes, the next of purple (0), blue (1), aquamarine (2) and orange (3).</summary>
        public static List<(double Start, double End, int Mood)> MaskMoods(BossPeriod period)
        {
            var list = new List<(double, double, int)>();
            double every = Math.Max(period.BeatLength, 1) * DanmakusuBalance.KOKORO_MOOD_BEATS;
            int k = 0;

            for (double t = period.ShootStart; t < period.End - 1 && list.Count < 10000; t += every, k++)
                list.Add((t, Math.Min(t + every, period.End), k % 4));

            return list;
        }

        /// <summary>A thing that has bounced off one of Kyouko's walls once / twice: it looks like it did, but the looks are other objects (so that a beam gets a corner where it bounced).</summary>
        public static readonly BulletLook GlassOnce = new BulletLook();

        public static readonly BulletLook GlassTwice = new BulletLook();

        /// <summary>A bullet that Cirno has frozen: blue, with a snowflake in its body.</summary>
        public static readonly BulletLook Frozen = new BulletLook { Overlay = BulletRenderer.TINT_BLUE, OverlayAmount = 0.85f, Decal = BulletDecal.Snowflake };

        /// <summary>A bullet that Cirno has frozen, which shakes for two beats before the freeze ends at <paramref name="end"/>.</summary>
        public static BulletLook FrozenUntil(double end, double beat)
            => new BulletLook { Overlay = BulletRenderer.TINT_BLUE, OverlayAmount = 0.85f, Decal = BulletDecal.Snowflake, ShakeFrom = end - beat * DanmakusuBalance.FROZEN_SHAKE_BEATS, ShakeTo = end };

        /// <summary>A bullet that Yukari has frozen / sent off: it has become a paper talisman in the colour it had.</summary>
        public static readonly BulletLook Carriage = new BulletLook { Shape = BulletShape.Talisman };

        /// <summary>The stages of a bullet turning into a talisman (see <see cref="TrajectoryOp.Steps"/>).</summary>
        public static readonly BulletLook[] CarriageSteps = createCarriageSteps();

        private static BulletLook[] createCarriageSteps()
        {
            const int steps = 25;
            var looks = new BulletLook[steps];

            for (int i = 0; i < steps; i++)
                looks[i] = new BulletLook { Shape = BulletShape.Talisman, Morph = i / (float)(steps - 1) };

            return looks;
        }

        /// <summary>A bullet that Sakuya has turned into a knife.</summary>
        public static readonly BulletLook Knife = new BulletLook { Shape = BulletShape.Knife };

        /// <summary>A bullet (or a beam) that Ariya has stopped: grey, as stone.</summary>
        public static readonly BulletLook Stone = new BulletLook { Overlay = BulletRenderer.TINT_GRAY, OverlayAmount = 1f };

        /// <summary>Hatate's throws (2026-11-22): every HATATE_EVERY_BEATS from when she starts shooting, each whose photo (HATATE_FLY_BEATS later) is taken in her section.</summary>
        public static List<double> PhotoShots(BossPeriod period)
        {
            var list = new List<double>();
            double beat = Math.Max(period.BeatLength, 1);

            for (double t = period.ShootStart; t + beat * DanmakusuBalance.HATATE_FLY_BEATS < period.End && list.Count < 10000; t += beat * DanmakusuBalance.HATATE_EVERY_BEATS)
                list.Add(t);

            return list;
        }

        /// <summary>
        /// Ariya's stretches (2026-11-22): ARIYA_STONE_BEATS each, one after the other from when she starts shooting, the last one begun at least a beat before her section ends (it ends after it, whole):
        /// what is flying when one begins stops until it ends, and what the circles and sliders would shoot in it is shot as it ends.
        /// </summary>
        public static List<(double Start, double End)> StoneStretches(BossPeriod period)
        {
            var list = new List<(double, double)>();
            double beat = Math.Max(period.BeatLength, 1);
            double length = beat * DanmakusuBalance.ARIYA_STONE_BEATS;

            for (double t = period.ShootStart; t < period.End - beat && list.Count < 10000; t += length)
                list.Add((t, t + length));

            return list;
        }

        private static readonly Dictionary<float, BulletLook[]> swell_steps = new Dictionary<float, BulletLook[]>();

        /// <summary>The looks a bullet goes through as it swells to <paramref name="scale"/> times its size, drawn and hit (Rin's, Aunn's): the first is its own size, the last the whole swell. The same scale gives the same looks.</summary>
        public static BulletLook[] SwellSteps(float scale)
        {
            lock (swell_steps)
            {
                if (swell_steps.TryGetValue(scale, out var known))
                    return known;

                const int steps = 16;
                var made = new BulletLook[steps];

                for (int i = 0; i < steps; i++)
                {
                    float s = 1f + (scale - 1f) * i / (steps - 1);
                    made[i] = new BulletLook { Scale = s, HitScale = s };
                }

                swell_steps[scale] = made;
                return made;
            }
        }

        /// <summary>A sakura flower that Yuyuko's tree has turned a bullet into: pink.</summary>
        public static readonly BulletLook PinkFlower = new BulletLook { Shape = BulletShape.Flower, Overlay = BulletRenderer.TINT_PINK, OverlayAmount = 1f };

        /// <summary>A beam that has started to fall like a petal: purple.</summary>
        public static readonly BulletLook PurpleBeam = new BulletLook { Overlay = BulletRenderer.TINT_PURPLE, OverlayAmount = 0.9f };

        /// <summary>
        /// The same purple for every second piece of a fallen beam: what falls of a beam falls as separate short pieces (see LaserEmitter), and two neighbouring pieces have different looks so that
        /// the beam is never joined from one to the next (they fell at different moments and are far apart).
        /// </summary>
        public static readonly BulletLook PurpleBeamAlt = new BulletLook { Overlay = BulletRenderer.TINT_PURPLE, OverlayAmount = 0.9f };

        /// <summary>Is this the look of a slice of a beam that has fallen from the top (Kaguya's)?</summary>
        public static bool IsFallenBeam(BulletLook? look) => ReferenceEquals(look, PurpleBeam) || ReferenceEquals(look, PurpleBeamAlt);

        /// <summary>Reisen: how a thing that she has frozen looks while it slides to the left / the right / up / down: see-through, and harmless.</summary>
        public static readonly BulletLook ReisenLeft = new BulletLook { Alpha = DanmakusuBalance.REISEN_VISIBLE, SlideSign = -1, Harmless = true };

        public static readonly BulletLook ReisenRight = new BulletLook { Alpha = DanmakusuBalance.REISEN_VISIBLE, SlideSign = 1, Harmless = true };

        public static readonly BulletLook ReisenUp = new BulletLook { Alpha = DanmakusuBalance.REISEN_VISIBLE, SlideSign = -1, SlideVertical = true, Harmless = true };

        public static readonly BulletLook ReisenDown = new BulletLook { Alpha = DanmakusuBalance.REISEN_VISIBLE, SlideSign = 1, SlideVertical = true, Harmless = true };

        /// <summary>A bullet that only stands still while Reisen's freeze is on (pulled and bouncing ones do not slide): see-through, with no preview.</summary>
        public static readonly BulletLook ReisenStill = new BulletLook { Alpha = DanmakusuBalance.REISEN_VISIBLE };

        /// <summary>A bullet that Megumu has turned into a star like Marisa's.</summary>
        public static readonly BulletLook MarisaStar = new BulletLook { Shape = BulletShape.Star };

        /// <summary>A bullet that stands still in Eirin's constellation: a little lighter.</summary>
        public static readonly BulletLook Constellation = new BulletLook { Overlay = BulletRenderer.TINT_WHITE, OverlayAmount = 0.35f };

        /// <summary>Eirin: the moments everything stands still in constellations: every eight beats from four beats into her section (the four before each are the preview).</summary>
        public static List<double> ConstellationMarks(BossPeriod period)
        {
            var marks = new List<double>();
            double beat = Math.Max(period.BeatLength, 1);

            for (double mark = period.ShootStart + beat * DanmakusuBalance.EIRIN_PREVIEW_BEATS; mark < period.End; mark += beat * DanmakusuBalance.EIRIN_EVERY_BEATS)
                marks.Add(mark);

            return marks;
        }

        /// <summary>The attacks of a boss: (start, end) of every laser burst / attack window.</summary>
        public static List<(double Start, double End)> Attacks(BossPeriod period)
        {
            var list = new List<(double, double)>();
            int count = Math.Min(period.LaserStarts.Length, period.LaserEnds.Length);

            for (int i = 0; i < count; i++)
                list.Add((period.LaserStarts[i], period.LaserEnds[i]));

            return list;
        }

        /// <summary>Utsuho: when everything starts to slow down before the black hole of the pause that starts at <paramref name="pauseStart"/> (a few beats before it).</summary>
        public static double UtsuhoStopFrom(BossPeriod period, double pauseStart) => pauseStart - Math.Max(period.BeatLength, 1) * DanmakusuBalance.UTSUHO_STOP_BEATS;

        /// <summary>Nazrin: the moments (when her section starts, and every sixteen beats after that) at which the bullets round her turn into arrowheads.</summary>
        public static List<double> ConversionMarks(BossPeriod period)
        {
            var marks = new List<double>();
            double gap = Math.Max(period.BeatLength, 1) * DanmakusuBalance.NAZRIN_CONVERT_BEATS;

            for (double mark = period.ShootStart; mark < period.End; mark += gap)
                marks.Add(mark);

            return marks;
        }

        /// <summary>Zanmu: the moments (when her section starts, and every sixteen beats after that) at which a ripple starts from her.</summary>
        public static List<double> RippleMarks(BossPeriod period)
        {
            var marks = new List<double>();
            double gap = Math.Max(period.BeatLength, 1) * DanmakusuBalance.ZANMU_RIPPLE_BEATS;

            for (double mark = period.ShootStart; mark < period.End; mark += gap)
                marks.Add(mark);

            return marks;
        }

        /// <summary>Urumi: the moments (when her section starts, and every eight beats after that) at which a push is announced.</summary>
        public static List<double> PushMarks(BossPeriod period)
        {
            var marks = new List<double>();
            double gap = Math.Max(period.BeatLength, 1) * DanmakusuBalance.URUMI_CYCLE_BEATS;

            for (double mark = period.ShootStart; mark < period.End; mark += gap)
                marks.Add(mark);

            return marks;
        }

        /// <summary>Luna Child: the moments (when her section starts, and every beat after that) at which a ring of arcs flies out.</summary>
        public static List<double> LunaMarks(BossPeriod period, double everyBeats = DanmakusuBalance.LUNA_RING_EVERY_BEATS)
        {
            var marks = new List<double>();
            double gap = Math.Max(period.BeatLength, 1) * everyBeats;

            for (double mark = period.ShootStart; mark < period.End; mark += gap)
                marks.Add(mark);

            return marks;
        }

        /// <summary>
        /// Kisume: when each of her stops begins - every KISUME_EVERY_BEATS of her section, the first after she has gone along the top for the rest of it - KISUME_STOP_BEATS long: her beams' preview for
        /// KISUME_PREVIEW_BEATS, then the beams fired for KISUME_BEAM_BEATS (her act and the planner's beams go by the same times).
        /// </summary>
        public static List<double> KisumeStops(BossPeriod period)
        {
            var stops = new List<double>();
            double beat = Math.Max(period.BeatLength, 1);
            double every = beat * DanmakusuBalance.KISUME_EVERY_BEATS;

            for (double t = period.ShootStart + every - beat * DanmakusuBalance.KISUME_STOP_BEATS; t < period.End && stops.Count < 20000; t += every)
                stops.Add(t);

            return stops;
        }

        /// <summary>Mima: when her moons appear: every sixteen beats from the start of her section, as long as it lasts (a moon goes on to its end, also after the section).</summary>
        public static List<double> MoonMarks(BossPeriod period)
        {
            var marks = new List<double>();
            double beat = Math.Max(period.BeatLength, 1);

            for (double mark = period.ShootStart; mark < period.End - 1; mark += beat * DanmakusuBalance.MIMA_EVERY_BEATS)
                marks.Add(mark);

            return marks;
        }

        /// <summary>Reisen: the attacks in which she freezes and slides (every second one of her section, from the first). The dim, the warning and the blur of her slides come with these.</summary>
        public static List<(double Start, double End)> ReisenSlides(BossPeriod period)
            => Attacks(period).Where((attack, number) => number % 2 == 0 && attack.End > attack.Start).ToList();

        /// <summary>Shion: the moments everything turns round: every eight beats, from eight beats into her section on (so that the warning before the first is in her section too).</summary>
        public static List<double> ReverseMarks(BossPeriod period)
        {
            var marks = new List<double>();
            double gap = Math.Max(period.BeatLength, 1) * DanmakusuBalance.SHION_EVERY_BEATS;

            for (double mark = period.ShootStart + gap; mark < period.End; mark += gap)
                marks.Add(mark);

            return marks;
        }

        /// <summary>How what Shion has turned round looks.</summary>
        public static readonly BulletLook ShionBlue = new BulletLook { Overlay = osu.Game.Rulesets.Danmakusu.UI.BulletRenderer.TINT_DARK_BLUE };

        /// <summary>The pauses of a boss: the gaps between two attacks of the same section.</summary>
        public static List<(double Start, double End)> Pauses(BossPeriod period)
        {
            var list = new List<(double, double)>();
            int count = Math.Min(period.LaserStarts.Length, period.LaserEnds.Length);

            for (int i = 0; i + 1 < count; i++)
            {
                if (period.LaserStarts[i + 1] > period.LaserEnds[i])
                    list.Add((period.LaserEnds[i], period.LaserStarts[i + 1]));
            }

            return list;
        }

        /// <summary>
        /// The pauses of a boss, and the one after her last attack when it is at least two beats long (the section goes on after the last attack; or she finishes her sequence after it, see
        /// <see cref="BossPeriod.SequenceEnd"/>).
        /// </summary>
        public static List<(double Start, double End)> PausesWithTail(BossPeriod period)
        {
            var list = Pauses(period);
            int count = Math.Min(period.LaserStarts.Length, period.LaserEnds.Length);
            double tailEnd = Math.Max(period.End, period.SequenceEnd);

            // (a spinner that stands alone is long enough for an attack and a pause; one that is shorter has only its attack)
            bool whole = period.Kind != BossKind.Spinner || period.End - period.ShootStart >= (DanmakusuBalance.BOSS_LASER_BURST_BEATS + DanmakusuBalance.BOSS_LASER_PAUSE_BEATS) * Math.Max(period.BeatLength, 1) - 1;

            if (count > 0 && whole && tailEnd - period.LaserEnds[count - 1] >= 2 * Math.Max(period.BeatLength, 1))
                list.Add((period.LaserEnds[count - 1], tailEnd));

            return list;
        }

        /// <summary>
        /// How long Yuyuko's tree stands: from when her warning is over (when she first shoots) to when she goes (sections of hers that are closer together than <see cref="DanmakusuBalance.YUYUKO_TREE_KEEP_GAP_MS"/>
        /// share one tree). Sorted by time.
        /// </summary>
        public static List<(double Start, double End)> TreeWindows(BossPeriod[] bosses, BossMechanic mechanic = BossMechanic.ButterflyFans)
        {
            var periods = new List<BossPeriod>();

            foreach (var period in bosses)
            {
                if (period.Boss?.Mechanic == mechanic)
                    periods.Add(period);
            }

            periods.Sort((a, b) => a.Start.CompareTo(b.Start));

            var windows = new List<(double Start, double End)>();

            foreach (var period in periods)
            {
                int last = windows.Count - 1;

                if (last >= 0 && period.Start - windows[last].End <= DanmakusuBalance.YUYUKO_TREE_KEEP_GAP_MS)
                    windows[last] = (windows[last].Start, Math.Max(windows[last].End, period.End));
                else
                    windows.Add((period.ShootStart, period.End)); // (the tree starts to grow when the warning is over)
            }

            return windows;
        }

        /// <summary>
        /// Builds the ops of all bosses: <paramref name="bulletOps"/> for the rings, <paramref name="laserOps"/> (only the ones that make sense for a beam) for the lasers.
        /// Both are sorted by time.
        /// </summary>
        /// <summary>Sariel's last word (2026-11-27): everything turns dark purple.</summary>
        public static readonly BulletLook SarielPurple = new BulletLook { Overlay = osu.Game.Rulesets.Danmakusu.UI.BulletRenderer.TINT_DARK_PURPLE, OverlayAmount = 1f };

        /// <summary>Is <paramref name="period"/> the last section of her boss on the map (no later one of hers, but what Yorihime repeats)?</summary>
        public static bool IsLastOfHers(BossPeriod[] bosses, BossPeriod period)
            => !period.Borrowed && !Array.Exists(bosses, other => !ReferenceEquals(other, period) && !other.Borrowed && other.Boss?.Id == period.Boss?.Id && other.Start > period.Start);

        public static void Build(BossPeriod[] bosses, out TrajectoryOp[] bulletOps, out TrajectoryOp[] laserOps)
        {
            var bullets = new List<TrajectoryOp>();
            var beams = new List<TrajectoryOp>();
            int reisenAttacks = 0;

            foreach (var period in bosses)
            {
                switch (period.Boss?.Mechanic)
                {
                    case BossMechanic.Onbashira:
                    {
                        // Kanako: in her section everything a boss shoots turns round the first time it has wholly left the screen, and flies back the way it came, dark blue
                        // (since 2026-11-26 the bullets are red until then and blue after, "all boss bullets are colored red, returned ones blue"; the beams stay as they were, dark blue once turned)
                        bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.TurnBack, Time = period.ShootStart, End = period.End, Window = true, BossOnly = true, During = KanakoRed, After = KanakoBlue });
                        beams.Add(new TrajectoryOp { Kind = TrajectoryOpKind.TurnBack, Time = period.ShootStart, End = period.End, Window = true, BossOnly = true, After = DarkBlue });
                        break;
                    }

                    case BossMechanic.Miniguns:
                        // Rika (2026-11-29): in her pauses what the circles and sliders fire - bullets and beams - comes from the edges of the screen inwards (the objects themselves are hidden, harmless
                        // and mute then: BulletField.RikaPauseAt)
                        if (period.Kind == BossKind.Spinner)
                            break;

                        foreach (var (pauseStart, end) in PausesWithTail(period))
                        {
                            // (from a few ms before the pause: the object at its very start fires a fraction of a ms before it, and its bullets came out of the middle - round 612, "Why are bullets
                            // spawning on the middle during rika pause phase")
                            double start = pauseStart - 5;
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.FromWalls, Time = start, End = end, Window = true, BornAfter = start, ObjectsOnly = true, SkipSharp = true, Radius = 4f });

                            // (a beam is turned as a whole: every slice of a beam that starts in the pause, however long it goes on - one that began before it is left alone, or its slices would be
                            // joined across the screen from the slider to the wall; 2026-11-29, a hit at the moment her first pause began)
                            // (they come out RIKA_BEAM_INSET inside the screen - not just past it, under her interface's solid edges, where a slow slider beam stayed hidden for most of the pause:
                            // 2026-11-29, "slider laserbeams are not spawning during rika phase?")
                            beams.Add(new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.FromWalls, Time = start, End = double.MaxValue, Window = true, WholeBeams = true, BornAfter = start, BornBefore = end, ObjectsOnly = true,
                                Radius = -DanmakusuBalance.RIKA_BEAM_INSET,
                            });
                        }

                        break;

                    case BossMechanic.WellBucket:
                        // Kisume (2026-11-27): everything fired in her section comes from the top of the screen above where it was fired, and falls
                        bullets.Add(new TrajectoryOp
                        {
                            Kind = TrajectoryOpKind.FromTop, Time = period.ShootStart, End = period.End, Window = true, BornAfter = period.ShootStart, SkipSharp = true,
                            Radius = 6f, SpeedFactor = DanmakusuBalance.KISUME_SIDEWAYS, Push = DanmakusuBalance.KISUME_FALL_PULL,
                        });

                        break;

                    case BossMechanic.AngelOfDeath:
                    {
                        // Sariel (2026-11-27): after her last section on the map everything flying, bullets and beams, turns dark purple, and a little later it all turns at where the player is then (her act
                        // places it, and dims the screen) and flies through it, warned of by red arrows beside every bullet
                        if (!IsLastOfHers(bosses, period))
                            break;

                        double beat = Math.Max(period.BeatLength, 1);
                        double aimAt = period.End + beat * DanmakusuBalance.SARIEL_WARN_BEATS;
                        var purple = new TrajectoryOp { Kind = TrajectoryOpKind.Turn, Time = period.End, End = period.End, TurnAngle = 0f, After = SarielPurple };
                        var aim = new TrajectoryOp { Kind = TrajectoryOpKind.Aim, Time = aimAt, End = aimAt, PlayerAim = true, WarnMs = beat * DanmakusuBalance.SARIEL_WARN_BEATS, After = SarielPurple };

                        bullets.Add(purple);
                        beams.Add(purple);
                        bullets.Add(aim);
                        beams.Add(aim);
                        break;
                    }

                    case BossMechanic.Underworld:
                    {
                        // Kikuri (2026-11-27): as each of her attacks begins everything, bullets and beams, turns to fly straight out from the middle of the screen (where she stands), and so does what
                        // is fired in it, as it is fired (her act warns of it with arrows round her)
                        foreach (var (start, end) in Attacks(period))
                        {
                            if (end <= start)
                                continue;

                            var outward = new TrajectoryOp { Kind = TrajectoryOpKind.FaceOut, Time = start, End = end, Window = true, SkipSharp = true };
                            bullets.Add(outward);
                            beams.Add(outward);
                        }

                        break;
                    }

                    case BossMechanic.Masks:
                    {
                        // Kokoro: everything takes on her mood, every eight beats another (her act says where the aimed and pulled ones go: where the player was)
                        double beat = Math.Max(period.BeatLength, 1);

                        foreach (var (start, end, mood) in MaskMoods(period))
                        {
                            var look = MoodLooks[mood];

                            switch (mood)
                            {
                                case 0:
                                case 1:
                                    // (purple: arrowheads that home in on the player - every beat everything turns a little towards where the player is then, and what is fired turns so as it is fired; blue:
                                    // pulled at the player - what is there when the mood comes, as it comes, and what is fired in it, as it is fired, at where the player was in its beat)
                                    for (double from = start; from < end - 1; from += beat)
                                    {
                                        double until = Math.Min(from + beat, end);
                                        var op = new TrajectoryOp
                                        {
                                            Kind = mood == 0 ? TrajectoryOpKind.Aim : TrajectoryOpKind.Pull, Time = from, End = until, Window = true,
                                            BornAfter = from <= start || mood == 0 ? double.NegativeInfinity : from, BornBefore = until, Push = period.ArrowGravity * DanmakusuBalance.KOKORO_PULL, After = look,
                                            TurnLimit = DanmakusuBalance.KOKORO_AIM_TURN_DEGREES * MathF.PI / 180f,
                                        };

                                        bullets.Add(op);
                                        beams.Add(op);
                                    }

                                    break;

                                case 2:
                                {
                                    // (aquamarine: stars that ricochet, the pull of blue over)
                                    var stars = new TrajectoryOp { Kind = TrajectoryOpKind.Gravity, Time = start, End = end, Window = true, Push = 0f, After = look };
                                    bullets.Add(stars);
                                    beams.Add(stars);

                                    for (int bounce = 0; bounce < DanmakusuBalance.KOKORO_RICOCHETS; bounce++)
                                    {
                                        var op = new TrajectoryOp { Kind = TrajectoryOpKind.Bounce, Time = start, End = end, Window = true, After = look };
                                        bullets.Add(op);
                                        beams.Add(op);
                                    }

                                    break;
                                }

                                default:
                                {
                                    // (orange: everything falls to the bottom, keeping its way and speed)
                                    var fall = new TrajectoryOp { Kind = TrajectoryOpKind.Gravity, Time = start, End = end, Window = true, Push = DanmakusuBalance.KOKORO_GRAVITY, After = look };
                                    bullets.Add(fall);
                                    beams.Add(fall);
                                    break;
                                }
                            }
                        }

                        break;
                    }

                    case BossMechanic.ScreenMirror:
                        // everything that exists when the reversal starts bounces once off the border of the screen during it, and turns red
                        foreach (var (start, end) in Attacks(period))
                        {
                            var op = new TrajectoryOp { Kind = TrajectoryOpKind.Bounce, Time = start, End = end, BornBefore = start, After = Red, Bounces = new System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), (double Time, Vector2 Position)>() };
                            bullets.Add(op);
                            beams.Add(op);
                        }

                        break;

                    case BossMechanic.Kasha:
                    {
                        // Rin (2026-11-21): every bullet fired in her section stops 16 beats after it was fired, swelling to RIN_SWELL times its size (and hurting as big), and flies on as it flew 8 beats later, shrinking
                        // back (each ring by its own clock: BulletEmitter.ConfigureOps makes the freezes; the field warns of each with a flashing circle). (2026-11-24, "amount of swelling bullets doubled": what
                        // is fired in her pauses too - only her attacks' before)
                        double beat = Math.Max(period.BeatLength, 1);

                        foreach (var (start, end) in new[] { (period.ShootStart, period.End) })
                        {
                            if (end <= start)
                                continue;

                            bullets.Add(new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.LaterFreeze, Time = start, End = end, BornAfter = start, BornBefore = end,
                                Delay = beat * DanmakusuBalance.RIN_FREEZE_AFTER_BEATS, Span = beat * DanmakusuBalance.RIN_FREEZE_BEATS, WarnMs = beat * DanmakusuBalance.RIN_WARN_BEATS,
                                Steps = SwellSteps(DanmakusuBalance.RIN_SWELL), During = SwellSteps(DanmakusuBalance.RIN_SWELL)[^1], Blend = beat * DanmakusuBalance.RIN_SWELL_BEATS,
                            });
                        }

                        break;
                    }

                    case BossMechanic.Komainu:
                    {
                        // Aunn (2026-11-21): every bullet fired in her section swells to twice its size as it is fired (and hurts as big), then sets off at the player, moves four beats on that way, stands four
                        // beats, sets off at the player again... by its own clock, until her section is over (then its last move goes on). The field warns of every move with an arrow beside every bullet; her act
                        // places where the player is when each move begins. It moves AUNN_MOVE_SPEED times as fast as it was fired (2026-11-22). It stops AUNN_MOST_STOPS times at most, the stand as it is fired
                        // the first; then its last move goes on (2026-11-25, "every bullet can stop at most 4 times")
                        double beat = Math.Max(period.BeatLength, 1);
                        var swell = SwellSteps(DanmakusuBalance.AUNN_SWELL);

                        bullets.Add(new TrajectoryOp
                        {
                            Kind = TrajectoryOpKind.StopAndGo, Time = period.Start, End = period.End, BornAfter = period.Start, BornBefore = period.End, SpeedFactor = DanmakusuBalance.AUNN_MOVE_SPEED,
                            FirstStop = beat * DanmakusuBalance.AUNN_SWELL_BEATS, MoveMs = beat * DanmakusuBalance.AUNN_MOVE_BEATS, StopMs = beat * DanmakusuBalance.AUNN_STOP_BEATS, GoUntil = period.End,
                            WarnMs = beat * DanmakusuBalance.AUNN_WARN_BEATS, Steps = swell, During = swell[^1], After = swell[^1], Blend = beat * DanmakusuBalance.AUNN_SWELL_BEATS,
                            MostStops = DanmakusuBalance.AUNN_MOST_STOPS,
                        });

                        break;
                    }

                    case BossMechanic.Bamboo:
                    {
                        // Mai Teireida (2026-11-25): every bullet fired in her section, by its own clock, moves TEIREIDA_SPEED times as fast as it was fired, 45 degrees to the left of its way, for four beats, stands
                        // four, moves 45 degrees to the right of its way for four, stands four... until her section is over (then its last move goes on). BulletEmitter.ConfigureOps makes the turns and stops.
                        double beat = Math.Max(period.BeatLength, 1);

                        bullets.Add(new TrajectoryOp
                        {
                            Kind = TrajectoryOpKind.Zigzag, Time = period.Start, End = period.End, BornAfter = period.Start, BornBefore = period.End, SpeedFactor = DanmakusuBalance.TEIREIDA_SPEED,
                            TurnAngle = DanmakusuBalance.TEIREIDA_TURN_DEGREES * MathF.PI / 180f, MoveMs = beat * DanmakusuBalance.TEIREIDA_MOVE_BEATS, StopMs = beat * DanmakusuBalance.TEIREIDA_STOP_BEATS,
                            GoUntil = period.End, WarnMs = beat * DanmakusuBalance.TEIREIDA_WARN_BEATS, // (a red arrow before every move after a stop: 2026-11-25)
                        });

                        break;
                    }

                    case BossMechanic.Spoiler:
                        // Hatate (2026-11-22): every photo of hers turns everything that is flying the way from her frame to the player, half as fast (her act places the way as the photo is taken: a point
                        // far off that way, so that every bullet turns parallel to it)
                        foreach (double shot in PhotoShots(period))
                        {
                            double photo = shot + Math.Max(period.BeatLength, 1) * DanmakusuBalance.HATATE_FLY_BEATS;
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Aim, Time = photo, End = photo, SpeedFactor = DanmakusuBalance.HATATE_SLOW, InFrameOnly = true }); // (only what is in her frame: 2026-11-25)
                        }

                        break;

                    case BossMechanic.Fossil:
                    {
                        // Ariya (2026-11-22): when each of her stretches begins everything that is flying, bullets and beams, stops, grey, until it ends (what came before the stretch before it stopped then already:
                        // let go as this one begins, it flies on - nothing stops twice). What the circles and sliders held is shot as the stretch ends (the planner), after it: it does not stop
                        double before = double.NegativeInfinity;

                        // (what was held is shot as the stretch before ends - when this one begins: it must not stop. Its time is that moment only as nearly as adding times gives it, a hair before it at
                        // times, so what was fired up to half a millisecond before is left alone: 2026-11-22, the held shots stopped again the moment they were let go)
                        foreach (var (start, end) in StoneStretches(period))
                        {
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start - 0.5, BornAfter = before, During = Stone });
                            beams.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start - 0.5, BornAfter = before, During = Stone });
                            before = start - 0.5;
                        }

                        break;
                    }

                    case BossMechanic.Frog:
                        // Suwako (2026-11-21): her beams (the planner marks them) bounce once off the border of the screen, as Tsukasa's do - also long after her section: her slices are slow, and one that got to
                        // the wall after the window flew out while its neighbour had bounced, a line across the screen between them
                        beams.Add(new TrajectoryOp
                        {
                            Kind = TrajectoryOpKind.Bounce, Time = period.Start, End = period.End + DanmakusuBalance.SUWAKO_BOUNCE_AFTER_MS, BornAfter = period.Start, BornBefore = period.End, Window = true, OnlyMarked = true, WholeBeams = true,
                            Bounces = new System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), (double Time, Vector2 Position)>(),
                        });

                        break;

                    case BossMechanic.PipeFox:
                        // Tsukasa: every fourth beam of her section (the planner marks which) bounces once off the border of the screen - every slice of it, the first time it touches the border (the slices fired late in
                        // her section too, so the window goes on after it)
                        beams.Add(new TrajectoryOp
                        {
                            Kind = TrajectoryOpKind.Bounce, Time = period.ShootStart, End = period.End + DanmakusuBalance.TSUKASA_BOUNCE_AFTER_MS, BornAfter = period.Start, BornBefore = period.End, Window = true, OnlyMarked = true, WholeBeams = true,
                            Bounces = new System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), (double Time, Vector2 Position)>(),
                        });

                        break;

                    case BossMechanic.Freeze:
                        // Cirno freezes every second bullet that exists when her attack starts (not what comes later) for the whole attack; it bursts at the end (see the planner). Beams freeze all the same
                        foreach (var (start, attackEnd) in Attacks(period))
                        {
                            // (with Kokoro's fall: let go when it begins, or falling once let go - see UnfreezeAt; the planner bursts them at the same moment)
                            var (end, falls) = UnfreezeAt(bosses, period, start, attackEnd);
                            var frozen = FrozenUntil(end, period.BeatLength);

                            // (the bullets that burst out of an earlier freeze are free: they are not frozen again, and they do not burst)
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start, During = frozen, SkipBursts = true, EveryOther = true, OrEverySecondRing = true });
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Remove, Time = end, End = end, BornBefore = start, SkipBursts = true, EveryOther = true, OrEverySecondRing = true });
                            var beamFreeze = new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start, During = frozen };
                            beams.Add(beamFreeze);

                            if (falls)
                            {
                                // (what is frozen bursts: the rings it bursts into, fired as it lets go, are what falls)
                                beams.Add(fallAfter(beamFreeze));
                                bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Gravity, Time = end, End = end + 1, Window = true, BornAfter = end - 1, BornBefore = end + 1, Push = DanmakusuBalance.KOKORO_GRAVITY, After = MoodLooks[3] });
                            }
                        }

                        break;

                    case BossMechanic.Gaps:
                        // Yukari: in every pause every second bullet that exists freezes (turning into a talisman, facing the centre; the others fly on); when the pause ends it stays a talisman and flies at the centre,
                        // through it and on out of the screen (the pause after her last attack too, also when she finishes her sequence after her section)
                        foreach (var (start, pauseEnd) in PausesWithTail(period))
                        {
                            // (with Kokoro's fall: let go when it begins, or falling once let go - see UnfreezeAt)
                            var (end, falls) = UnfreezeAt(bosses, period, start, pauseEnd);
                            var freeze = new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start, OfEight = DanmakusuBalance.YUKARI_FREEZE_OF_EIGHT, During = Carriage, After = Carriage, Steps = CarriageSteps, Blend = DanmakusuBalance.YUKARI_MORPH_MS,
                                FacesPoint = true,
                            };

                            bullets.Add(freeze);
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Redirect, Time = end, End = end, BornBefore = start, OfEight = DanmakusuBalance.YUKARI_FREEZE_OF_EIGHT, After = Carriage, Through = true });
                            var beamFreeze = new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start };
                            beams.Add(beamFreeze);

                            if (falls)
                            {
                                bullets.Add(fallAfter(freeze));
                                beams.Add(fallAfter(beamFreeze));
                            }
                        }

                        break;

                    case BossMechanic.Echo:
                    {
                        // Kyouko: the glass walls of every attack (from the top and the bottom in the first, from the left and the right in the next, and so on): everything that flies bounces off them
                        var attacks = Attacks(period);

                        for (int i = 0; i < attacks.Count; i++)
                        {
                            if (attacks[i].End <= attacks[i].Start)
                                continue;

                            var glass = new TrajectoryOp { Kind = TrajectoryOpKind.Glass, Time = attacks[i].Start, End = attacks[i].End, Window = true, Horizontal = i % 2 == 0, After = GlassOnce, AfterSecond = GlassTwice,
                                Bounces = new System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), (double Time, Vector2 Position)>() };
                            bullets.Add(glass); // (laser beams pass through the glass: it is not given to them)
                        }

                        break;
                    }

                    case BossMechanic.Nuclear:
                        // Utsuho: in every pause the black hole pulls in everything that is flying (also what is fired meanwhile): it flies at the centre, at half its speed, where the hole takes it. Her own big
                        // balls it leaves alone. (Before the hole everything slows to a stop, see BossEffects: the bullets' own clocks stand still at half the slowing down before the pause, so the pull is
                        // put there in their time: they turn to the hole where they stopped, and fly at it when the clocks run again)
                        foreach (var (start, end) in PausesWithTail(period))
                        {
                            double stopFrom = UtsuhoStopFrom(period, start);
                            // (a few ms before their clocks come to rest: put exactly there, rounding put it a hair before or after from one frame to the next, and they flicked between their own way and the hole's)
                            // (the pull is over when the hole goes: on the clock of a bullet that was flying before the stop, which has lost half the slowing down, the wait and half the speeding up again)
                            double lost = (start - stopFrom) * 0.5 + DanmakusuBalance.UTSUHO_PULL_DELAY_MS + DanmakusuBalance.UTSUHO_RESUME_MS * 0.5;
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Redirect, Time = start - (start - stopFrom) * 0.5 - 3, End = end, Window = true, SkipSharp = true, SkipPetals = true, RedirectSpeed = DanmakusuBalance.UTSUHO_PULL_SPEED, RedirectSpeedUp = DanmakusuBalance.UTSUHO_PULL_SPEED_UP, ReleaseAt = end - lost });
                        }

                        break;

                    case BossMechanic.Possibility:
                        // Yumemi: in her pauses everything, also what is fired meanwhile, is pulled straight away from her (her act says where she is when a pause begins); when it ends it flies on at the speed it has got
                        foreach (var (start, end) in PausesWithTail(period))
                        {
                            if (end <= start)
                                continue;

                            var pull = new TrajectoryOp { Kind = TrajectoryOpKind.Outward, Time = start, End = end, Window = true, SkipSharp = true, Push = DanmakusuBalance.ZANMU_GRAVITY * DanmakusuBalance.YUMEMI_PULL, PointKept = true };
                            var over = new TrajectoryOp { Kind = TrajectoryOpKind.Coast, Time = end, End = end };

                            bullets.Add(pull);
                            bullets.Add(over);
                            beams.Add(pull);
                            beams.Add(over);
                        }

                        break;

                    case BossMechanic.Misfortune:
                        // Shion: every eight beats every beam there is turns dark blue and flies back the way it came. (Bullets did too until 2026-11-24; now each leaves a dark blue copy that flies back, and flies
                        // on itself: the planner's, at the end of Plan)
                        foreach (double mark in ReverseMarks(period))
                        {
                            var turn = new TrajectoryOp { Kind = TrajectoryOpKind.Reverse, Time = mark, End = mark, SkipSharp = true, After = ShionBlue };

                            beams.Add(turn);
                        }

                        break;

                    case BossMechanic.HalfMoon:
                    {
                        // Mima: while a moon of hers is solid (all lit up), everything that flies into it, bullets and the slices of beams (not Yukari's train), bounces off it once; her act tells the op where the moon is
                        double beat = Math.Max(period.BeatLength, 1);

                        foreach (double mark in MoonMarks(period))
                        {
                            var moon = new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.Crescent, Time = mark + beat * (DanmakusuBalance.MIMA_GROW_BEATS + DanmakusuBalance.MIMA_LIGHT_BEATS), End = mark + beat * (DanmakusuBalance.MIMA_GROW_BEATS + DanmakusuBalance.MIMA_SOLID_BEATS),
                                Window = true, Bounces = new System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), (double Time, Vector2 Position)>(),
                            };

                            bullets.Add(moon);
                            beams.Add(moon);
                        }

                        break;
                    }

                    case BossMechanic.Space:
                    {
                        // Rikako (2026-11-26): all through her section every bullet (not the slices of beams) bounces off her asteroids whenever it flies into one (where they are is Asteroids', closed forms)
                        var rocks = Asteroids.Of(period);

                        if (rocks.Length > 0)
                        {
                            bullets.Add(new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.Rocks, Time = period.Start, End = period.End, Window = true, Rocks = rocks, RocksLongest = Asteroids.Longest(period), MostBounces = DanmakusuBalance.RIKAKO_ROCK_BOUNCES,
                                Bounces = new System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), (double Time, Vector2 Position)>(),
                            });
                        }

                        break;
                    }

                    case BossMechanic.Judgement:
                        // Eiki: in her attacks everything, bullets and the slices of beams, that enters her circle (placed round the player when the attack begins) is sent at its middle at half its speed, flies on through it, and has its speed back when the circle is gone
                        foreach (var (start, end) in Attacks(period))
                        {
                            if (end <= start)
                                continue;

                            // (one op for both lists: her act tells it where the circle is, and how big)
                            var pull = new TrajectoryOp { Kind = TrajectoryOpKind.Redirect, Time = start, End = end, Window = true, SkipSharp = true, RedirectSpeed = DanmakusuBalance.EIKI_PULL_SPEED, ReleaseAt = double.NegativeInfinity, RestoreAt = end + DanmakusuBalance.STAGE_FADE_OUT_MS, PointKept = true };

                            bullets.Add(pull);
                            beams.Add(pull);
                        }

                        break;

                    case BossMechanic.Lunatic:
                        // Reisen: during every second attack everything that exists stands still (see-through) and slides at the same time, half to the left and half to the right (harmless meanwhile);
                        // when the attack ends it flies on from there. The next attack slides up and down, the one after that sideways again, and so on
                        foreach (var (start, slideEnd) in ReisenSlides(period))
                        {
                            bool vertical = reisenAttacks++ % 2 == 1;

                            // (with Kokoro's fall: let go when it begins, or falling once let go - see UnfreezeAt)
                            var (end, falls) = UnfreezeAt(bosses, period, start, slideEnd);
                            var freeze = new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start, Slides = true, SlideVertical = vertical, EveryOther = true, // (every second bullet is left alone)
                                During = vertical ? ReisenUp : ReisenLeft, DuringRight = vertical ? ReisenDown : ReisenRight,
                            };

                            var beamFreeze = new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start, Slides = true, SlideVertical = vertical, SlideByDirection = true,
                                During = vertical ? ReisenUp : ReisenLeft, DuringRight = vertical ? ReisenDown : ReisenRight,
                                CutOutsidePlayfield = true, // (slices outside the playfield are cut off at once, not frozen: 2026-11-14)
                            };

                            bullets.Add(freeze);
                            beams.Add(beamFreeze);

                            if (falls)
                            {
                                bullets.Add(fallAfter(freeze));
                                beams.Add(fallAfter(beamFreeze));
                            }
                        }

                        break;

                    case BossMechanic.TimeStop:
                        // Sakuya: during an attack everything that exists stands still; when it ends all bullets (also the ones that came meanwhile) are mirrored and become knives
                        foreach (var (start, attackEnd) in Attacks(period))
                        {
                            // (with Kokoro's fall: let go when it begins, or falling once let go - see UnfreezeAt)
                            var (end, falls) = UnfreezeAt(bosses, period, start, attackEnd);
                            var freeze = new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start };
                            bullets.Add(freeze);
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Mirror, Time = end, End = end, After = Knife });
                            var beamFreeze = new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = start, End = end, BornBefore = start };
                            beams.Add(beamFreeze);

                            if (falls)
                            {
                                bullets.Add(fallAfter(freeze));
                                beams.Add(fallAfter(beamFreeze));
                            }
                        }

                        break;

                    case BossMechanic.Galaxy:
                    {
                        // Megumu: every eight beats every bullet on the screen turns into a star like Marisa's (a freeze that takes no time and leaves it a star) and ricochets once off the border before the next turn
                        // (since 2026-11-26 every second bullet of a ring, "halve the amount of star bullets": the others fly on as they were; since 2026-11-28, "halve the star bullets amount" again,
                        // every fourth - two of every eight, MEGUMU_STARS_OF_EIGHT)
                        double gap = Math.Max(period.BeatLength, 1) * DanmakusuBalance.MEGUMU_STARS_EVERY_BEATS;

                        foreach (double mark in LunaMarks(period, DanmakusuBalance.MEGUMU_STARS_EVERY_BEATS))
                        {
                            bullets.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Freeze, Time = mark, End = mark, BornBefore = mark, SkipSharp = true, After = MarisaStar, OfEight = DanmakusuBalance.MEGUMU_STARS_OF_EIGHT });
                            bullets.Add(new TrajectoryOp
                            {
                                Kind = TrajectoryOpKind.Bounce, Time = mark, End = mark + gap, BornBefore = mark, SkipSharp = true, After = MarisaStar, OfEight = DanmakusuBalance.MEGUMU_STARS_OF_EIGHT,
                                Bounces = new System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), (double Time, Vector2 Position)>(),
                            });
                        }

                        break;
                    }

                    // (Eirin: since 2026-11-14 only the bullets of her constellations stand still, and her act stops them itself; every bullet that existed used to stop here, with a freeze)
                }
            }

            // Yuyuko: every bullet that leaves the top of the screen while her tree stands falls on like a petal (pink), straight down
            foreach (var (start, end) in TreeWindows(bosses))
            {
                bullets.Add(new TrajectoryOp
                {
                    Kind = TrajectoryOpKind.Fall, Time = start, End = end, Window = true, FallSpeed = fallSpeed(bosses, BossMechanic.ButterflyFans, start, end), FallTilt = DanmakusuBalance.YUYUKO_FALL_TILT_DEGREES, FallShare = DanmakusuBalance.YUYUKO_FALL_SHARE,
                    After = PinkFlower, // (straight down: they do not swing)
                });
            }

            // Kaguya: every beam (a slider's: the ones that turn are left alone) that leaves the top of the screen in her sections falls on, straight down, purple, in short pieces, as fast as Yuyuko's petals
            foreach (var (start, end) in TreeWindows(bosses, BossMechanic.ImpossibleRequests))
                beams.Add(new TrajectoryOp { Kind = TrajectoryOpKind.Fall, Time = start, End = end, Window = true, SkipRotating = true, FallSpeed = fallSpeed(bosses, BossMechanic.ImpossibleRequests, start, end), After = PurpleBeam });

            bullets.Sort((a, b) => a.Time.CompareTo(b.Time));
            beams.Sort((a, b) => a.Time.CompareTo(b.Time));
            bulletOps = bullets.ToArray();
            laserOps = beams.ToArray();
        }

        /// <summary>How fast what leaves the top falls in the window of a boss: by the speed of her bullets there.</summary>
        private static float fallSpeed(BossPeriod[] bosses, BossMechanic mechanic, double start, double end)
        {
            float speed = 0;

            foreach (var period in bosses)
            {
                if (period.Boss?.Mechanic == mechanic && period.ShootStart >= start - 1 && period.ShootStart <= end)
                    speed = Math.Max(speed, period.BulletSpeed);
            }

            return Math.Max(DanmakusuBalance.YUYUKO_FALL_MIN_SPEED, speed * DanmakusuBalance.YUYUKO_FALL_SPEED);
        }
    }
}
