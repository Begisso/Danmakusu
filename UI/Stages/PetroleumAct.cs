using System;
using System.Collections.Generic;
using osu.Game.Rulesets.Danmakusu.Bullets;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Danmakusu.UI
{
    public partial class BulletField
    {
        // ======================================================================================================================================================
        // Yuuma Toutetsu (2026-11-29, "She herself shoots black fan of 5 dark purple ellipses that has fall direction bottom with 4x less acceleration, central one is shoot ballistically calculated to reach
        // player's initial position. Bullets that crossed bottom fill playfield with a dark purple transparent liquid above bullets layer (with liquid physics, hits like a slider, top is gapless ellipses
        // aimed through liquid surface). Bullets that are in liquid move in half speed. Once bullets hit liquid they send small waves through it and on hit position 3 half size black purple ellipses
        // gaiser to top. Liquid level can't raise above playfield half height (but waves can)"; "Liquid resets every 32 beats with releasing ellipse surface and all bullets that were in liquid. Yuyuko
        // free flower tree leave sound plays").
        // Every YUUMA_FAN_EVERY_BEATS of her attacks (in a spinner too) she throws a fan of YUUMA_FAN dark purple ellipses, YUUMA_FAN_DEGREES apart, falling with YUUMA_GRAVITY (a quarter of the fall of
        // a dying player): the middle one thrown so that its arc goes through where the player is as it is thrown (its speed about a plain bullet's), the others turned from it.
        // All through her section every bullet that goes out of the bottom of the screen raises a dark purple, see-through liquid by YUUMA_RISE_PX, up to half the screen's height; it is drawn over the
        // bullets, its surface waves (a row of columns that pull on their neighbours: what falls in kicks it), being in it hurts like a slider body, and its surface is a row of ellipses side by side,
        // pointing up through it. A bullet of a ring that falls into it is taken and goes on as hers at half its speed (as do her own, their fall a quarter as strong); where it went in the surface is
        // kicked down and YUUMA_GEYSER ellipses half a plain bullet's size spout up out of it. Every YUUMA_RESET_BEATS of her section the liquid drains with the sound of Yuyuko's petals: the ellipses of
        // its surface fly up as they point, and everything in it gets its whole speed back.
        // The liquid is worked out frame by frame (steps of 8 ms); a seek back empties it.
        // Round 607 ("Yuuma toutetsu - surface ellipses removed. Water splash height quadrupled. Waving amplitude doubled"): no row of ellipses on its surface any more (nor flying up as it drains); the
        // splashes spout twice as fast (YUUMA_GEYSER_SPEED 2.4: four times as high under the same fall), and every kick of the surface is twice as strong (YUUMA_WAVE_KICK 0.24: the waves twice as high).
        // Round 613 ("her ballistic ellipses size and bullet counts doubled. liquid splash bullets gravity halved, height additionally doubled"; "splash bullets size depend on size of bullets which
        // entered liquid but halved"): her fans are YUUMA_FAN 10 ellipses YUUMA_FAN_DEGREES 7.5 apart (as wide a fan, the middle two on either side of the aim), YUUMA_FAN_SIZE twice a plain bullet's
        // size; the splashes fall with YUUMA_GEYSER_GRAVITY, half her fans' fall - twice as high at the same speed -, each half the size of what fell in (YUUMA_GEYSER_SIZE of its radius).
        // ======================================================================================================================================================

        private sealed class PetroleumAct : StageAct
        {
            private const int columns = 96;
            private const double step_ms = 8;

            private readonly double beat;
            private readonly double[] fans;
            private readonly double[] resets;
            private readonly bool[] fanKnown, resetDone;
            private readonly float[] wave = new float[columns], waveSpeed = new float[columns];
            private readonly List<int> inside = new List<int>(); // (her bullets in the liquid)
            private readonly List<int> falling = new List<int>(); // (her fans' bullets, until they are in it)
            private float level, drainFrom;
            private double simTime = double.NaN, drainAt = double.NaN;

            public PetroleumAct(BossPeriod period)
            {
                Period = period;
                beat = Math.Max(period.BeatLength, 1);

                var list = new List<double>();

                foreach (var (start, end) in BossOps.Attacks(period))
                {
                    for (double t = Math.Max(start, period.ShootStart); t < end && list.Count < 8000; t += beat * DanmakusuBalance.YUUMA_FAN_EVERY_BEATS)
                        list.Add(t);
                }

                fans = list.ToArray();
                fanKnown = new bool[fans.Length];

                var drains = new List<double>();

                for (double t = period.ShootStart + beat * DanmakusuBalance.YUUMA_RESET_BEATS; t <= period.End && drains.Count < 4000; t += beat * DanmakusuBalance.YUUMA_RESET_BEATS)
                    drains.Add(t);

                drains.Add(period.End); // (it drains as her section ends too)
                resets = drains.ToArray();
                resetDone = new bool[resets.Length];
                Start = period.ShootStart;
                End = period.End + 20000;
                AbsorbFrom = period.ShootStart;
                AbsorbTo = period.End;
                Array.Fill(aheadAt, double.NaN);
            }

            private float plainSpeed => stageBulletSpeed(Period);

            private static float bottom(BulletField f) => f.stageMax.Y;

            private static float most(BulletField f) => (f.stageMax.Y - f.stageMin.Y) * 0.5f;

            /// <summary>How high the surface's wave is over <paramref name="x"/> (up is plus).</summary>
            private float waveAt(BulletField f, float x) => waveAt(f, x, wave);

            private static float waveAt(BulletField f, float x, float[] wave)
            {
                float u = (x - f.stageMin.X) / Math.Max(f.stageMax.X - f.stageMin.X, 1f) * (columns - 1);
                int i = Math.Clamp((int)MathF.Floor(u), 0, columns - 2);
                float frac = Math.Clamp(u - i, 0f, 1f);
                return wave[i] * (1 - frac) + wave[i + 1] * frac;
            }

            /// <summary>The surface's height on the screen over <paramref name="x"/> (y; below the bottom when it is empty).</summary>
            private float surfaceAt(BulletField f, float x) => level < 0.5f ? bottom(f) + 50f : bottom(f) - level - waveAt(f, x);

            private bool wet(BulletField f, Vector2 p) => level >= 0.5f && p.Y >= surfaceAt(f, p.X) && p.X >= f.stageMin.X - 20f && p.X <= f.stageMax.X + 20f;

            private void kick(BulletField f, float x, float strength)
            {
                int i = Math.Clamp((int)MathF.Round((x - f.stageMin.X) / Math.Max(f.stageMax.X - f.stageMin.X, 1f) * (columns - 1)), 0, columns - 1);
                waveSpeed[i] -= strength;

                if (i > 0) waveSpeed[i - 1] -= strength * 0.5f;
                if (i < columns - 1) waveSpeed[i + 1] -= strength * 0.5f;
            }

            private void rise(BulletField f) => level = Math.Min(level + DanmakusuBalance.YUUMA_RISE_PX, most(f));

            public override void Reset(BulletField f, double time)
            {
                ClearBullets();
                inside.Clear();
                falling.Clear();
                level = 0f;
                Array.Clear(wave);
                Array.Clear(waveSpeed);
                simTime = drainAt = double.NaN;
                Array.Fill(aheadAt, double.NaN);

                for (int k = 0; k < fans.Length; k++)
                {
                    if (fans[k] > time)
                        fanKnown[k] = false;
                }

                for (int k = 0; k < resets.Length; k++)
                    resetDone[k] = resets[k] <= time;
            }

            /// <summary>A bullet of a ring that goes out of the bottom raises the liquid; one that falls into the liquid is taken and goes on as hers, half as fast, kicking the surface and spouting.</summary>
            public override bool Takes(BulletField f, double t, Vector2 from, Vector2 to, BulletEmitter emitter, int bullet)
            {
                if (f.failed || t < Start || t > Period.End || emitter.Shape == BulletShape.Train)
                    return false;

                if (from.Y <= bottom(f) && to.Y > bottom(f) && !wet(f, from))
                {
                    rise(f);
                    YuumaOut++;
                    return false;
                }

                if (wet(f, from) || !wet(f, to))
                    return false;

                Vector2 seen = (to - from) / (float)Math.Max(t - ScanPrevious, 1e-3);
                var stored = f.makeStored(emitter, t);
                int index = Bullets.Count;
                AddBullet(f.makeStageBullet(stored, emitter, bullet, t, to, seen * DanmakusuBalance.YUUMA_SLOW));

                if (Bullets.Count <= index)
                    return false;

                var b = Bullets[index];
                b.Untraced = true;
                Bullets[index] = b;
                inside.Add(index);
                splash(f, t, to, emitter.VisualRadius);
                YuumaIn++;
                return true;
            }

            /// <summary>Where something <paramref name="fell"/> px in radius falls in: the surface is kicked down there, and three ellipses half its size spout up out of it.</summary>
            private void splash(BulletField f, double t, Vector2 at, float fell)
            {
                kick(f, at.X, DanmakusuBalance.YUUMA_WAVE_KICK);
                float radius = Math.Max(fell, 1f) * DanmakusuBalance.YUUMA_GEYSER_SIZE; // (half what fell in: round 613)

                if (YuumaProbing)
                {
                    YuumaFellSizeSum += fell;
                    YuumaSplashSizeSum += radius;
                }
                float fan = DanmakusuBalance.YUUMA_GEYSER_FAN_DEGREES * MathF.PI / 180f;
                Vector2 top = new Vector2(at.X, surfaceAt(f, at.X) - 1f);

                for (int k = 0; k < DanmakusuBalance.YUUMA_GEYSER; k++)
                {
                    float angle = -MathF.PI / 2f + fan * (k / (float)Math.Max(DanmakusuBalance.YUUMA_GEYSER - 1, 1) - 0.5f);
                    Vector2 velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * plainSpeed * DanmakusuBalance.YUUMA_GEYSER_SPEED;
                    var spout = dark(f, t, top, velocity, radius, true, DanmakusuBalance.YUUMA_GEYSER_GRAVITY);
                    AddBullet(spout);

                    // (the bench: how high the straight-up one rises - its highest point on its own flight, followed every 4 ms)
                    if (YuumaProbing && k == DanmakusuBalance.YUUMA_GEYSER / 2)
                    {
                        float highest = 0f;

                        for (double age = 0; age < 20000; age += 4)
                        {
                            float rose = top.Y - stageBulletPosition(spout, t + age).Y;

                            if (rose < highest - 1f)
                                break;

                            highest = Math.Max(highest, rose);
                        }

                        YuumaSplashMost = Math.Max(YuumaSplashMost, highest);
                        YuumaSplashSum += highest;
                        YuumaSplashes++;
                    }
                }
            }

            /// <summary>One of her dark purple ellipses (black-edged), falling (with <paramref name="gravity"/>, or her fans' fall).</summary>
            private StageBullet dark(BulletField f, double t0, Vector2 from, Vector2 velocity, float radius, bool falls, float gravity = DanmakusuBalance.YUUMA_GRAVITY)
            {
                Vector2 acc = falls ? new Vector2(0f, gravity) : Vector2.Zero;
                double until = 30000;

                // (when it has fallen out of the bottom)
                if (falls)
                {
                    float drop = bottom(f) + 60f - from.Y, g = gravity;
                    until = (-velocity.Y + MathF.Sqrt(Math.Max(velocity.Y * velocity.Y + 2f * g * drop, 0f))) / g;
                }

                return new StageBullet
                {
                    T0 = t0,
                    P0 = from,
                    V = velocity,
                    Acc = acc,
                    Radius = radius,
                    Hit = radius * DanmakusuBalance.BULLET_HITBOX_SCALE,
                    Style = f.comboStyle(0, true, Period.Rank),
                    Shape = BulletShape.Ellipse,
                    Tint = BulletRenderer.TINT_DARK_PURPLE,
                    TintAmount = 1f,
                    Untraced = true,
                    Until = t0 + Math.Min(until, 30000),
                };
            }

            public override void Update(BulletField f, double now)
            {
                if (f.failed)
                    return;

                float g = DanmakusuBalance.YUUMA_GRAVITY;

                // her fans
                for (int k = 0; k < fans.Length && fans[k] <= now; k++)
                {
                    if (fanKnown[k])
                        continue;

                    fanKnown[k] = true;
                    Vector2 from = f.bossPositionOf(Period), target = f.characterPosition;
                    Vector2 aim = ballistic(from, target, g, plainSpeed);
                    float apart = DanmakusuBalance.YUUMA_FAN_DEGREES * MathF.PI / 180f;

                    for (int i = 0; i < DanmakusuBalance.YUUMA_FAN; i++)
                    {
                        float turn = apart * (i - (DanmakusuBalance.YUUMA_FAN - 1) * 0.5f);
                        int index = Bullets.Count;
                        AddBullet(dark(f, fans[k], from, turned(aim, turn), f.stageBaseRadius(Period) * DanmakusuBalance.YUUMA_FAN_SIZE, true)); // (twice a plain bullet's size: round 613)

                        if (Bullets.Count > index)
                        {
                            falling.Add(index);

                            if (YuumaProbing)
                            {
                                YuumaFanBullets++;
                                YuumaFanSizeShare += Bullets[index].Radius / f.stageBaseRadius(Period);
                            }
                        }
                    }

                    if (YuumaProbing)
                        YuumaFanCount++;
                }

                // the liquid's surface, in steps of 8 ms
                if (double.IsNaN(simTime) || now < simTime)
                    simTime = now;

                while (simTime + step_ms <= now)
                {
                    simTime += step_ms;
                    stepWave();

                    // (it drains over a beat as it is let go)
                    if (!double.IsNaN(drainAt))
                    {
                        double u = (simTime - drainAt) / beat;
                        level = u >= 1 ? 0f : drainFrom * (1f - (float)u);

                        if (u >= 1)
                            drainAt = double.NaN;
                    }
                }

                // her own that fall into it go on half as fast (their fall a quarter as strong: half the speed of time); those in it that go out of the bottom raise it
                for (int k = falling.Count - 1; k >= 0; k--)
                {
                    int i = falling[k];
                    var b = Bullets[i];

                    if (now < b.T0)
                        continue;

                    Vector2 at = stageBulletPosition(b, now);

                    if (now > b.Until || at.Y > bottom(f) + 50f)
                    {
                        falling.RemoveAt(k);
                        continue;
                    }

                    if (!wet(f, at))
                        continue;

                    float age = (float)(now - b.T0);
                    b.V = (b.V + b.Acc * age) * DanmakusuBalance.YUUMA_SLOW;
                    b.Acc *= DanmakusuBalance.YUUMA_SLOW * DanmakusuBalance.YUUMA_SLOW;
                    b.P0 = at;
                    b.T0 = now;
                    b.Until = now + 30000;
                    Bullets[i] = b;
                    falling.RemoveAt(k);
                    inside.Add(i);
                    splash(f, now, at, b.Radius);
                    YuumaIn++;
                }

                for (int k = inside.Count - 1; k >= 0; k--)
                {
                    var b = Bullets[inside[k]];

                    if (stageBulletPosition(b, now).Y > bottom(f))
                    {
                        if (b.Switch <= 0 || now < b.Switch)
                            rise(f);

                        b.Until = Math.Min(b.Until, now + 50);
                        Bullets[inside[k]] = b;
                        inside.RemoveAt(k);
                        YuumaOut++;
                    }
                }

                // every so often it drains, and lets go of its surface and of all that is in it
                for (int k = 0; k < resets.Length && resets[k] <= now; k++)
                {
                    if (resetDone[k])
                        continue;

                    resetDone[k] = true;
                    release(f, resets[k], now);
                }

                // (the bench: how far the surface's waves go, and how many ellipses lie on it - none since round 607)
                if (YuumaProbing && level >= 0.5f)
                {
                    float most = 0f;

                    foreach (float w in wave)
                        most = Math.Max(most, Math.Abs(w));

                    YuumaWaveMost = Math.Max(YuumaWaveMost, most);
                    YuumaWaveSum += most;
                    YuumaWaveFrames++;
                    YuumaSurfaceMost = Math.Max(YuumaSurfaceMost, countStill());
                }
            }

            /// <summary>(the bench) How many of her bullets lie still (what the surface's ellipses were: none should be).</summary>
            private int countStill()
            {
                int still = 0;

                foreach (var b in Bullets)
                {
                    if (b.Still)
                        still++;
                }

                return still;
            }

            private void stepWave() => stepWave(wave, waveSpeed);

            private static void stepWave(float[] wave, float[] waveSpeed)
            {
                float stiff = DanmakusuBalance.YUUMA_WAVE_STIFF, back = DanmakusuBalance.YUUMA_WAVE_BACK, damp = DanmakusuBalance.YUUMA_WAVE_DAMP;

                for (int i = 0; i < columns; i++)
                {
                    float left = wave[Math.Max(i - 1, 0)], right = wave[Math.Min(i + 1, columns - 1)];
                    waveSpeed[i] += (float)step_ms * (stiff * (left + right - 2f * wave[i]) - back * wave[i] - damp * waveSpeed[i]);
                }

                for (int i = 0; i < columns; i++)
                    wave[i] += waveSpeed[i] * (float)step_ms;
            }

            // (the waves at moments to come, for the autoplay's questions: worked on from the frame's on copies, a few moments kept until the waves step on - round 607, when twice as high waves rose on
            // the autoplay that was asking about the surface as it was: 4 hits in 60 s)
            private const int ahead_slots = 8;
            private readonly float[][] aheadWave = makeSlots(), aheadSpeed = makeSlots();
            private readonly double[] aheadAt = new double[ahead_slots], aheadFrom = new double[ahead_slots];
            private int aheadNext;

            private static float[][] makeSlots()
            {
                var slots = new float[ahead_slots][];

                for (int k = 0; k < ahead_slots; k++)
                    slots[k] = new float[columns];

                return slots;
            }

            /// <summary>The surface's waves at <paramref name="t"/>: as they are, or for a moment to come (at most a second on) worked on from them.</summary>
            private float[] wavesAt(double t)
            {
                if (double.IsNaN(simTime) || t < simTime + step_ms)
                    return wave;

                t = Math.Min(t, simTime + 1000);

                for (int k = 0; k < ahead_slots; k++)
                {
                    if (aheadAt[k] == t && aheadFrom[k] == simTime)
                        return aheadWave[k];
                }

                int slot = aheadNext;
                aheadNext = (aheadNext + 1) % ahead_slots;
                Array.Copy(wave, aheadWave[slot], columns);
                Array.Copy(waveSpeed, aheadSpeed[slot], columns);

                for (double s = simTime; s + step_ms <= t; s += step_ms)
                    stepWave(aheadWave[slot], aheadSpeed[slot]);

                aheadAt[slot] = t;
                aheadFrom[slot] = simTime;
                return aheadWave[slot];
            }

            /// <summary>Everything in it gets its whole speed back; the liquid drains over a beat; Yuyuko's petals sound.</summary>
            private void release(BulletField f, double t, double now)
            {
                foreach (int i in inside)
                {
                    var b = Bullets[i];

                    if (b.Switch > 0)
                        continue;

                    float age = (float)Math.Max(t - b.T0, 0);
                    b.Switch = t;
                    b.V2 = (b.V + b.Acc * age) / DanmakusuBalance.YUUMA_SLOW;
                    b.Acc2 = b.Acc / (DanmakusuBalance.YUUMA_SLOW * DanmakusuBalance.YUUMA_SLOW);
                    b.Until = t + f.stageLife(b.V2) + 2000;
                    Bullets[i] = b;
                }

                inside.Clear();
                drainAt = t;
                drainFrom = level;
                YuumaDrains++;

                if (now - t < 250)
                    f.playStageSound("yuyuko_petals");
            }

            /// <summary>
            /// The velocity to throw something from <paramref name="from"/> with a pull of <paramref name="g"/> straight down so that its arc goes through <paramref name="to"/>, about <paramref name="speed"/>
            /// fast (the flight time whose speed is nearest to it).
            /// </summary>
            private static Vector2 ballistic(Vector2 from, Vector2 to, float g, float speed)
            {
                Vector2 best = Vector2.Normalize(to - from + new Vector2(0f, 1e-3f)) * speed;
                float bestMiss = float.MaxValue;

                for (double flight = 100; flight <= 20000; flight += 25)
                {
                    float tau = (float)flight;
                    Vector2 v = (to - from) / tau - new Vector2(0f, 0.5f * g * tau);
                    float miss = Math.Abs(v.Length - speed);

                    if (miss < bestMiss)
                    {
                        bestMiss = miss;
                        best = v;
                    }
                }

                return best;
            }

            /// <summary>Being in it hurts like a slider body; asked about a moment to come (the autoplay), its waves as they will be then.</summary>
            public override bool Hurts(BulletField f, double now)
            {
                if (f.failed || level < 2f || !double.IsNaN(drainAt))
                    return false;

                Vector2 p = f.characterPosition + new Vector2(0f, DanmakusuBalance.PLAYER_HITBOX_RADIUS);

                if (p.X < f.stageMin.X - 20f || p.X > f.stageMax.X + 20f)
                    return false;

                return p.Y >= bottom(f) - level - waveAt(f, p.X, wavesAt(now));
            }

            /// <summary>The liquid, over the bullets: a see-through dark purple column for every step of its surface.</summary>
            public override void Draw(BulletField f, double t)
            {
                if (f.failed || level < 0.5f)
                    return;

                float width = (f.stageMax.X - f.stageMin.X) / (columns - 1);
                var purple = new Color4(0.22f, 0.06f, 0.3f, 1f);

                for (int i = 0; i < columns; i++)
                {
                    float x = f.stageMin.X + i * width;
                    float top = surfaceAt(f, x), floor = bottom(f) + 4f;

                    if (floor - top < 0.5f)
                        continue;

                    f.stageFront.Add(StageTexture.Solid, new Vector2(x, (top + floor) * 0.5f), new Vector2(width, floor - top), 0f, DanmakusuBalance.YUUMA_ALPHA, purple);
                }
            }
        }
    }
}
