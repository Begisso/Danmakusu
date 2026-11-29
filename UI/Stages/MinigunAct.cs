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
        // Rika (2026-11-29, "During attacks 4 Miniguns spawn on wall behind. Minigun preparation sfx 0:19 is warning sound. 0:35 shooting sound in loop (make sure stack up several synced ones on top to make
        // it louder). Miniguns barells should spin. ... they all shoot parallel, to the opposite wall, blooming and glowing orange ellipses, very dense, spread in 30 degree. However they ricochet from osu
        // objects and laserbeams. Dim arrea around ellipse bullets. While shooting Rika stays on the position where she initially spawned. During pause Rika is on the centre, miniguns move away and respawn
        // on the corners pointing at player. ... Miniguns shoot with one stream of ellipse each at player, with 0:01 shooting sounds instead, twice less frequently. Interface shows up blinking, middle area
        // is transparent, edges are out of playfield slightly. Tech circle during pause also under player, its parts spinning in opposite directions to each other, also four blue triangle arrows around
        // that tech circle pointing at player too"; the same day: "shake happens during shots", "minigun bullets ricochet from bosses special objects too (like moons, boats, anchors, and others)").
        // (The first rounds' timing below - sliding out as the attack begins, firing after the spin-up - is as it was until round 607: see the end.)
        // In every attack RIKA_GUNS miniguns (the user's M134, its six barrels drawn turning: StageTexture.RikaGun0..5 shown one after the other every 16 ms while they turn at full speed) slide out of the
        // wall behind her - the one the line from the player through her meets beyond her, as the attack begins - evenly along it, pointing straight across. They spin up for RIKA_WARN_MS (the spin-up of
        // the user's chain gun recording, rika_spinup, is the warning) and fire to the end of the attack: each a glowing orange ellipse every RIKA_FIRE_EVERY_BEATS, RIKA_SPEED times a plain bullet's
        // speed, spread over RIKA_SPREAD_DEGREES (by a golden-ratio walk: no two alike in a row), all parallel, with the looped firing sound (RIKA_LOOP_STACK copies at once, started together) and the screen
        // shaking. A dark place is drawn under every one. She stands where she came in all through her attacks. In her pauses (not in a spinner) she glides to the middle; the miniguns slide out and come
        // in again at the four corners, each turned at the player all the time, and fire one stream at the player each, every RIKA_PAUSE_FIRE_EVERY_BEATS, with the other firing sound; the circles and
        // sliders are hidden, harmless and mute and what they fire comes from the edges inwards (BossOps: FromWalls; BulletField.RikaPauseAt); her interface blinks in over the screen (its middle
        // see-through, its edges a little past the screen), and her tech circle lies under the player, its outer ring and the ring round the lens turning opposite ways, four blue arrows round it
        // pointing in. Every ellipse bounces (at most RIKA_BOUNCES times) off what it flies into: the circles while they are shown, the sliders' bodies, every solid beam on the screen, and whatever the
        // bosses' acts say hurts there - moons, boats, anchors... (BulletField.solidAt) -, worked out frame by frame. A seek back makes the attacks' bullets again from where they were fired (flying
        // straight, the bounces from then on); the pauses' streams go on from then.
        // The next round the same day ("4x more minigun size. Barrel tips gradual orange heat. Can appear from side walls too. Tech circle is this instead. Push interface further to edge Bullets evenly
        // come out of barrels. Double the amount. Shake happens when shoot in this phase too"): the miniguns are RIKA_GUN_LENGTH 1.04 screen heights long (four times as big), RIKA_GUN_INSIDE of them in the
        // screen; they come out of whichever of the top wall and the side walls is nearest to her ("she chooses what is closer, top wall or side wall", the next round: every second attack's
        // from the side wall further from the player before); their barrels' tips glow orange as they fire (StageTexture.RikaGunHeat added over them, to 63 % in RIKA_HEAT_MS,
        // cooling over RIKA_COOL_MS); each shot comes out of the next of the six barrels across the muzzle (barrel()); twice as many bullets, the pauses' still half as many; the screen shakes as hard
        // in the pauses as in the attacks (both 1: 2 px); the tech circle is the user's second picture (glowing blue arcs, three rings turning in turn opposite ways, added); the interface is
        // RIKA_FRAME_OUT_X / _Y times the screen; the pauses' bullets are made 120 ms before they are fired, aimed at the player then (foreseen). The muzzle flashes are the user's nine gun shots
        // (StageTexture.RikaFlash0..8), another every 30 ms, their hot core on the muzzle, RIKA_FLASH_SIZE times the picture's height high, added.
        // Their bodies hurt like a slider body (Hurts: a box along each, 72 % of the picture's height wide; 2026-11-29, "minigun bodies hit like sliders").
        // Then ("Rika - minigun bullets - exclude ricocheting from laserbeams. Applies for both phases") the ellipses fly through every beam, in the attacks and in the pauses: the map's, the bosses'
        // and the acts'. A boss's act that says it hurts where one of its beams is drawn is a beam there too (thingAt), so the things still bounce them but the beams do not. The bounces are worked out
        // once the field has drawn the frame's beams (AfterBeams). A bullet bounces only when it goes from nothing solid into a thing. One that came through a beam lying over a thing is in it already: it
        // bounced off the beam's edge as it came out of the beam.
        // Round 605 ("Rika - Attack phase - minigun bullets 2x speed. Pause phase - all bullets 0.5x speed. Tech circle transparent"): the attacks' ellipses fly RIKA_SPEED 3 times a stage bullet's speed
        // (1.5 before), the pauses' streams RIKA_PAUSE_SPEED 0.75 (1.5 before); in her pauses every ring's bullets go by a clock half as fast (BossEffects, RIKA_PAUSE_SLOWED), those that come in from the
        // edges and those already out; the beams keep their speed. The tech circle's rings are RIKA_TECH_ALPHA 0.5 see-through (the arrows round it as they were). The circles and sliders that can be
        // bounced off are gathered once a frame (gatherObjects): every bullet looked through every circle of the map before, 11 µs a bullet by 1:30 of the boss rush; in a pause with no other boss's things
        // on there is nothing to bounce off and the bullets are not looked at.
        // Round 606 ("1.5x instead of 2x"): RIKA_SPEED 2.25, 1.5 times the first. Round 607 ("Align attack phase minigun shooting with attack start. Barrel accelerates during warning till original
        // speed"): the miniguns fire from the attack's first moment (Fire = Start). Everything that came before firing comes before the attack: the arrows from RIKA_ARROW_BEATS before Warn, the
        // guns sliding out at Warn (RIKA_WARN_MS before the attack, or as the last attack's guns have slid away), the barrels turning faster and faster from standing still to full speed as it begins
        // (spinOf), and the spin-up sound ending then (an end-aligned cue). The first attack's warning comes before her section does (the act starts then, and her place is fixed as the wall is
        // chosen). In the pause before an attack its guns come out while the corners' still fire; the two kinds turn and glow each their own way.
        // Round 609 ("Tech Circle Arrows - they are aimed from miniguns to player, distance is kept, only angle and point changes"; "big four arrows pointed at corner as warning before pause phase"):
        // each of the four blue arrows round the tech circle lies on the line from its corner's minigun (its corner before it comes) to the player, on the gun's side, pointing along it at the
        // player, as far out as before. Before every pause four big orange arrows (RIKA_CORNER_ARROW) blink for RIKA_ARROW_BEATS until the miniguns slide in, each pointing at its corner; the small
        // arrows in the corners pointing at the player in the pause's first moments are gone.
        // ======================================================================================================================================================

        private sealed class MinigunAct : StageAct
        {
            private sealed class Attack
            {
                public double Warn, Start, Fire, End; // (Warn: they come out and spin up from then; Fire = Start since round 607)
                public int Wall = -1;
                public int Made;
            }

            private sealed class Pause
            {
                public double Start, Fire, Stop, End;
                public int Made;
            }

            private readonly double beat;
            private readonly Attack[] attacks;
            private readonly Pause[] pauses;
            private readonly List<byte> bounces = new List<byte>();
            private readonly List<double> objectsChecked = new List<double>();
            private readonly List<(Vector2 A, Vector2 B, float Half)> drawnBeams = new List<(Vector2, Vector2, float)>();
            private bool beamsGathered;
            private Vector2 spawn;
            private bool spawnKnown;
            private double checkedTo = double.NaN;
            private int firstLive;

            public MinigunAct(BossPeriod period)
            {
                Period = period;
                beat = Math.Max(period.BeatLength, 1);

                var list = new List<Attack>();
                double previousEnd = double.NegativeInfinity;

                foreach (var (start, end) in BossOps.Attacks(period))
                {
                    if (end <= start)
                        continue;

                    // (they come out and spin up before the attack and fire from its first moment: round 607, "Align attack phase minigun shooting with attack start" - after the last attack's have
                    // slid away, if it was not long ago)
                    double warn = Math.Min(start, Math.Max(start - DanmakusuBalance.RIKA_WARN_MS, previousEnd + slide_ms * 2));
                    list.Add(new Attack { Warn = warn, Start = start, End = end, Fire = start });
                    previousEnd = end;
                }

                attacks = list.ToArray();

                var gaps = new List<Pause>();

                if (period.Kind != BossKind.Spinner)
                {
                    foreach (var (start, end) in BossOps.PausesWithTail(period))
                    {
                        if (end - start >= 1200)
                            gaps.Add(new Pause { Start = start, Fire = start + 700, Stop = end - 300, End = end });
                    }
                }

                pauses = gaps.ToArray();
                // (the first attack's arrows and spin-up come before her section does)
                Start = Math.Min(period.Start, attacks.Length > 0 ? attacks[0].Warn - warnOf - 50 : period.Start);
                End = Math.Max(period.End, pauses.Length > 0 ? pauses[^1].End : period.End) + 12000;
            }

            private float speed => stageBulletSpeed(Period) * DanmakusuBalance.RIKA_SPEED;

            private float pauseSpeed => stageBulletSpeed(Period) * DanmakusuBalance.RIKA_PAUSE_SPEED;

            private static float gunLength(BulletField f) => (f.stageMax.Y - f.stageMin.Y) * DanmakusuBalance.RIKA_GUN_LENGTH;

            private const float gun_aspect = 229f / 1124f; // (the picture's height over its length: the muzzle, the barrels and the clamp - the housing cut off, 2026-11-29)

            /// <summary>How far in from its wall (or its corner) a minigun's muzzle is.</summary>
            private static float reachOf(BulletField f) => (f.stageMax.Y - f.stageMin.Y) * DanmakusuBalance.RIKA_GUN_REACH;

            /// <summary>How long before her attacks the arrows warn where the miniguns will come out.</summary>
            private double warnOf => beat * DanmakusuBalance.RIKA_ARROW_BEATS;
            private const double slide_ms = 300;

            // ---- where things are ----

            private static Vector2 inward(int wall) => wall switch { 0 => Vector2.UnitX, 1 => -Vector2.UnitX, 2 => Vector2.UnitY, _ => -Vector2.UnitY };

            private static Vector2 onWall(BulletField f, int wall, float along)
            {
                Vector2 low = f.stageMin, high = f.stageMax;

                return wall switch
                {
                    0 => new Vector2(low.X, low.Y + along * (high.Y - low.Y)),
                    1 => new Vector2(high.X, low.Y + along * (high.Y - low.Y)),
                    2 => new Vector2(low.X + along * (high.X - low.X), low.Y),
                    _ => new Vector2(low.X + along * (high.X - low.X), high.Y),
                };
            }

            /// <summary>
            /// The wall her miniguns come out of (0 left, 1 right, 2 top): whichever of the top wall and the two side walls is nearest to where she stands (2026-11-29, "she chooses what is closer, top
            /// wall or side wall"; the wall behind her as seen from the player before, and every second attack the side wall further from the player).
            /// </summary>
            private int nearestWall(BulletField f)
            {
                // (where she comes in is fixed here when the first attack's arrows come before her section: she comes in there too)
                if (!spawnKnown)
                {
                    spawnKnown = true;
                    spawn = f.bossPositionOf(Period);
                }

                Vector2 boss = spawn;
                float left = boss.X - f.stageMin.X, right = f.stageMax.X - boss.X, top = boss.Y - f.stageMin.Y;

                if (top <= left && top <= right)
                    return 2;

                return left <= right ? 0 : 1;
            }

            /// <summary>Where minigun <paramref name="gun"/> of an attack is at <paramref name="t"/> (its middle) and which way it points; false while it is not there.</summary>
            private bool attackGun(BulletField f, Attack a, int gun, double t, out Vector2 middle, out Vector2 way)
            {
                middle = default;
                way = default;

                if (a.Wall < 0 || t < a.Warn || t > a.End + slide_ms)
                    return false;

                float length = gunLength(f);
                way = inward(a.Wall);
                float shown = smoothStep((t - a.Warn) / slide_ms) * (1f - smoothStep((t - a.End) / slide_ms));
                Vector2 seat = onWall(f, a.Wall, (gun + 0.5f) / DanmakusuBalance.RIKA_GUNS);
                float reach = reachOf(f);
                middle = seat + way * (reach - length * 0.5f - (reach + 0.05f * length) * (1f - shown)); // (its muzzle RIKA_GUN_REACH in from the wall; it slides in and out along its way)
                return true;
            }

            /// <summary>Where minigun <paramref name="gun"/> is in a pause at <paramref name="t"/> (in its corner, turned at the player); false while it is not there.</summary>
            private bool pauseGun(BulletField f, Pause p, int gun, double t, Vector2 player, out Vector2 middle, out Vector2 way)
            {
                middle = default;
                way = default;

                if (t < p.Start + slide_ms || t > p.End)
                    return false;

                Vector2 low = f.stageMin, high = f.stageMax;
                Vector2 corner = gun switch { 0 => low, 1 => new Vector2(high.X, low.Y), 2 => high, _ => new Vector2(low.X, high.Y) };
                Vector2 into = Vector2.Normalize((low + high) * 0.5f - corner);
                float length = gunLength(f);
                float shown = smoothStep((t - p.Start - slide_ms) / (p.Fire - p.Start - slide_ms)) * (1f - smoothStep((t - p.Stop) / (p.End - p.Stop)));
                float reach = reachOf(f);
                middle = corner + into * (reach - length * 0.5f - (reach + 0.05f * length) * (1f - shown)); // (its muzzle as far in from the corner as on a wall)
                Vector2 aim = player - middle;
                way = aim.LengthSquared > 1f ? Vector2.Normalize(aim) : into;
                return true;
            }

            private Attack? attackAt(double t)
            {
                foreach (var a in attacks)
                {
                    if (t >= a.Warn && t <= a.End + slide_ms)
                        return a;
                }

                return null;
            }

            private Pause? pauseAt(double t)
            {
                foreach (var p in pauses)
                {
                    if (t >= p.Start && t < p.End)
                        return p;
                }

                return null;
            }

            /// <summary>0: not firing; 1: an attack's miniguns fire; 2: a pause's (for the sounds and the shake).</summary>
            public int FiringAt(double t)
            {
                foreach (var a in attacks)
                {
                    if (t >= a.Fire && t < a.End)
                        return 1;
                }

                foreach (var p in pauses)
                {
                    if (t >= p.Fire && t < p.Stop)
                        return 2;
                }

                return 0;
            }

            public float ShakeAt(double t) => FiringAt(t) switch { 1 => DanmakusuBalance.RIKA_SHAKE, 2 => DanmakusuBalance.RIKA_PAUSE_SHAKE, _ => 0f };

            /// <summary>
            /// The miniguns' bodies hurt like a slider body (2026-11-29, "minigun bodies hit like sliders"): each a box along its way, as long as the picture and as wide as its muzzle and barrels (72 % of
            /// the picture's height, round the bundle's axis), wherever it is - sliding in and out too. The corners' are turned at where the player really is (not at a place the autoplay asks about).
            /// </summary>
            public override bool Hurts(BulletField f, double now)
            {
                if (f.failed || now < Start)
                    return false;

                Vector2 player = f.characterPosition;

                if (attackAt(now) is Attack a)
                {
                    for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                    {
                        if (attackGun(f, a, gun, now, out Vector2 middle, out Vector2 way) && inBody(f, player, middle, way))
                            return true;
                    }
                }

                if (pauseAt(now) is Pause p)
                {
                    for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                    {
                        if (pauseGun(f, p, gun, now, f.realCharacterPosition, out Vector2 middle, out Vector2 way) && inBody(f, player, middle, way))
                            return true;
                    }
                }

                return false;
            }

            /// <summary>Is <paramref name="player"/> (with the hitbox) in the body of a minigun at <paramref name="middle"/> pointing <paramref name="way"/>?</summary>
            private static bool inBody(BulletField f, Vector2 player, Vector2 middle, Vector2 way)
            {
                float length = gunLength(f), height = length * gun_aspect, r = DanmakusuBalance.PLAYER_HITBOX_RADIUS;
                Vector2 across = new Vector2(way.Y, -way.X), d = player - middle;
                float along = Vector2.Dot(d, way), aside = Vector2.Dot(d, across) - height * -0.011f;
                return Math.Abs(along) <= length * 0.5f + r && Math.Abs(aside) <= height * 0.36f + r;
            }

            // ---- where she stands ----

            public override bool BossAt(BulletField f, double now, out Vector2 position)
            {
                position = default;

                if (f.failed || now < Period.Start || now > Period.End)
                    return false;

                if (!spawnKnown)
                {
                    spawnKnown = true;
                    spawn = f.bossPositionOf(Period); // (where she came in)
                }

                if (pauseAt(now) is Pause p)
                {
                    // (she glides to the middle, and back as the pause ends)
                    Vector2 middle = (f.stageMin + f.stageMax) * 0.5f;
                    float there = smoothStep((now - p.Start) / 400.0) * (1f - smoothStep((now - (p.End - 400)) / 400.0));
                    position = Vector2.Lerp(spawn, middle, there);
                    return true;
                }

                position = spawn;
                return true;
            }

            // ---- her bullets ----

            public override void Reset(BulletField f, double time)
            {
                ClearBullets();
                bounces.Clear();
                objectsChecked.Clear();
                checkedTo = double.NaN;
                firstLive = 0;

                if (time < Start)
                    spawnKnown = false;

                double longest = Vector2.Distance(f.stageMin, f.stageMax) * 1.3f / Math.Max(speed, 1e-4f) + 2000;
                double every = beat * DanmakusuBalance.RIKA_FIRE_EVERY_BEATS;

                foreach (var a in attacks)
                {
                    if (a.Warn - warnOf > time)
                        a.Wall = -1;

                    a.Made = (int)Math.Max(0, Math.Floor((time - longest - a.Fire) / every)); // (what may still be flying is made again)
                }

                foreach (var p in pauses)
                    p.Made = (int)Math.Max(0, Math.Ceiling((time - p.Fire) / (beat * DanmakusuBalance.RIKA_PAUSE_FIRE_EVERY_BEATS)));
            }

            private void add(BulletField f, double t0, Vector2 from, Vector2 velocity, int seed)
            {
                float radius = f.stageBaseRadius(Period);
                int index = Bullets.Count;

                AddBullet(new StageBullet
                {
                    T0 = t0,
                    P0 = from,
                    V = velocity,
                    Legs = new[] { new StageLeg { T = t0, P = from, V = velocity } },
                    Radius = radius,
                    Hit = radius * DanmakusuBalance.BULLET_HITBOX_SCALE,
                    Style = f.comboStyle(seed, true, Period.Rank),
                    Shape = BulletShape.Ellipse,
                    Tint = BulletRenderer.TINT_ORANGE,
                    TintAmount = 1f,
                    Bloom = 0.85f,
                    Untraced = true,
                    Until = t0 + f.stageLife(velocity),
                });

                if (Bullets.Count > index)
                {
                    bounces.Add(0);
                    objectsChecked.Add(t0);
                }
            }

            public override void Update(BulletField f, double now)
            {
                if (f.failed || now < Start)
                    return;

                double every = beat * DanmakusuBalance.RIKA_FIRE_EVERY_BEATS;
                float spread = DanmakusuBalance.RIKA_SPREAD_DEGREES * MathF.PI / 180f;

                // the attacks: the wall is taken as the arrows warn of it; the bullets are made a little ahead, so that they are there to be foreseen
                foreach (var a in attacks)
                {
                    if (a.Warn - warnOf > now)
                        break;

                    // (the top wall or a side wall, whichever is nearest to her: known as the arrows begin to warn of it)
                    if (a.Wall < 0)
                        a.Wall = nearestWall(f);

                    for (; a.Made < 100000; a.Made++)
                    {
                        double t0 = a.Fire + a.Made * every;

                        if (t0 >= a.End || t0 > now + 300)
                            break;

                        for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                        {
                            attackGun(f, a, gun, t0, out Vector2 middle, out Vector2 way);
                            float turn = spread * ((a.Made * 0.6180339f + gun * 0.37f) % 1f - 0.5f);
                            Vector2 velocity = turned(way, turn) * speed;
                            add(f, t0, barrel(f, middle, way, a.Made + gun), velocity, gun);
                        }
                    }
                }

                // the pauses: one stream from every corner at the player, aimed as each bullet is fired
                double pauseEvery = beat * DanmakusuBalance.RIKA_PAUSE_FIRE_EVERY_BEATS;

                foreach (var p in pauses)
                {
                    if (p.Fire > now)
                        break;

                    for (; p.Made < 100000; p.Made++)
                    {
                        double t0 = p.Fire + p.Made * pauseEvery;

                        // (made 120 ms before it is fired, aimed at where the player is then: so that it is there to be foreseen - a hit by one 7 ms old, 2026-11-29)
                        if (t0 >= p.Stop || t0 > now + 120)
                            break;

                        for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                        {
                            if (!pauseGun(f, p, gun, t0, f.characterPosition, out Vector2 middle, out Vector2 way))
                                continue;

                            add(f, t0, barrel(f, middle, way, p.Made + gun), way * pauseSpeed, gun);
                        }
                    }
                }
            }

            /// <summary>
            /// The bounces, once the field has drawn this frame's beams (BulletField.bounceRikaBullets): the bullets go through every beam, and through what a boss's act says is solid only where one
            /// of its beams is - as it is now: with last frame's beams a beam that had just grown on or turned solid was taken for a thing, and bounced off at its tip and edges (Matenshi's, 2026-11-29).
            /// </summary>
            public void AfterBeams(BulletField f, double now)
            {
                if (f.failed || now < Start)
                    return;

                bounce(f, now);
            }

            /// <summary>
            /// Where shot <paramref name="shot"/> of a minigun comes out: at its muzzle, across the bundle of its six barrels in turn (2026-11-29, "Bullets evenly come out of barrels"). The bundle is
            /// above the middle of the picture (its axis 45 % of the way down), its barrels 12 % of the picture's height either side of it.
            /// </summary>
            private static Vector2 barrel(BulletField f, Vector2 middle, Vector2 way, int shot)
            {
                float length = gunLength(f), height = length * gun_aspect;
                Vector2 across = new Vector2(way.Y, -way.X); // (the picture's down, as it is turned)
                float place = (shot * 5 % 6 - 2.5f) / 2.5f; // (0..5 in the order 0, 5, 4, 3, 2, 1: every barrel once in six)
                return middle + way * length * 0.5f + across * height * (-0.011f + 0.25f * place); // (the cut picture: the bundle's axis 49 % down, its barrels 25 % of the height either side)
            }

            /// <summary>
            /// 0..1: how hot the barrels' tips are at <paramref name="t"/>: they heat up while they fire, and cool down after. An attack's and a pause's miniguns each their own (round 607: the attack's
            /// come out while the pause's still fire).
            /// </summary>
            private static double heated(double from, double to, double t)
            {
                if (t < from)
                    return 0;

                double hot = 1 - Math.Exp(-(Math.Min(t, to) - from) / DanmakusuBalance.RIKA_HEAT_MS);
                return t <= to ? hot : hot * Math.Exp(-(t - to) / DanmakusuBalance.RIKA_COOL_MS);
            }

            private static double heatOf(Attack a, double t) => heated(a.Fire, a.End, t);

            private static double heatOf(Pause p, double t) => heated(p.Fire, p.Stop, t);

            // ---- the bounces ----

            /// <summary>Every flying ellipse that went into something since the last frame bounces off it (at most RIKA_BOUNCES times).</summary>
            private void bounce(BulletField f, double now)
            {
                double from = double.IsNaN(checkedTo) || now < checkedTo ? now : checkedTo;
                checkedTo = now;

                if (now <= from || Bullets.Count == 0)
                    return;

                beamsGathered = false;
                bool others = f.othersOn(now, this);

                while (firstLive < Bullets.Count && Bullets[firstLive].Until < from && bounces[firstLive] == 0)
                    firstLive++;

                // (the circles and sliders harmless - her pauses - and no other boss's things on: nothing to bounce off, nothing to look at; round 605, when her slower streams and the slowed rings made
                // more to look at)
                if (!others && f.ObjectsHarmless(now) && !RikaCountBeamPasses)
                    return;

                gatherObjects(f, now);

                for (int i = firstLive; i < Bullets.Count; i++)
                {
                    if (RikaTimeBounces)
                        RikaLoopSteps++;

                    var b = Bullets[i];

                    if (b.T0 >= now || b.Until < from || bounces[i] >= DanmakusuBalance.RIKA_BOUNCES || b.Legs == null)
                        continue;

                    double t0 = Math.Max(from, b.T0);
                    Vector2 a = stageBulletPosition(b, t0), c = stageBulletPosition(b, now);
                    float r = b.Hit;

                    if (!onScreen(f, c, 20f) && !onScreen(f, a, 20f))
                        continue;

                    Vector2 at = default, normal = default;
                    bool hit;

                    if (RikaTimeBounces)
                    {
                        RikaLiveChecks++;
                        long s0 = System.Diagnostics.Stopwatch.GetTimestamp();
                        hit = hitsCircle(f, a, c, r, now, ref at, ref normal);
                        long s1 = System.Diagnostics.Stopwatch.GetTimestamp();
                        hit = hit || hitsSlider(f, a, c, r, now, ref at, ref normal);
                        RikaCircleTicks += s1 - s0;
                        RikaSliderTicks += System.Diagnostics.Stopwatch.GetTimestamp() - s1;
                    }
                    else
                        hit = hitsCircle(f, a, c, r, now, ref at, ref normal) || hitsSlider(f, a, c, r, now, ref at, ref normal);

                    // (no beam is bounced off - the map's, the bosses', the acts': "exclude ricocheting from laserbeams", 2026-11-29; the bench counts the bullets that fly into one)
                    if (!hit && RikaCountBeamPasses)
                        countBeamPass(f, a, c, r, now);

                    // (the bosses' things: asked every second frame for each bullet, from where it was when it was last asked)
                    if (!hit && others && ((i + (int)(now / 16)) & 1) == 0)
                    {
                        Vector2 last = stageBulletPosition(b, Math.Max(objectsChecked[i], b.T0));
                        objectsChecked[i] = now;
                        hit = hitsObject(f, last, c, now, ref at, ref normal);

                        if (hit)
                            RikaObjectBounces++;
                    }

                    if (!hit)
                        continue;

                    var leg = b.Legs[^1];

                    if (Vector2.Dot(leg.V, normal) >= 0f)
                        continue; // (already going away from it)

                    float u = Vector2.Distance(a, at) / Math.Max(Vector2.Distance(a, c), 1e-4f);
                    double when = Math.Clamp(t0 + (now - t0) * u, leg.T, now);
                    Vector2 v = leg.V - 2f * Vector2.Dot(leg.V, normal) * normal;
                    var legs = new StageLeg[b.Legs.Length + 1];
                    Array.Copy(b.Legs, legs, b.Legs.Length);
                    legs[^1] = new StageLeg { T = when, P = at + normal * 0.5f, V = v };
                    b.Legs = legs;
                    b.Until = when + f.stageLife(v);
                    Bullets[i] = b;
                    bounces[i]++;

                    if (bounces[i] == 1 && (i & 3) == 0)
                        f.addFlash(when, at, b.Radius * DanmakusuBalance.RICOCHET_FLASH_SIZE * 0.6f);
                }
            }

            /// <summary>Every beam the field drew last frame, as segments (the wood of the trees left out: a tree is a thing), gathered once a frame, when first asked for.</summary>
            private void gatherBeams(BulletField f)
            {
                if (beamsGathered)
                    return;

                beamsGathered = true;
                drawnBeams.Clear();

                for (int k = 0; k < f.drawnBeamCount && k < f.laserInstances.Length; k++)
                {
                    var beam = f.laserInstances[k];

                    if (beam.Wood)
                        continue;

                    for (int p = beam.Start; p + 1 < beam.Start + beam.Count && p + 1 < f.laserPointBuffer.Length; p++)
                    {
                        if (f.laserFadePointBuffer[p] <= 0.02f && f.laserFadePointBuffer[p + 1] <= 0.02f)
                            continue;

                        float half = Math.Max(f.laserWidthPointBuffer[p], f.laserWidthPointBuffer[p + 1]);

                        if (half > 0f)
                            drawnBeams.Add((f.laserPointBuffer[p], f.laserPointBuffer[p + 1], half));
                    }
                }
            }

            /// <summary>Is <paramref name="x"/> on a beam drawn last frame, as far round it as a beam hurts (its half width and the character's hitbox, and a little)?</summary>
            private bool onBeam(BulletField f, Vector2 x)
            {
                gatherBeams(f);

                foreach (var (p, q, half) in drawnBeams)
                {
                    float reach = half + DanmakusuBalance.PLAYER_HITBOX_RADIUS + 2f;

                    if (Math.Max(p.X, q.X) < x.X - reach || Math.Min(p.X, q.X) > x.X + reach || Math.Max(p.Y, q.Y) < x.Y - reach || Math.Min(p.Y, q.Y) > x.Y + reach)
                        continue;

                    if (distanceToSegment(x, p, q) <= reach)
                        return true;
                }

                return false;
            }

            /// <summary>
            /// Is a thing of another boss's solid at <paramref name="x"/> - not one of their beams (what is solid only where a beam is drawn is a beam: their laser strikes, walls of beam, things drawn in
            /// lines of beam)? A thing with a beam for its outline is solid inside the outline.
            /// </summary>
            private bool thingAt(BulletField f, Vector2 x, double now) => f.solidAt(x, now, this) && !onBeam(f, x);

            /// <summary>(the bench) Did the bullet fly from <paramref name="a"/> into a beam at <paramref name="c"/> (it goes on through)?</summary>
            private void countBeamPass(BulletField f, Vector2 a, Vector2 c, float r, double now)
            {
                gatherBeams(f);
                float minX = Math.Min(a.X, c.X), maxX = Math.Max(a.X, c.X), minY = Math.Min(a.Y, c.Y), maxY = Math.Max(a.Y, c.Y);

                foreach (var (p, q, half) in drawnBeams)
                {
                    float reach = half + r;

                    if (Math.Max(p.X, q.X) < minX - reach || Math.Min(p.X, q.X) > maxX + reach || Math.Max(p.Y, q.Y) < minY - reach || Math.Min(p.Y, q.Y) > maxY + reach)
                        continue;

                    if (distanceToSegment(c, p, q) > reach && !crosses(a, c, p, q))
                        continue;

                    if (distanceToSegment(a, p, q) <= reach)
                        continue; // (it was in it already)

                    RikaBeamPasses++;

                    if (f.RikaPauseAt(now))
                        RikaBeamPassesInPauses++;

                    return;
                }
            }

            // (the circles and sliders that can be bounced off this frame, gathered once a frame: until round 605 every bullet looked through every circle of the map from the first one - 11 µs a bullet
            // by 1:30 of the boss rush, frames of 13 ms in her attacks)
            private readonly List<CircleZone> shownCircles = new List<CircleZone>();
            private readonly List<SliderZone> shownSliders = new List<SliderZone>();
            private double longestSlider = -1;

            private void gatherObjects(BulletField f, double now)
            {
                shownCircles.Clear();
                shownSliders.Clear();

                // (from the first circle that is not over: they are in time order)
                var circles = f.circleZones;
                int lo = 0, hi = circles.Length;

                while (lo < hi)
                {
                    int mid = (lo + hi) / 2;

                    if (circles[mid].Time + 50 < now)
                        lo = mid + 1;
                    else
                        hi = mid;
                }

                if (RikaScanFromFirst)
                    lo = 0;

                for (int k = lo; k < circles.Length; k++)
                {
                    var zone = circles[k];
                    double shown = zone.Source?.TimePreempt ?? 600;

                    if (zone.Time - shown > now)
                        break;

                    if (now > zone.Time + 50 || f.ObjectsHarmless(zone.Time))
                        continue;

                    shownCircles.Add(zone);
                }

                if (f.ObjectsHarmless(now))
                    return;

                // (from the first slider that can still be on: one that started more than the longest slider's length ago is over)
                var sliders = f.sliderZones;

                if (longestSlider < 0)
                {
                    longestSlider = 0;

                    foreach (var zone in sliders)
                        longestSlider = Math.Max(longestSlider, zone.EndTime - zone.StartTime);
                }

                lo = 0;
                hi = sliders.Length;

                while (lo < hi)
                {
                    int mid = (lo + hi) / 2;

                    if (sliders[mid].StartTime + longestSlider < now)
                        lo = mid + 1;
                    else
                        hi = mid;
                }

                if (RikaScanFromFirst)
                    lo = 0;

                for (int k = lo; k < sliders.Length; k++)
                {
                    var zone = sliders[k];
                    double shown = zone.Source?.TimePreempt ?? 600;

                    if (zone.StartTime - shown > now)
                        break;

                    if (now > zone.EndTime || zone.FallSpeed > 0f || zone.Orbit != null || zone.Points.Length == 0)
                        continue;

                    shownSliders.Add(zone);
                }
            }

            private bool hitsCircle(BulletField f, Vector2 a, Vector2 c, float r, double now, ref Vector2 at, ref Vector2 normal)
            {
                foreach (var zone in shownCircles)
                {
                    float reach = zone.Radius + r;

                    if (Vector2.DistanceSquared(c, zone.Position) > reach * reach || Vector2.DistanceSquared(a, zone.Position) <= reach * reach)
                        continue;

                    at = entryCircle(a, c, zone.Position, reach);
                    Vector2 away = at - zone.Position;
                    normal = away.LengthSquared > 1e-6f ? Vector2.Normalize(away) : -Vector2.Normalize(c - a);
                    RikaCircleBounces++;
                    return true;
                }

                return false;
            }

            private bool hitsSlider(BulletField f, Vector2 a, Vector2 c, float r, double now, ref Vector2 at, ref Vector2 normal)
            {
                foreach (var zone in shownSliders)
                {
                    float reach = zone.Radius + r;

                    if (!nearPath(zone.Points, c, reach) || nearPath(zone.Points, a, reach))
                        continue;

                    at = entryPath(a, c, zone.Points, reach);
                    Vector2 near = nearestOnPath(zone.Points, at), away = at - near;
                    normal = away.LengthSquared > 1e-6f ? Vector2.Normalize(away) : -Vector2.Normalize(c - a);
                    RikaSliderBounces++;
                    return true;
                }

                return false;
            }

            private bool hitsObject(BulletField f, Vector2 a, Vector2 c, double now, ref Vector2 at, ref Vector2 normal)
            {
                // (the bench: a bullet that went into a boss's beam, on through it)
                if (RikaCountBeamPasses && f.solidAt(c, now, this) && onBeam(f, c) && !f.solidAt(a, now, this))
                    RikaThingBeamPasses++;

                // (from nothing solid into a thing: one that went in through a beam lying over a thing - Matenshi's over her wings - is in it already, or it bounced off the beam's edge as it came out)
                if (!thingAt(f, c, now) || f.solidAt(a, now, this))
                    return false;

                at = entrySolid(f, a, c, now);

                // (the bench: how far from the edge of the nearest beam drawn it bounced - near one, a beam of theirs hurts wider than it is drawn)
                if (RikaCountBeamPasses)
                {
                    float gap = float.MaxValue;

                    foreach (var (p, q, half) in drawnBeams)
                        gap = Math.Min(gap, distanceToSegment(at, p, q) - half);

                    RikaThingBounceGaps[gap < 6f ? 0 : gap < 20f ? 1 : 2]++;
                }

                // (which way is out: away from where round it is solid)
                Vector2 inside = Vector2.Zero;

                for (int k = 0; k < 8; k++)
                {
                    Vector2 way = new Vector2(MathF.Cos(k * MathF.Tau / 8f), MathF.Sin(k * MathF.Tau / 8f));

                    if (thingAt(f, at + way * 5f, now))
                        inside += way;
                }

                normal = inside.LengthSquared > 1e-6f ? -Vector2.Normalize(inside) : -Vector2.Normalize(c - a);
                return true;
            }

            // (where along a -> c it first gets in: out at a, in at c - halved six times. One of each kind, without lambdas: a lambda that took a loop's variables made an object for every bullet and every
            // piece of beam, every frame - 194 MB a second on the bench, 2026-11-29)
            private static Vector2 entryCircle(Vector2 a, Vector2 c, Vector2 centre, float reach)
            {
                Vector2 low = a, high = c;

                for (int k = 0; k < 6; k++)
                {
                    Vector2 mid = (low + high) * 0.5f;

                    if (Vector2.DistanceSquared(mid, centre) <= reach * reach)
                        high = mid;
                    else
                        low = mid;
                }

                return low;
            }

            private static Vector2 entryPath(Vector2 a, Vector2 c, Vector2[] points, float reach)
            {
                Vector2 low = a, high = c;

                for (int k = 0; k < 6; k++)
                {
                    Vector2 mid = (low + high) * 0.5f;

                    if (nearPath(points, mid, reach))
                        high = mid;
                    else
                        low = mid;
                }

                return low;
            }

            private Vector2 entrySolid(BulletField f, Vector2 a, Vector2 c, double now)
            {
                Vector2 low = a, high = c;

                for (int k = 0; k < 6; k++)
                {
                    Vector2 mid = (low + high) * 0.5f;

                    if (thingAt(f, mid, now))
                        high = mid;
                    else
                        low = mid;
                }

                return low;
            }

            private static bool onScreen(BulletField f, Vector2 p, float margin)
                => p.X >= f.stageMin.X - margin && p.X <= f.stageMax.X + margin && p.Y >= f.stageMin.Y - margin && p.Y <= f.stageMax.Y + margin;

            private static bool crosses(Vector2 a, Vector2 b, Vector2 p, Vector2 q)
            {
                static float cross(Vector2 u, Vector2 v) => u.X * v.Y - u.Y * v.X;
                float d1 = cross(q - p, a - p), d2 = cross(q - p, b - p), d3 = cross(b - a, p - a), d4 = cross(b - a, q - a);
                return ((d1 > 0) != (d2 > 0)) && ((d3 > 0) != (d4 > 0));
            }

            private static Vector2 nearestOn(Vector2 x, Vector2 p, Vector2 q)
            {
                Vector2 pq = q - p;
                float u = pq.LengthSquared > 1e-8f ? Math.Clamp(Vector2.Dot(x - p, pq) / pq.LengthSquared, 0f, 1f) : 0f;
                return p + pq * u;
            }

            private static bool nearPath(Vector2[] points, Vector2 x, float reach)
            {
                if (points.Length == 1)
                    return Vector2.DistanceSquared(points[0], x) <= reach * reach;

                for (int k = 0; k + 1 < points.Length; k++)
                {
                    if (distanceToSegment(x, points[k], points[k + 1]) <= reach)
                        return true;
                }

                return false;
            }

            private static Vector2 nearestOnPath(Vector2[] points, Vector2 x)
            {
                Vector2 best = points[0];
                float bestD = float.MaxValue;

                for (int k = 0; k + 1 < points.Length; k++)
                {
                    Vector2 n = nearestOn(x, points[k], points[k + 1]);
                    float d = Vector2.DistanceSquared(n, x);

                    if (d < bestD)
                    {
                        bestD = d;
                        best = n;
                    }
                }

                return best;
            }

            // ---- drawing ----

            private const double full_spin = 1 / 16.0; // (a picture every 16 ms at full speed)

            /// <summary>
            /// How far round an attack's barrels have turned by <paramref name="t"/>, in pictures (six to a barrel's step): evenly faster from standing still as they come out to full speed as the attack
            /// begins (the spin-up before it: round 607, "Barrel accelerates during warning till original speed"), then at full speed to its end.
            /// </summary>
            private static double spinOf(Attack a, double t)
            {
                double up = a.Fire - a.Warn;
                double u = Math.Clamp(t - a.Warn, 0, up);
                double turned = full_spin * u * u / (2 * Math.Max(up, 1));
                return turned + full_spin * Math.Max(0, Math.Min(t, a.End) - a.Fire);
            }

            /// <summary>A pause's barrels: at full speed while they fire.</summary>
            private static double spinOf(Pause p, double t) => full_spin * Math.Max(0, Math.Min(t, p.Stop) - p.Fire);

            /// <summary>(the bench, RIKA_SPIN=1: an attack's barrels' speed at <paramref name="t"/>, pictures a ms, whether they fire, and when the first of its bullets was fired)</summary>
            public (double Speed, bool Fires, double Warn, double Start, double FirstShot)? SpinProbe(double t)
            {
                if (attackAt(t) is not Attack a)
                    return null;

                double first = double.NaN;

                foreach (var b in Bullets)
                {
                    if (b.T0 >= a.Warn && b.T0 < a.End && MathF.Abs(b.V.Length - speed) < 1e-3f && (double.IsNaN(first) || b.T0 < first))
                        first = b.T0;
                }

                return (spinOf(a, t + 0.5) - spinOf(a, t - 0.5), t >= a.Fire && t < a.End, a.Warn, a.Start, first);
            }

            public override void Draw(BulletField f, double t)
            {
                if (f.failed || t < Start)
                    return;

                float length = gunLength(f);
                Vector2 size = new Vector2(length, length * gun_aspect);
                int firing = FiringAt(t);

                // (the dark places under her bullets: under the bullets themselves)
                float dim = f.stageBaseRadius(Period) * DanmakusuBalance.RIKA_DIM_SIZE * 2f;

                for (int i = firstLive; i < Bullets.Count; i++)
                {
                    var b = Bullets[i];

                    if (b.T0 > t || b.Until < t)
                        continue;

                    Vector2 at = stageBulletPosition(b, t);

                    if (onScreen(f, at, dim))
                        f.stageOrbs.Add(StageTexture.Glow, at, new Vector2(dim), 0f, DanmakusuBalance.RIKA_DIM_ALPHA, Color4.Black);
                }

                // (her pause first - the interface, the tech circle -, so that the miniguns and their fire are over all of it: "All above", 2026-11-29)
                var p = pauseAt(t);

                if (p != null)
                    drawPause(f, p, t);

                drawWarnings(f, t, size);

                // the miniguns, and the fire at their muzzles while they shoot
                // (an attack's and a pause's each turning and hot their own way: the attack's come out and spin up while the pause's still fire, round 607)
                if (attackAt(t) is Attack a)
                {
                    var frame = StageTexture.RikaGun0 + (int)(spinOf(a, t) % 6);

                    for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                    {
                        if (attackGun(f, a, gun, t, out Vector2 middle, out Vector2 way))
                            drawGun(f, frame, middle, way, size, firing == 1, t, gun, (float)heatOf(a, t));
                    }
                }

                if (p != null)
                {
                    var frame = StageTexture.RikaGun0 + (int)(spinOf(p, t) % 6);

                    for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                    {
                        if (pauseGun(f, p, gun, t, f.characterPosition, out Vector2 middle, out Vector2 way))
                            drawGun(f, frame, middle, way, size, firing == 2, t, gun, (float)heatOf(p, t));
                    }
                }
            }

            /// <summary>
            /// Arrows warn where the miniguns will come out (2026-11-29, "Arrow warning about miniguns spawning ... Same for pause phase"): for RIKA_ARROW_BEATS before an attack's guns come out, one at
            /// every place on its wall, pointing in the way it will fire, blinking; for as long before a pause, a big one pointing at every corner (round 609).
            /// </summary>
            private void drawWarnings(BulletField f, double t, Vector2 gunSize)
            {
                float arrow = gunSize.Y * 1.1f;
                var warning = new Color4(1f, 0.42f, 0.15f, 1f);

                foreach (var a in attacks)
                {
                    if (a.Warn - warnOf > t)
                        break;

                    if (a.Wall < 0 || t > a.Warn + slide_ms)
                        continue;

                    double u = (t - (a.Warn - warnOf)) / (warnOf + slide_ms);
                    float blink = (0.55f + 0.45f * MathF.Cos((float)(u * Math.PI * 2 * 4))) * smoothStep(u / 0.1);
                    Vector2 way = inward(a.Wall);
                    float degrees = MathF.Atan2(way.Y, way.X) * 180f / MathF.PI;

                    for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                    {
                        Vector2 seat = onWall(f, a.Wall, (gun + 0.5f) / DanmakusuBalance.RIKA_GUNS);
                        f.stageTop.Add(StageTexture.TriangleArrow, seat + way * arrow * 0.9f, new Vector2(arrow), degrees, blink, warning);
                        f.stageTop.Add(StageTexture.TriangleArrow, seat + way * arrow * 1.9f, new Vector2(arrow * 0.8f), degrees, blink * 0.7f, warning);
                    }
                }

                // (before a pause: four big arrows, each pointing at the corner its minigun will come out of, blinking from RIKA_ARROW_BEATS before the pause until the miniguns slide in - round 609,
                // "big four arrows pointed at corner as warning before pause phase"; small arrows in the corners pointing at the player from the pause's start until they fired before)
                float big = gunSize.Y * DanmakusuBalance.RIKA_CORNER_ARROW;

                foreach (var p in pauses)
                {
                    if (t < p.Start - warnOf || t > p.Start + slide_ms)
                        continue;

                    double u = (t - (p.Start - warnOf)) / (warnOf + slide_ms);
                    float blink = (0.55f + 0.45f * MathF.Cos((float)(u * Math.PI * 2 * 4))) * smoothStep(u / 0.1);
                    Vector2 low = f.stageMin, high = f.stageMax;

                    for (int gun = 0; gun < DanmakusuBalance.RIKA_GUNS; gun++)
                    {
                        Vector2 corner = gun switch { 0 => low, 1 => new Vector2(high.X, low.Y), 2 => high, _ => new Vector2(low.X, high.Y) };
                        Vector2 into = Vector2.Normalize((low + high) * 0.5f - corner);
                        float degrees = MathF.Atan2(-into.Y, -into.X) * 180f / MathF.PI; // (pointing out, at the corner)
                        f.stageTop.Add(StageTexture.TriangleArrow, corner + into * big * 0.9f, new Vector2(big), degrees, blink, warning);
                    }
                }
            }

            private static void drawGun(BulletField f, StageTexture frame, Vector2 middle, Vector2 way, Vector2 size, bool fires, double t, int gun, float heat)
            {
                // (on the top layer, over everything but the HUD: 2026-11-29, "All above")
                float degrees = MathF.Atan2(way.Y, way.X) * 180f / MathF.PI + 180f; // (the muzzle is on the left of the picture)

                // the muzzle flash first, UNDER the minigun (2026-11-29, "Flashes are below barrel in layer" - an instruction: read as a report the same day and the fire put over the barrel, until
                // "I ASKED YOU TO PLACE FIRE LAYERS BELOW MINIGUN"): one of the user's nine gun shots, another every 30 ms ("they change very frequently"), its hot core at the muzzle, pointing
                // out, added over what is under it, with a glow round the muzzle; the minigun and its heat are drawn over both
                if (fires)
                {
                    Vector2 muzzle = middle + way * size.X * 0.5f;
                    int step = (int)(t / 30);
                    var flash = StageTexture.RikaFlash0 + (int)(hash01(gun, step, 977) * 9f) % 9;
                    float high = size.Y * DanmakusuBalance.RIKA_FLASH_SIZE * (0.9f + 0.2f * hash01(gun, step, 978)), wide = high * flash_aspect;
                    float pointing = MathF.Atan2(way.Y, way.X) * 180f / MathF.PI; // (the flashes point right)
                    float bright = 0.85f + 0.15f * hash01(gun, step, 979);
                    f.stageTop.Add(StageTexture.Glow, muzzle, new Vector2(size.Y * 1.4f), 0f, bright * 0.8f, new Color4(1f, 0.78f, 0.45f, 1f), additive: true);
                    f.stageTop.Add(flash, muzzle + way * wide * 0.35f, new Vector2(wide, high), pointing, bright, Color4.White, additive: true);
                }

                f.stageTop.Add(frame, middle, size, degrees, 1f, Color4.White);

                // (the barrels' tips glow orange as they heat up - strongest at the muzzle, fading back along the barrels: 2026-11-29, "Barrel tips gradual orange heat")
                if (heat > 0.01f)
                    f.stageTop.Add(StageTexture.RikaGunHeat, middle, size, degrees, heat * DanmakusuBalance.RIKA_HEAT_GLOW, new Color4(1f, 0.42f, 0.08f, 1f), additive: true);
            }

            private const float flash_aspect = 358f / 248f; // (the flashes' pictures, their core 15 % across)

            /// <summary>Her pause: the interface over the screen, blinking in; the tech circle under the player, and the four arrows round it.</summary>
            private void drawPause(BulletField f, Pause p, double t)
            {
                double age = t - p.Start, left = p.End - t;

                // (it blinks in: on and off every 70 ms for the first 560, then stays; it fades out over the last 250)
                float frame = age < 560 ? ((int)(age / 70) % 2 == 0 ? 1f : 0.15f) : 1f;
                frame *= DanmakusuBalance.RIKA_FRAME_ALPHA * smoothStep(left / 250.0);
                // (pushed out to the edges - 2026-11-29, "Push interface further to edge": its neon lines all but on the edges of the screen, the rest past them)
                Vector2 frameSize = (f.stageMax - f.stageMin) * new Vector2(DanmakusuBalance.RIKA_FRAME_OUT_X, DanmakusuBalance.RIKA_FRAME_OUT_Y);
                f.stageTop.Add(StageTexture.RikaFrame, (f.stageMin + f.stageMax) * 0.5f, frameSize, 0f, frame, Color4.White);

                // (her tech circle, the user's second picture: three rings of glowing arcs, each turning the other way from the next, added over what is under them)
                float shown = smoothStep(age / 300.0) * smoothStep(left / 300.0);
                float rings = shown * DanmakusuBalance.RIKA_TECH_ALPHA; // (see-through: round 605, "Tech circle transparent")
                Vector2 player = f.characterPosition;
                float across = f.circleRadius * DanmakusuBalance.RIKA_TECH_SIZE;
                float turn = (float)(t / 1000.0 * DanmakusuBalance.RIKA_TECH_SPIN);
                f.stageOrbs.Add(StageTexture.RikaTechOuter, player, new Vector2(across), turn, rings, Color4.White, additive: true);
                f.stageOrbs.Add(StageTexture.RikaTechInner, player, new Vector2(across), -turn * 1.5f, rings, Color4.White, additive: true);
                f.stageOrbs.Add(StageTexture.RikaTechLens, player, new Vector2(across), turn * 2f, rings, Color4.White, additive: true);

                // (four blue arrows round it, closing in and out a little: each on the line from its minigun to the player, on the minigun's side, pointing along it at the player - as far out as
                // ever, only where round it and which way turning with the gun's aim; round 609, "they are aimed from miniguns to player, distance is kept, only angle and point changes")
                float bob = 1f + 0.08f * MathF.Sin((float)(t / 1000.0 * MathF.Tau * 1.5));
                float arrow = across * 0.22f;
                var blue = new Color4(0.35f, 0.65f, 1f, 1f);
                Vector2 low = f.stageMin, high = f.stageMax;

                for (int k = 0; k < DanmakusuBalance.RIKA_GUNS; k++)
                {
                    // (from the minigun while it is there, from its corner before it comes)
                    Vector2 from = pauseGun(f, p, k, t, player, out Vector2 middle, out _) ? middle
                        : k switch { 0 => low, 1 => new Vector2(high.X, low.Y), 2 => high, _ => new Vector2(low.X, high.Y) };
                    Vector2 aim = player - from;
                    Vector2 way = aim.LengthSquared > 1f ? Vector2.Normalize(aim) : new Vector2(MathF.Cos(k * MathF.PI / 2f), MathF.Sin(k * MathF.PI / 2f));
                    Vector2 at = player - way * (across * 0.5f * DanmakusuBalance.RIKA_ARROW_OUT * bob);
                    f.stageOrbs.Add(StageTexture.TriangleArrow, at, new Vector2(arrow), MathF.Atan2(way.Y, way.X) * 180f / MathF.PI, shown * 0.95f, blue);
                }
            }
        }
    }
}
