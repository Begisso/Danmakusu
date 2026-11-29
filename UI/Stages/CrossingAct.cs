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
        // Chiyuri Kitashirakawa (2026-11-29, "Every 8th bullet crossed wall behind Chiyuri spawns straight laserbeam in movement direction. Every 8 beats she reshoots all crossed bullets in 10 rings at
        // 2x speed. With big golden flash warning").
        // The wall behind her is the edge of the screen that the line from the player through her meets beyond her (worked out every frame: she and the player move). All through her section every
        // bullet of a ring that goes out of the screen by that wall is remembered (at most CHIYURI_MOST), and every CHIYURI_BEAM_EVERY-th of them leaves a straight beam along the way it flew, across
        // the whole screen up to where it went out: see-through for CHIYURI_BEAM_PREVIEW_BEATS, then solid for CHIYURI_BEAM_BEATS, hurting like a slider body. Every CHIYURI_RESHOOT_EVERY_BEATS of her
        // section a big golden glow flashes on her for CHIYURI_WARN_BEATS, and then she shoots what went out since the last time again, from where she is, in CHIYURI_RINGS rings (CHIYURI_RING_GAP_BEATS
        // apart, the first bullet of each at the player), each bullet as it was but CHIYURI_SPEED times as fast. The bullets themselves fly on out (they are not taken).
        // What went out is seen frame by frame; a seek back forgets what went out after it and shoots the rings shot before it again.
        // ======================================================================================================================================================

        private sealed class CrossingAct : StageAct
        {
            private sealed class Volley
            {
                public double T;
                public bool Shot;
                public Vector2 From;
                public float Aim;
                public StoredBullet[] What = Array.Empty<StoredBullet>();
            }

            private readonly double beat;
            private readonly Volley[] volleys;
            private readonly List<StoredBullet> crossed = new List<StoredBullet>();
            private readonly List<(double T, Vector2 At, Vector2 Way)> beams = new List<(double, Vector2, Vector2)>();
            private readonly List<Vector2> line = new List<Vector2>(2);
            private readonly List<float> fades = new List<float>(2);
            private int crossings, firstBeam;
            private double behindAt = double.NaN;
            private int behind;

            public CrossingAct(BulletField f, BossPeriod period)
            {
                Period = period;
                beat = Math.Max(period.BeatLength, 1);

                var list = new List<Volley>();

                for (double t = period.ShootStart + beat * DanmakusuBalance.CHIYURI_RESHOOT_EVERY_BEATS; t <= period.End && list.Count < 4000; t += beat * DanmakusuBalance.CHIYURI_RESHOOT_EVERY_BEATS)
                    list.Add(new Volley { T = t });

                volleys = list.ToArray();
                Start = period.ShootStart;
                End = period.End + beat * (DanmakusuBalance.CHIYURI_RINGS * DanmakusuBalance.CHIYURI_RING_GAP_BEATS + 4) + 8000;
                AbsorbFrom = period.ShootStart;
                AbsorbTo = period.End;
            }

            private double beamLife => beat * (DanmakusuBalance.CHIYURI_BEAM_PREVIEW_BEATS + DanmakusuBalance.CHIYURI_BEAM_BEATS + 0.25);

            private float half(BulletField f) => f.stageBaseRadius(Period) * DanmakusuBalance.LASER_SIZE_SCALE * DanmakusuBalance.VolumeSizeScale(100);

            public override void Reset(BulletField f, double time)
            {
                crossed.Clear();
                beams.Clear();
                crossings = firstBeam = 0;
                behindAt = double.NaN;
                ClearBullets();

                foreach (var v in volleys)
                {
                    if (v.T > time)
                    {
                        v.Shot = false;
                        v.What = Array.Empty<StoredBullet>();
                    }
                    else if (v.Shot)
                        shoot(f, v); // (what was shot before stays shot)
                }
            }

            /// <summary>Which wall is behind her at <paramref name="t"/> (0 left, 1 right, 2 top, 3 bottom): the one the line from the player through her meets beyond her.</summary>
            private int behindWall(BulletField f, double t)
            {
                if (behindAt == t)
                    return behind;

                behindAt = t;
                Vector2 boss = f.bossPositionOf(Period), away = boss - f.characterPosition;
                Vector2 low = f.stageMin, high = f.stageMax;

                if (away.LengthSquared < 1f)
                {
                    // (the player on her: the wall nearest to her)
                    float[] gaps = { boss.X - low.X, high.X - boss.X, boss.Y - low.Y, high.Y - boss.Y };
                    behind = Array.IndexOf(gaps, Math.Min(Math.Min(gaps[0], gaps[1]), Math.Min(gaps[2], gaps[3])));
                    return behind;
                }

                float best = float.PositiveInfinity;
                behind = 2;

                void wall(int index, float along)
                {
                    if (along >= 0f && along < best)
                    {
                        best = along;
                        behind = index;
                    }
                }

                if (away.X < -1e-6f) wall(0, (low.X - boss.X) / away.X);
                if (away.X > 1e-6f) wall(1, (high.X - boss.X) / away.X);
                if (away.Y < -1e-6f) wall(2, (low.Y - boss.Y) / away.Y);
                if (away.Y > 1e-6f) wall(3, (high.Y - boss.Y) / away.Y);
                return behind;
            }

            /// <summary>A bullet that goes out of the screen by the wall behind her is remembered; every CHIYURI_BEAM_EVERY-th leaves a beam along its way. It flies on out.</summary>
            public override bool Takes(BulletField f, double t, Vector2 from, Vector2 to, BulletEmitter emitter, int bullet)
            {
                if (f.failed || t < Start || t > Period.End || emitter.Shape == BulletShape.Train)
                    return false;

                Vector2 low = f.stageMin, high = f.stageMax;
                bool wasIn = from.X >= low.X && from.X <= high.X && from.Y >= low.Y && from.Y <= high.Y;
                bool isOut = to.X < low.X || to.X > high.X || to.Y < low.Y || to.Y > high.Y;

                if (!wasIn || !isOut)
                    return false;

                // (where it went out, and by which wall)
                Vector2 delta = to - from;
                float u = float.PositiveInfinity;
                int wall = -1;

                void edge(int index, float along)
                {
                    if (along >= 0f && along < u)
                    {
                        u = along;
                        wall = index;
                    }
                }

                if (to.X < low.X) edge(0, (low.X - from.X) / delta.X);
                if (to.X > high.X) edge(1, (high.X - from.X) / delta.X);
                if (to.Y < low.Y) edge(2, (low.Y - from.Y) / delta.Y);
                if (to.Y > high.Y) edge(3, (high.Y - from.Y) / delta.Y);

                if (wall < 0 || wall != behindWall(f, t))
                    return false;

                Vector2 at = from + delta * Math.Clamp(u, 0f, 1f);
                ChiyuriCrossed++;

                if (crossed.Count < DanmakusuBalance.CHIYURI_MOST)
                    crossed.Add(f.makeStored(emitter, t));

                if (crossings++ % DanmakusuBalance.CHIYURI_BEAM_EVERY == 0 && delta.LengthSquared > 1e-8f)
                {
                    beams.Add((t, at, Vector2.Normalize(delta)));
                    ChiyuriBeams++;
                }

                return false;
            }

            public override void Update(BulletField f, double now)
            {
                if (f.failed)
                    return;

                // (beams long over are passed over)
                while (firstBeam < beams.Count && now - beams[firstBeam].T > beamLife + 100)
                    firstBeam++;

                foreach (var v in volleys)
                {
                    if (v.T > now)
                        break;

                    if (v.Shot)
                        continue;

                    v.Shot = true;
                    v.From = f.bossPositionOf(Period);
                    Vector2 toPlayer = f.characterPosition - v.From;
                    v.Aim = toPlayer.LengthSquared > 1f ? MathF.Atan2(toPlayer.Y, toPlayer.X) : MathF.PI / 2f;
                    v.What = crossed.ToArray();
                    crossed.Clear();
                    shoot(f, v);
                }
            }

            /// <summary>What went out of her wall, shot again in CHIYURI_RINGS rings from where she was, the first bullet of each ring at the player, twice as fast.</summary>
            private void shoot(BulletField f, Volley v)
            {
                int rings = DanmakusuBalance.CHIYURI_RINGS, total = v.What.Length;

                for (int j = 0; j < rings; j++)
                {
                    int count = (total - j + rings - 1) / rings;

                    if (count <= 0)
                        continue;

                    double t0 = v.T + j * beat * DanmakusuBalance.CHIYURI_RING_GAP_BEATS;

                    for (int m = 0; m < count; m++)
                    {
                        var stored = v.What[j + m * rings];
                        float angle = v.Aim + m * MathF.Tau / count + (j % 2) * MathF.PI / count; // (every second ring turned half a step)
                        Vector2 way = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                        Vector2 velocity = way * stored.Speed * DanmakusuBalance.CHIYURI_SPEED;

                        AddBullet(new StageBullet
                        {
                            T0 = t0,
                            P0 = v.From + way * DanmakusuBalance.SPIRAL_SPAWN_RADIUS,
                            V = velocity,
                            Radius = stored.Radius,
                            Hit = stored.Hit,
                            Style = stored.Style,
                            Shape = stored.Shape,
                            Tint = stored.Tint,
                            TintAmount = stored.TintAmount,
                            Shade = stored.Shade,
                            Until = t0 + f.stageLife(velocity),
                        });

                        ChiyuriReshot++;
                    }
                }
            }

            /// <summary>The beams that went-out bullets left: see-through first, then solid, fading at the end.</summary>
            public override void DrawBeams(BulletField f, double t, ref int beamCount, ref int pointTotal)
            {
                if (f.failed)
                    return;

                var core = new Color4(1f, 0.98f, 0.86f, 1f);
                var border = DanmakusuBalance.BorderColour(new Color4(0.92f, 0.72f, 0.16f, 1f)); // (her gold)
                float width = half(f), length = Vector2.Distance(f.stageMin, f.stageMax) * 1.3f;

                for (int i = firstBeam; i < beams.Count; i++)
                {
                    var (t0, at, way) = beams[i];

                    if (t0 > t)
                        break;

                    float alpha = alphaOf(t - t0, out bool solid);

                    if (alpha < 0.01f)
                        continue;

                    line.Clear();
                    fades.Clear();
                    line.Add(at - way * length);
                    line.Add(at);
                    fades.Add(alpha);
                    fades.Add(alpha);
                    f.addPlainBeam(line, width, core, border, ref beamCount, ref pointTotal, null, fades, null, solid ? 0.4f : 0f);
                }
            }

            /// <summary>How much of a beam is there <paramref name="age"/> ms after it was left, and whether it hurts.</summary>
            private float alphaOf(double age, out bool solid)
            {
                double preview = beat * DanmakusuBalance.CHIYURI_BEAM_PREVIEW_BEATS, over = preview + beat * DanmakusuBalance.CHIYURI_BEAM_BEATS;
                solid = age >= preview && age < over;

                if (age < 0 || age >= over + beat * 0.25)
                    return 0f;

                if (age < preview)
                    return DanmakusuBalance.BEAM_PREVIEW_ALPHA * smoothStep(age / (beat * 0.25));

                return 1f - smoothStep((age - over) / (beat * 0.25));
            }

            public override bool Hurts(BulletField f, double now)
            {
                if (f.failed)
                    return false;

                Vector2 player = f.characterPosition;
                float reach = half(f) * DanmakusuBalance.BULLET_HITBOX_SCALE + DanmakusuBalance.PLAYER_HITBOX_RADIUS, length = Vector2.Distance(f.stageMin, f.stageMax) * 1.3f;

                for (int i = firstBeam; i < beams.Count; i++)
                {
                    var (t0, at, way) = beams[i];

                    if (t0 > now)
                        break;

                    alphaOf(now - t0, out bool solid);

                    if (solid && distanceToSegment(player, at - way * length, at) <= reach)
                        return true;
                }

                return false;
            }

            /// <summary>Her warning before every volley: a big golden glow on her that flashes faster and brighter, and a golden ring closing in on her.</summary>
            public override void Draw(BulletField f, double t)
            {
                if (f.failed)
                    return;

                double warn = beat * DanmakusuBalance.CHIYURI_WARN_BEATS;
                var gold = new Color4(1f, 0.8f, 0.22f, 1f);

                foreach (var v in volleys)
                {
                    if (v.T - warn > t)
                        break;

                    double u = (t - (v.T - warn)) / warn;

                    if (u < 0 || u > 1.15)
                        continue;

                    Vector2 at = f.bossVisualOf(Period);
                    float size = f.circleRadius * DanmakusuBalance.CHIYURI_FLASH_SIZE * 2f;

                    if (u <= 1)
                    {
                        float pulse = 0.5f + 0.5f * MathF.Cos((float)(u * u * Math.PI * 2 * 4)); // (four flashes, each quicker)
                        float level = smoothStep(u / 0.2) * (0.35f + 0.65f * pulse) * (0.5f + 0.5f * (float)u);
                        f.stageFront.Add(StageTexture.Glow, at, new Vector2(size * (0.7f + 0.3f * (float)u)), 0f, level, gold, additive: true);
                        f.stageRipple.AddRing(at, size * 0.5f * (1f - (float)u * 0.8f), Math.Max(1.5f, f.circleRadius * 0.12f), level * 0.8f, gold);
                    }
                    else
                    {
                        // (as the rings go: one bright burst, dying away)
                        float level = 1f - (float)((u - 1) / 0.15);
                        f.stageFront.Add(StageTexture.Glow, at, new Vector2(size * 1.2f), 0f, level, gold, additive: true);
                    }
                }
            }
        }
    }
}
