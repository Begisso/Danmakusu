using System;
using System.Collections.Generic;
using osu.Framework.Audio.Sample;
using osu.Game.Rulesets.Danmakusu.Bosses;
using osu.Game.Rulesets.Danmakusu.Bullets;

namespace osu.Game.Rulesets.Danmakusu.UI
{
    public partial class BulletField
    {
        // Rika (2026-11-29): in her pauses the circles and sliders are hidden, harmless and mute (what they fire comes from the edges: BossOps' FromWalls); her miniguns' sounds are looped here.

        /// <summary>(the bench, RIKA_BOUNCES=1) How many of Rika's bullets bounced off what: circles, sliders, the bosses' things; and how many times one flew into a beam and on through it (they do not bounce off beams).</summary>
        public static int RikaBeamPasses, RikaCircleBounces, RikaSliderBounces, RikaObjectBounces;

        /// <summary>(the bench, RIKA_BOUNCES=1) Count <see cref="RikaBeamPasses"/> (it costs: in the game it is not counted).</summary>
        public static bool RikaCountBeamPasses;

        /// <summary>(the bench, RIKA_BOUNCES=1) How many of Rika's bullets went into a beam of a boss's act and on through it; how far from the nearest beam's edge her bullets bounced off the bosses' things (under 6 px, 6-20, further).</summary>
        public static int RikaThingBeamPasses, RikaBeamPassesInPauses;

        public static readonly int[] RikaThingBounceGaps = new int[3];

        /// <summary>(the bench, RIKA_COST=1) What Rika's bounces cost: steps of the loop over her bullets, live bullets looked at, and the time in the circles' and the sliders' checks (Stopwatch ticks).</summary>
        public static bool RikaTimeBounces;

        public static long RikaLoopSteps, RikaLiveChecks, RikaCircleTicks, RikaSliderTicks;

        /// <summary>(the bench, RIKA_SCAN_ALL=1) Rika's bounces look through the circles and sliders from the first of the map, as before round 605 (the same bounces must come out).</summary>
        public static bool RikaScanFromFirst;

        /// <summary>(the bench, CHIYURI_PROBE=1) How many bullets went out of Chiyuri's wall, how many beams they left, how many bullets she shot again.</summary>
        public static int ChiyuriCrossed, ChiyuriBeams, ChiyuriReshot;

        /// <summary>(the bench, MAMIZOU_PROBE=1) How many of Mamizou's humans came out of the ring round the player, and of the bullets on the screen.</summary>
        public static int MamizouFromRing, MamizouFromScreen;

        /// <summary>(the bench, MAMIZOU_PROBE=1, round 613) Over every frame drawn: humans there, humans on the screen, humans drawn; and how many frames.</summary>
        public static long MamizouAliveSum, MamizouOnScreenSum, MamizouDrawnSum, MamizouFrames;

        /// <summary>(the bench, YUUMA_PROBE=1) How many bullets went out of the bottom in Yuuma's section, how many fell into her liquid, how many times it drained.</summary>
        public static int YuumaOut, YuumaIn, YuumaDrains;

        /// <summary>
        /// (the bench, YUUMA_PROBE=1, round 607) How high her splashes spout (px over the surface, the straight-up one of each: the highest and the sum, for the average), how far her surface's waves went
        /// (the most, and the sum of every frame's most, for the average), and how many ellipses lay on the surface at the most.
        /// </summary>
        public static float YuumaSplashMost, YuumaSplashSum, YuumaWaveMost, YuumaWaveSum;

        public static int YuumaSplashes, YuumaWaveFrames, YuumaSurfaceMost;

        public static bool YuumaProbing;

        /// <summary>(the bench, YUUMA_PROBE=1, round 613) The sizes (radii, px) of what fell into her liquid and of the splashes it made, added up.</summary>
        public static double YuumaFellSizeSum, YuumaSplashSizeSum;

        /// <summary>(the bench, YUUMA_PROBE=1, round 613) Her fans: how many, how many bullets in them, and their sizes as shares of a plain bullet's, added up.</summary>
        public static int YuumaFanCount, YuumaFanBullets;

        public static double YuumaFanSizeShare;

        /// <summary>(the bench, HIT_TIMES=1) What of Rikako's hurt last: a part of a satellite, its beam or its grid (round 609).</summary>
        public static string RikakoHurtBy = "";

        /// <summary>(the bench, RIKAKO_ARROWS=1 with DRAW_AT) Told of every arrow where a rock will come in, at the moment drawn: the screen, where it comes in, its way, where the arrow is.</summary>
        public static Action<string>? RikakoArrowProbe;

        /// <summary>Rika's bullets bounce once the frame's beams are drawn, so that they know where the beams are now (they go through them, 2026-11-29).</summary>
        private void bounceRikaBullets(double now)
        {
            if (failed)
                return;

            foreach (var act in stageActs)
            {
                if (act is MinigunAct minigun)
                    minigun.AfterBeams(this, now);
            }
        }

        /// <summary>(the bench, RIKA_SPIN=1) Her attack's barrels at <paramref name="t"/>: how fast they turn, whether they fire, when it warns and begins, its first shot.</summary>
        public (double Speed, bool Fires, double Warn, double Start, double FirstShot)? RikaSpinProbe(double t)
        {
            foreach (var act in stageActs)
            {
                if (act is MinigunAct minigun && minigun.SpinProbe(t) is { } seen)
                    return seen;
            }

            return null;
        }

        /// <summary>Is Rika on the map (her pictures are loaded only then)?</summary>
        private bool rikaOnMap => Array.Exists(bosses, period => period.Boss?.Mechanic == BossMechanic.Miniguns);

        private (double Start, double End)[]? rikaPauses;

        /// <summary>Rika's pauses (not in a spinner): the circles and sliders are hidden, harmless and mute then.</summary>
        private (double Start, double End)[] rikaPauseWindows
        {
            get
            {
                if (rikaPauses != null)
                    return rikaPauses;

                var list = new List<(double, double)>();

                foreach (var period in bosses)
                {
                    if (period.Boss?.Mechanic == BossMechanic.Miniguns && period.Kind != BossKind.Spinner)
                        list.AddRange(BossOps.PausesWithTail(period));
                }

                return rikaPauses = list.ToArray();
            }
        }

        /// <summary>Has Rika pauses on this map (the playfield hides and mutes the circles and sliders in them).</summary>
        public bool HasRikaPauses => rikaPauseWindows.Length > 0;

        /// <summary>Is <paramref name="t"/> in one of Rika's pauses?</summary>
        public bool RikaPauseAt(double t)
        {
            foreach (var (start, end) in rikaPauseWindows)
            {
                if (t >= start && t < end)
                    return true;
            }

            return false;
        }

        private readonly List<SampleChannel> rikaChannels = new List<SampleChannel>();
        private int rikaPlaying;

        /// <summary>
        /// Rika's miniguns: while they fire in an attack the looped firing sound (rika_fire_loop, RIKA_LOOP_STACK copies started together: "make sure stack up several synced ones on top to make it
        /// louder"), in a pause the other one (rika_burst_loop, RIKA_PAUSE_LOOP_STACK copies); nothing while the game is paused, after a fail, or when neither fires.
        /// </summary>
        private void updateRikaSound(double now)
        {
            int wanted = 0;

            if (!failed && soundStillFrames < 8)
            {
                foreach (var act in stageActs)
                {
                    if (act is MinigunAct guns && guns.FiringAt(now) is int firing and > 0)
                    {
                        wanted = firing;
                        break;
                    }
                }
            }

            if (wanted == rikaPlaying)
                return;

            foreach (var channel in rikaChannels)
                fadingChannels.Add((channel, System.Diagnostics.Stopwatch.GetTimestamp(), channel.Volume.Value, 60));

            rikaChannels.Clear();
            rikaPlaying = wanted;

            if (wanted == 0)
                return;

            string name = wanted == 1 ? "rika_fire_loop" : "rika_burst_loop";

            if (!cueSamples.TryGetValue(name, out var loop) || loop == null)
                return;

            int copies = wanted == 1 ? DanmakusuBalance.RIKA_LOOP_STACK : DanmakusuBalance.RIKA_PAUSE_LOOP_STACK;

            for (int k = 0; k < copies; k++)
            {
                var channel = loop.GetChannel();
                channel.Looping = true;
                channel.Volume.Value = wanted == 1 ? DanmakusuBalance.RIKA_FIRE_VOLUME : 1.0; // (the attacks' a little quieter: round 611)
                rikaChannels.Add(channel);
            }

            // (started one right after the other, in the same frame: together)
            foreach (var channel in rikaChannels)
                channel.Play();
        }
    }
}
