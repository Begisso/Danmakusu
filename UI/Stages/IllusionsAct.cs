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
        // Mamizou Futatsuiwa (2026-11-29, "Records all bullets that passed through ring around player between 2x osu circle radius to 4x osu circle radius. Every 16 beats every second of those bullets
        // spawn on those rings evenly as a bullet sized wigglying (body parts themselves too) human shaped laserbeams, with 0 movement speed. They accelerate in 4 beats to 0.5x and choose direction to
        // player initially, with slooooowly homing ability for 8 beats. Every 8th bullet on the screen is also turns into human laserbeam. Warn about spawn with that ring flashing white", with a picture
        // of the shape: a white outline of a whole human, arms out and down, legs apart).
        // All through her section every bullet of a ring that goes into the ring round the player (MAMIZOU_RING_INNER to MAMIZOU_RING_OUTER circle radii from them) is counted. Every
        // MAMIZOU_EVERY_BEATS of her section the ring flashes white for MAMIZOU_WARN_BEATS, and then half of what was counted (at most MAMIZOU_MOST) comes out evenly round the middle of the ring as
        // humans of beam - their outline, MAMIZOU_HEIGHT plain bullets' radii tall, white with her purple, every limb and the head swinging on its own -, and every MAMIZOU_EVERY_ON_SCREEN-th bullet on
        // the screen right then becomes one where it is (taken: at most MAMIZOU_MOST_ON_SCREEN). They stand still, face the player, speed up over MAMIZOU_ACCEL_BEATS to MAMIZOU_SPEED times a plain
        // bullet's speed and turn towards the player at most MAMIZOU_TURN_DEGREES a beat for MAMIZOU_HOMING_BEATS, then fly straight on out. They hurt like a slider body.
        // They move frame by frame (in steps of 10 ms; the player is where they are then); a seek back loses those that were out and counts again from then.
        // Round 613 ("she is very performance heavy. Double the frequency of ring mechanic. human laserbeams movement does not change but they are always faced top"): the ring every MAMIZOU_EVERY_BEATS 8
        // (16 before), the bullets on the screen still every 16 (every MAMIZOU_SCREEN_EVERY_MARKS-th mark); every human upright, its head to the top of the screen, however it moves; drawn without the
        // glow round it (three layers of a beam, not six) and not at all off the screen - on the map the user played (Camellia, BRACE FOR FRICKING IMPACT [RELENTLESS]) about forty were drawn every frame,
        // each 23 points with a rounded bend at every one: the drawing, which the bench does not time (its logic was 2.5 ms a frame there, and the game's log had no slow second).
        // ======================================================================================================================================================

        private sealed class IllusionsAct : StageAct
        {
            private sealed class Human
            {
                public double Born;
                public Vector2 At;
                public float Heading;
                public float Speed;
                public float Phase;
                public bool Gone;
            }

            private readonly double beat;
            private readonly double[] marks;
            private readonly bool[] spawned, converted, converts; // (converts: whether bullets on the screen become humans at that mark - every MAMIZOU_SCREEN_EVERY_MARKS-th since round 613)
            private readonly List<Human> humans = new List<Human>();
            private readonly List<Vector2> line = new List<Vector2>(32);
            private int recorded, convertCount, convertedNow;
            private double convertTime = double.NaN, simTime = double.NaN;

            // (the outline of the human, as in the user's picture: x across, y down, the head at the top; with which part every point swings with)
            private static readonly (float X, float Y, int Part)[] outline =
            {
                (26, 12, 0), (30, 8, 1), (30, 3, 1), (26, 0, 1), (22, 3, 1), (22, 8, 1), (26, 12, 0), (34, 15, 0), (44, 26, 2), (41, 29, 2), (33, 21, 0), (33, 34, 0), (40, 52, 4), (35, 54, 4),
                (26, 38, 0), (17, 54, 5), (12, 52, 5), (19, 34, 0), (19, 21, 0), (11, 29, 3), (8, 26, 3), (18, 15, 0), (26, 12, 0),
            };

            // (what each part swings round: the neck, the shoulders, the hips)
            private static readonly Vector2[] pivots = { new Vector2(26, 27), new Vector2(26, 12), new Vector2(33, 17), new Vector2(19, 17), new Vector2(30, 36), new Vector2(22, 36) };

            public IllusionsAct(BossPeriod period)
            {
                Period = period;
                beat = Math.Max(period.BeatLength, 1);

                var list = new List<double>();

                for (double t = period.ShootStart + beat * DanmakusuBalance.MAMIZOU_EVERY_BEATS; t <= period.End && list.Count < 4000; t += beat * DanmakusuBalance.MAMIZOU_EVERY_BEATS)
                    list.Add(t);

                marks = list.ToArray();
                spawned = new bool[marks.Length];
                converted = new bool[marks.Length];
                converts = new bool[marks.Length];

                // (the ring every MAMIZOU_EVERY_BEATS - twice as often since round 613, "Double the frequency of ring mechanic" -, the bullets on the screen at every second mark, as often as before)
                for (int k = 0; k < marks.Length; k++)
                {
                    converts[k] = (k + 1) % DanmakusuBalance.MAMIZOU_SCREEN_EVERY_MARKS == 0;
                    converted[k] = !converts[k];
                }
                Start = period.ShootStart;
                End = period.End + 40000;
                AbsorbFrom = period.ShootStart;
                AbsorbTo = period.End + 1000;
            }

            private float inner(BulletField f) => f.circleRadius * DanmakusuBalance.MAMIZOU_RING_INNER;

            private float outer(BulletField f) => f.circleRadius * DanmakusuBalance.MAMIZOU_RING_OUTER;

            private float height(BulletField f) => f.stageBaseRadius(Period) * DanmakusuBalance.MAMIZOU_HEIGHT;

            private float half(BulletField f) => Math.Max(1.2f, f.stageBaseRadius(Period) * DanmakusuBalance.MAMIZOU_LINE);

            public override void Reset(BulletField f, double time)
            {
                humans.Clear();
                recorded = 0;
                convertTime = simTime = double.NaN;

                for (int k = 0; k < marks.Length; k++)
                {
                    if (marks[k] > time)
                    {
                        spawned[k] = false;
                        converted[k] = !converts[k];
                    }
                }
            }

            /// <summary>Counts what goes into the ring round the player; as a volley comes out, every eighth bullet on the screen is taken and becomes a human.</summary>
            public override bool Takes(BulletField f, double t, Vector2 from, Vector2 to, BulletEmitter emitter, int bullet)
            {
                if (f.failed || emitter.Shape == BulletShape.Train || emitter.Homing || t < Start)
                    return false;

                // (the volley's moment: every eighth bullet seen in that frame)
                for (int k = 0; k < marks.Length && marks[k] <= t; k++)
                {
                    if (converted[k])
                        continue;

                    if (convertTime != t)
                    {
                        convertTime = t;
                        convertCount = 0;
                    }

                    bool inside = to.X >= f.stageMin.X && to.X <= f.stageMax.X && to.Y >= f.stageMin.Y && to.Y <= f.stageMax.Y;

                    if (inside && convertCount++ % DanmakusuBalance.MAMIZOU_EVERY_ON_SCREEN == DanmakusuBalance.MAMIZOU_EVERY_ON_SCREEN - 1 && convertedNow < DanmakusuBalance.MAMIZOU_MOST_ON_SCREEN)
                    {
                        Vector2 toPlayer = f.characterPosition - to;
                        humans.Add(new Human { Born = t, At = to, Heading = MathF.Atan2(toPlayer.Y, toPlayer.X), Phase = hash01(bullet, humans.Count, 431) * MathF.Tau });
                        convertedNow++;
                        MamizouFromScreen++;
                        return true;
                    }

                    break;
                }

                if (t > Period.End)
                    return false;

                float a = Vector2.Distance(from, f.characterPosition), b = Vector2.Distance(to, f.characterPosition);
                bool wasIn = a >= inner(f) && a <= outer(f), isIn = b >= inner(f) && b <= outer(f);

                if (isIn && !wasIn)
                    recorded++;

                return false;
            }

            public override void Update(BulletField f, double now)
            {
                if (f.failed)
                    return;

                for (int k = 0; k < marks.Length && marks[k] <= now; k++)
                {
                    if (!spawned[k])
                    {
                        spawned[k] = true;
                        convertedNow = 0;
                        spawnRing(f, marks[k]);
                    }

                    // (the frame the bullets were taken in is over)
                    if (!converted[k] && ((!double.IsNaN(convertTime) && convertTime < now && convertTime >= marks[k]) || now > marks[k] + 250))
                        converted[k] = true;
                }

                step(f, now);
            }

            /// <summary>Half of what went into the ring comes out evenly round its middle, facing the player.</summary>
            private void spawnRing(BulletField f, double t)
            {
                int count = Math.Min(recorded / 2, DanmakusuBalance.MAMIZOU_MOST);
                recorded = 0;
                Vector2 player = f.characterPosition;
                float radius = (inner(f) + outer(f)) * 0.5f;

                for (int i = 0; i < count; i++)
                {
                    float angle = i * MathF.Tau / count;
                    Vector2 at = player + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius;
                    humans.Add(new Human { Born = t, At = at, Heading = angle + MathF.PI, Phase = hash01(i, count, 433) * MathF.Tau });
                    MamizouFromRing++;
                }
            }

            /// <summary>Moves the humans on to <paramref name="now"/>, in steps of 10 ms: speeding up, turning towards the player for a while, then straight on.</summary>
            private void step(BulletField f, double now)
            {
                if (double.IsNaN(simTime) || now < simTime)
                {
                    simTime = now;
                    return;
                }

                float top = stageBulletSpeed(Period) * DanmakusuBalance.MAMIZOU_SPEED;
                double accel = beat * DanmakusuBalance.MAMIZOU_ACCEL_BEATS, homing = beat * DanmakusuBalance.MAMIZOU_HOMING_BEATS;
                float turn = DanmakusuBalance.MAMIZOU_TURN_DEGREES * MathF.PI / 180f / (float)beat; // (radians per ms)
                Vector2 player = f.characterPosition;
                float margin = height(f) * 2f;

                while (simTime < now)
                {
                    double dt = Math.Min(10, now - simTime);
                    simTime += dt;

                    foreach (var h in humans)
                    {
                        if (h.Gone || simTime <= h.Born)
                            continue;

                        double age = simTime - h.Born;
                        h.Speed = top * (float)Math.Min(1, age / accel);

                        if (age < homing)
                        {
                            Vector2 toPlayer = player - h.At;
                            float wanted = MathF.Atan2(toPlayer.Y, toPlayer.X);
                            float apart = MathF.IEEERemainder(wanted - h.Heading, MathF.Tau);
                            h.Heading += Math.Clamp(apart, -turn * (float)dt, turn * (float)dt);
                        }

                        h.At += new Vector2(MathF.Cos(h.Heading), MathF.Sin(h.Heading)) * h.Speed * (float)dt;

                        // (out of the screen once it no longer turns: gone)
                        if (age > homing && (h.At.X < f.stageMin.X - margin || h.At.X > f.stageMax.X + margin || h.At.Y < f.stageMin.Y - margin || h.At.Y > f.stageMax.Y + margin))
                            h.Gone = true;
                    }
                }

                humans.RemoveAll(h => h.Gone);
            }

            /// <summary>The outline of human <paramref name="h"/> at <paramref name="t"/>, into <see cref="line"/>: its head the way it goes, every limb swinging.</summary>
            private void shape(BulletField f, Human h, Vector2 at, double t)
            {
                line.Clear();
                float scale = height(f) / 54f;
                float swing = DanmakusuBalance.MAMIZOU_WIGGLE;
                float time = (float)(t / 1000.0);

                // (upright, the head to the top of the screen, whichever way it goes - round 613, "movement does not change but they are always faced top"; the head pointed the way it went before)
                const float c = 1f, s = 0f;

                foreach (var (x, y, part) in outline)
                {
                    Vector2 p = new Vector2(x, y);

                    if (part > 0)
                    {
                        // (every part its own swing: the arms the most, the legs against them, the head a little)
                        float amount = part switch { 1 => 0.35f, 2 => 1f, 3 => -1f, 4 => -0.7f, _ => 0.7f };
                        float angle = swing * amount * MathF.Sin(time * MathF.Tau * (1.6f + 0.25f * part) + h.Phase + part);
                        Vector2 pivot = pivots[part], d = p - pivot;
                        float ca = MathF.Cos(angle), sa = MathF.Sin(angle);
                        p = pivot + new Vector2(d.X * ca - d.Y * sa, d.X * sa + d.Y * ca);
                    }

                    Vector2 local = (p - pivots[0]) * scale;
                    line.Add(at + new Vector2(local.X * c - local.Y * s, local.X * s + local.Y * c));
                }
            }

            /// <summary>Where human <paramref name="h"/> is at <paramref name="t"/>: as it was stepped, and straight on from there for a time to come (the autoplay's questions).</summary>
            private Vector2 placeAt(Human h, double t) => t <= simTime || double.IsNaN(simTime) ? h.At : h.At + new Vector2(MathF.Cos(h.Heading), MathF.Sin(h.Heading)) * h.Speed * (float)(t - simTime);

            public override void DrawBeams(BulletField f, double t, ref int beams, ref int pointTotal)
            {
                if (f.failed)
                    return;

                var core = new Color4(0.98f, 0.97f, 1f, 1f);
                var border = DanmakusuBalance.BorderColour(new Color4(0.62f, 0.38f, 0.95f, 1f)); // (the picture's purple)
                float width = half(f), reach = height(f);
                int onScreen = 0, drawn = 0;

                foreach (var h in humans)
                {
                    if (t < h.Born)
                        continue;

                    Vector2 at = placeAt(h, t);

                    if (at.X >= f.stageMin.X && at.X <= f.stageMax.X && at.Y >= f.stageMin.Y && at.Y <= f.stageMax.Y)
                        onScreen++;

                    // (one out of the screen is not drawn; and no glow round them - three layers of the beam, not six: round 613, "she is very performance heavy" - forty of them at once on a dense map,
                    // each 23 points with a rounded bend at every one)
                    if (at.X < f.stageMin.X - reach || at.X > f.stageMax.X + reach || at.Y < f.stageMin.Y - reach || at.Y > f.stageMax.Y + reach)
                        continue;

                    shape(f, h, at, t);
                    f.addPlainBeam(line, width, core, border, ref beams, ref pointTotal);
                    drawn++;
                }

                MamizouAliveSum += humans.Count;
                MamizouOnScreenSum += onScreen;
                MamizouDrawnSum += drawn;
                MamizouFrames++;
            }

            public override bool Hurts(BulletField f, double now)
            {
                if (f.failed || humans.Count == 0)
                    return false;

                Vector2 player = f.characterPosition;
                float reach = half(f) * DanmakusuBalance.BULLET_HITBOX_SCALE + DanmakusuBalance.PLAYER_HITBOX_RADIUS, near = height(f) * 0.75f + reach;

                foreach (var h in humans)
                {
                    if (now < h.Born)
                        continue;

                    Vector2 at = placeAt(h, now);

                    if (Vector2.DistanceSquared(at, player) > near * near)
                        continue;

                    shape(f, h, at, now);

                    for (int k = 0; k + 1 < line.Count; k++)
                    {
                        if (distanceToSegment(player, line[k], line[k + 1]) <= reach)
                            return true;
                    }
                }

                return false;
            }

            /// <summary>The ring round the player, faint all through her section; before every volley it flashes white.</summary>
            public override void Draw(BulletField f, double t)
            {
                if (f.failed || t < Start || t > Period.End + beat)
                    return;

                Vector2 player = f.characterPosition;
                float a = inner(f), b = outer(f), thin = Math.Max(1f, f.circleRadius * 0.06f);
                var faint = new Color4(0.75f, 0.6f, 0.95f, 1f);
                f.stageRipple.AddRing(player, a + thin, thin, 0.22f, faint);
                f.stageRipple.AddRing(player, b + thin, thin, 0.22f, faint);

                double warn = beat * DanmakusuBalance.MAMIZOU_WARN_BEATS;

                foreach (double mark in marks)
                {
                    if (mark - warn > t)
                        break;

                    if (t >= mark)
                        continue;

                    double u = (t - (mark - warn)) / warn;
                    float flash = smoothStep(u / 0.15) * (0.45f + 0.45f * MathF.Cos((float)(u * Math.PI * 2 * 4))); // (four flashes)
                    f.stageRipple.AddRing(player, b, (b - a) * 0.5f, flash * 0.55f, Color4.White);
                }
            }
        }
    }
}
