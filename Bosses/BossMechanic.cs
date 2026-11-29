namespace osu.Game.Rulesets.Danmakusu.Bosses
{
    /// <summary>
    /// The special mechanic of a boss (a stub: so far only the name and the idea; <see cref="UI.BulletField"/> has the place where each one is to be built).
    /// </summary>
    public enum BossMechanic
    {
        /// <summary>No mechanic defined yet: only the placeholder attack.</summary>
        None,

        /// <summary>Mystia: every attack halves all bullet speeds and turns a flashlight on (a small circle of sight round the player); the pauses restore everything.</summary>
        Blindness,

        /// <summary>
        /// Clownpiece: a big moon and a triple laser circle the centre of the screen on opposite sides (the moon appears towards the player); bullets
        /// vanish in the moon, touching it hurts like a slider, all bullet sizes and counts are doubled, and her attack never pauses.
        /// </summary>
        Moon,

        /// <summary>Murasa: from the middle she throws big anchors on chains of bubbles to the walls (eight round her every sixteen beats, one at the player every four); eight beats later they sink and the bubbles pop.</summary>
        Anchors,

        /// <summary>Fans of butterfly bullets and slow death spirals.</summary>
        ButterflyFans,

        /// <summary>
        /// Rumia: no pauses. Every eight beats (as often as Sannyo's smoke) she throws a ring of 10 invisible circles, each five circle radii big, at the speed of Raiko's ripples (a sound at every throw). They do nothing to the player; every bullet and every piece of beam inside one cannot be seen
        /// (half see-through over the edge, with a smooth change), the way Raiko's ripples change what they go over (what is hidden still hurts). Her own shots are rings of 10 plain bullets, one every beat, that turn 30 degrees a second.
        /// </summary>
        Darkness,

        /// <summary>Bullets gather and scatter, a pulsing density of the field.</summary>
        Density,

        /// <summary>
        /// Flandre: no pauses; she throws knives (in a spinner too) and three clones turn round her, two and a half circle radii away (the other way every 18 beats). A red eye is put down on the player's place and explodes eight beats later (as the next one is put down), taking every bullet and every
        /// slice of beam within three circle radii of it (it hurts the player too). What it took is shot again, once from each clone (two beats after the clone before): twice as fast, half as big, outwards from the eye (along the line from it through where the thing was), glowing like Remilia's last bullets, and it cannot be taken again.
        /// Every fourth thing it took also sends four bullets out of its place (right, down, left, up).
        /// </summary>
        Destruction,

        /// <summary>
        /// Komachi Onozuka (2026-11-27; was a placeholder, "bullets travel further depending on how far the player is"): she goes for a beat and stops for a beat, in turn; as each stop begins she throws
        /// an arc like Elly's, half as big, at the player, with Kagerou's swing; it flies on, hurts like a slider body and cuts every bullet it goes over.
        /// </summary>
        Distance,

        /// <summary>
        /// Alice Margatroid (2026-11-20; was a placeholder, "doll satellites orbit the boss and fire in turn"): no pauses. Twenty-five fumos of her come out of her and wander over the playfield, each on a
        /// yellow magic circle half as big as a boss's; every two beats each shoots a stream at the player - an arrowhead, a plain bullet, an ellipse and a ricochet star - with a beam as long as the stream on
        /// either side of it. Those are all her shots.
        /// </summary>
        Dolls,

        /// <summary>
        /// Kyouko: during an attack two transparent glass walls close in (from the top and the bottom in the first attack, from the left and the right in the next, and so on) until each is a quarter of the
        /// playfield from its edge, within the first half of the attack, and then stay until the pause starts, when they are gone. They do nothing to the player; every bullet (the falling ones and the arrowheads too, not the laser beams) bounces off them twice, then passes through. She shoots paper talismans in rings of two, four times as often as Yukari's pattern (in a spinner the stars of the spinner become talismans); her rings turn the other way every time new walls appear.
        /// </summary>
        Echo,

        /// <summary>Okina: portals in the wall behind her and behind the player (bending round corners); in an attack she shoots talismans backwards, half as often, in the pauses forwards.</summary>
        Doors,

        /// <summary>Nazrin: no pauses; she shoots arrowheads that fly straight, and every sixteen beats she turns the bullets inside the circle round her (marked in the map's combo colours) into arrowheads that are pulled towards the player (about half of them, mixed, into ellipses that fall towards them).</summary>
        Dowsing,

        /// <summary>Tenshi: ricochet stars; every eighth bullet that leaves through the bottom comes back as three; a shockwave every eight beats makes every fourth bullet that leaves where it has been come back.</summary>
        Earthquake,

        /// <summary>Alternate arrow volleys and medicine orbs.</summary>
        Elixir,

        /// <summary>
        /// Reimu: she stands in the middle. While she attacks, no bullet can leave the screen: each stops where it touches the border and lies there, and the ones that come later lie against them without
        /// overlapping. In the pauses bullets fly as usual and what lies there stays; every few beats she throws a yin-yang orb at the player (hurts like a slider, flies like Hecatia's worlds: ricochets off the border and off other orbs until the pause ends). When the pause ends
        /// the pile is gone and so are the orbs. In a break and in a spinner she does both all the time, and shoots nothing but talismans (and the orb).
        /// </summary>
        FantasySeal,

        /// <summary>A huge aimed spear of bullets after a short telegraph.</summary>
        FateSpear,

        /// <summary>Yuuka: every fourth bullet that goes out of the bottom of the screen grows into a sunflower there, which after eight beats flies up and sheds a ring of petals.</summary>
        Flowers,

        /// <summary>Ran: talismans that slow down as they fly; eight beams along golden spirals that grow to the edge of the screen, then go from where they started, and bullets bounce off them meanwhile.</summary>
        Foxes,

        /// <summary>Bullets freeze mid-air, then shatter outwards.</summary>
        Freeze,

        /// <summary>
        /// Suwako Moriya (2026-11-21): as Junko - every slider of her section is a sliderwhistle whose laser she fires, along the slider's path, every slice see-through and harmless for four beats - but her beams
        /// go out in a fan 120 degrees wide round the way to the player, one and a half times as fast, and bounce once off the border of the screen. Every 8 beats she shoots every fourth bullet that appeared in them
        /// out again, in five fans of 120 degrees, one after the other.
        /// </summary>
        Frog,

        /// <summary>Gaps open in the screen: bullets teleport from one gap to another. Every ring fired in her attacks is two, the second turned ten degrees. A train comes at the player when an attack begins and in every pause.</summary>
        Gaps,

        /// <summary>
        /// Mamizou Futatsuiwa (2026-11-29): she records the bullets that pass into a ring round the player (two to four circle radii out); every sixteen beats, after the ring flashes white, every
        /// second of them comes out evenly round the ring as a small wiggling human of beam, standing still, that speeds up over four beats to half a bullet's speed towards the player, homing very
        /// slowly for eight beats; every eighth bullet on the screen turns into one too.
        /// </summary>
        Illusions,

        /// <summary>From the top of the screen, without a pause, under a giant moon that comes slowly down: what leaves the top falls back as stars, three degrees to either side of straight down, that leave beams behind that narrow to a point; slider beams that leave the top fall back in short purple pieces, and every ring turns the other way from the one before. She comes back after the last section until the song ends, with more stars, longer beams and bullets that change shape.</summary>
        ImpossibleRequests,

        /// <summary>Eiki: dense rings of talismans; when an attack begins a circle is placed round the player, who cannot leave it; bullets and beams that enter it turn to its middle at half their speed, and have their speed back when it is gone.</summary>
        Judgement,

        /// <summary>Reisen: shoots very short straight beams from a fixed spot; in an attack everything on the screen freezes (see-through, in a dim purple light) and then slides three circles to the left or the right (harmless meanwhile).</summary>
        Lunatic,

        /// <summary>The boss fires master sparks (this is what the laser bursts are).</summary>
        MasterSpark,

        /// <summary>Sanae Kochiya: in her attacks every ring has twice as many bullets, half as big, and the round ones are five-pointed stars; the background is dimmed green with a giant star. She shoots rings of 30 small ricochet stars in a star outline that turns (every second ring the other way).</summary>
        Miracle,

        /// <summary>Slow giant orbs that explode into dense rings.</summary>
        Nuclear,

        /// <summary>
        /// Toyohime: she shoots ellipses instead of stars. During her attacks every bullet that leaves the top of the screen stops there and falls freely, and every other bullet that comes within 5 circle radii of the player is pulled towards the player
        /// (it turns until it points at the player, then flies straight on). In the pauses neither happens, and every bullet that is fired during a pause ricochets once more than it would (once if it did not at all).
        /// </summary>
        FreeFall,

        /// <summary>
        /// Kanako Yasaka (2026-11-20): in her section everything a boss shoots - bullets, beams, the things of their mechanics - turns round the first time it has wholly left the screen, flies back the way it came
        /// and turns dark blue. She throws five big circles of talismans round her, which turn round her and then fly away, their talismans going round each moving circle.
        /// </summary>
        Onbashira,

        /// <summary>
        /// Medicine Melancholy (2026-11-27; was a placeholder, "poison clouds linger on the field and slowly expand"): two bullets that touch both burst into a small flower of five of Yuyuko's petals;
        /// she shoots streams from all round her magic circle, twice as fast.
        /// </summary>
        Poison,

        /// <summary>
        /// Sumireko Usami (built 2026-11-25; a planned "cards, bottles and signs thrown around by telekinesis" until then): every 16 beats a huge beam, four times as wide as Matenshi's, comes down over
        /// the player after a preview, glowing, the screen dimmed round it, with the Master Spark's sound and a shake; it drifts slowly towards the player's side for eight beats, then explodes into
        /// Marisa's stars thrown left and right, with Suika's impact frame.
        /// </summary>
        Psychokinesis,

        /// <summary>Junko: every slider of her section is a sliderwhistle, but it shoots its laser from Junko (along the slider's path, as if the slider lay where she is), not from where it is; her own shots are slices of beam. Every slice of a beam is see-through and does not hurt for its first four beats, then it is as usual.</summary>
        Purification,

        /// <summary>
        /// Hong Meiling: no pauses. In pulls of eight beats she draws in every bullet within five circle radii of her (other bosses' too; a ring in her colours shows the reach, as Nazrin's). What is drawn in is fed into one big ball on her: its area is the sum of their areas, its speed
        /// and colour the average of theirs. When the pull is over it is thrown at the player (a plain round bullet from then on; the Mokou impact sound plays) and the next pull begins at once. The ball glows, has bloom, dims the bullets round it and is as sharp as Mokou's big circle.
        /// She shoots fans of 10 plain bullets, spread over 90 degrees, at the player.
        /// </summary>
        Qi,

        /// <summary>
        /// Koakuma: every twentieth bullet that flies while she attacks turns into a bat (a flapping bat, black with a white outline that fades inwards); what she shoots herself (her stars, in a spinner the spinner's stars) is bats from the start.
        /// A bat is locked onto the player and turns towards them twice as fast as an arrowhead; once it has been within two circle radii of the player for eight beats in all it fades out. A bat dims the bullets within one circle radius of it.
        /// </summary>
        Bats,

        /// <summary>
        /// Sunny Milk: during her attacks a big prism with a rainbow halo turns in the middle of the screen (half as fast as a spinner's beams, the other way every sixteen beats). A bullet that crosses it turns parallel to the side
        /// of the prism that is nearest its way, and when it leaves, its way is mirrored (across the line that stands on that side) and it splits into seven bullets, spread over 120 degrees, in different colours (they depend on the colour
        /// of the bullet that went in) and a third of the size. The prism hurts like a slider. She shoots triangles of plain bullets.
        /// </summary>
        Prism,

        /// <summary>
        /// Seiga Kaku: every second bullet that leaves the playfield through a wall comes back: it turns round and flies the way it came, four times as slowly, and fades out after sixteen beats. It is twice as dark and has a talisman
        /// on it (only to look at), which fits inside its body and always faces the middle of the playfield. She shoots talismans in ellipses (also in a spinner). She has no beams of her own.
        /// </summary>
        Necromancy,

        /// <summary>From the middle, without a pause: the busiest cones of the screen light up, their bullets are pulled in, the cones turn into still beams and what was pulled in comes out as five rings; big bullets fly at her from outside the screen.</summary>
        Rays,

        /// <summary>
        /// Mokou: no pauses. She stands opposite the player until her first attack, then jumps at the player in a straight line (no homing) until she reaches the edge of the screen, where she stays for
        /// 8 beats with a huge circle bullet growing on her (it glows and darkens the bullets round it). Every jump has the default warning. Each landing sends twenty rings of circle bullets out of the
        /// edge of the ball in a spiral, shakes the screen and plays a sound. She shoots nothing else; touching her while she jumps hurts. In a break and in a spinner she instead throws a ball at the player
        /// every 16 beats (after the default warning, in which it grows): half the size in flight, and on hitting the wall it grows to the huge ball's size and acts the same.
        /// </summary>
        Rebirth,

        /// <summary>
        /// Satori Komeiji: every two beats she looks at which way the player moved (from where they were two beats ago to where they are now; nothing is shown). Bullets that are inside a cone of 90 degrees round that
        /// way, up to five circle radii from the player, turn slowly (eight times slower than before) to fly perpendicular to the line the player traced, towards it. She shoots what Koishi shoots (hearts).
        /// </summary>
        Recollection,

        /// <summary>
        /// Seija: during her attacks the whole playfield (cursor included, not the HUD) is mirrored along both axes - it turns smoothly through 180 degrees and back in the pauses.
        /// Her picture is not mirrored with it (but mirrored along both axes while she warns). She shoots plain round bullets instead of stars, and no laser beams. Everything that exists when the reversal starts (bullets and beams) bounces once off the border of the screen during it and turns red; a short sound plays when the screen turns over and when it returns.
        /// </summary>
        ScreenMirror,

        /// <summary>Byakuren: five homing beams from round her in every attack, and five from round every spot where every fifth circle or slider of her section started, 32 beats later (she holds 5 spots at a time); they live like Koakuma's bats (spinning beams in a spinner).</summary>
        Scrolls,

        /// <summary>
        /// Patchouli Knowledge: no pauses; every eight beats the element changes: fire, water, wood, metal, earth. Fire: ripples (like Raiko's, smoother, twice as fast) turn what they touch orange-red with a red ring; eight beats later it grows to the
        /// ring while it shakes, turns yellow, glows and fades out. Water: wide blue ripples catch what they touch: every second bullet gets a see-through, harmless clone that rides the ripple outwards (spread evenly over its part on the screen) and takes the bullet's place four beats later, the others become eight times as slow and blue, and recover in sixteen beats. Wood: the edges of the playfield turn brown; every tenth bullet that leaves
        /// grows into a little glowing tree (wood that hurts) with ten leaves, which are thrown into the centre at half speed when it is grown. Metal: a ripple like Zanmu's puts a knife on top of what it touches (which flies on); the knife freezes, pointing at the player, for eight beats. Earth: every twentieth bullet on the screen turns into a glowing brown stone as big as an osu! circle that bursts into five bullets of the size it had, with an orange flash, where it hits the wall.
        /// She shoots squares of plain bullets (also in a spinner).
        /// </summary>
        SevenElements,

        /// <summary>Fast bouncing bullets.</summary>
        Shikigami,

        /// <summary>Slashes through the watched bullets nearest to the middle of the screen, see-through first, that poke holes in slider beams (the slices fall like petals); rings of straight beams flying out of her.</summary>
        Slash,

        /// <summary>A song of notes: rhythm-timed bullet waves.</summary>
        Song,

        /// <summary>Raiko: five taiko drums circle her and are beaten in turn; every beat sends out a ripple that makes bullets swell.</summary>
        Taiko,

        /// <summary>Ringo: every bullet leaves two copies behind it, every second three is skewered on a beam, every sixth is thrown out again, and big bullets turn the others round.</summary>
        Dango,

        /// <summary>
        /// Lily White: branches grow from the sides and corners of the screen (each as big as a sub-branch of Yuyuko's tree, wood that hurts). In her attacks every bullet that goes out of the screen at a side grows a flower
        /// on the branches, evenly spread (as often and as fast as Yuyuko's); eight beats after it started to grow, each flower bursts into petal bullets. In her pauses no new flowers grow, but the ones there still burst on time.
        /// </summary>
        Spring,

        /// <summary>
        /// Urumi Ushizaki: no pauses. Every eight beats a push is announced: for four beats everything on the screen glows, turns light grey and shakes a little, and every eighth bullet swells to one and a half times its size; then all of it gets an extra
        /// straight speed in the direction of the line from her to the player (as it is when the announcement begins), which adds up with every push. What is shot while the push is announced is caught by it too.
        /// Every circle that is hit and every slider that is over gets a grey combo colour, glows a little and falls on the player, as Zanmu's bullets fall (a slider keeps its shape).
        /// </summary>
        Momentum,

        /// <summary>
        /// Shinmyoumaru Sukuna: in her attacks every bullet and every beam (and its hitbox) is sized by its distance from her: nothing at the edge of her magic circle, up to three times its size as far from that edge as the playfield is wide, and the
        /// further the more it glows. During the warning before an attack the sizes and the glow change to those numbers and everything shakes (1-2 px); they change back after the attack. Kyouko's wall sound plays at the start of every attack.
        /// </summary>
        Inchling,

        /// <summary>
        /// Luna Child: in her attacks every hitsound is muted, and every bullet and beam is drawn blurry (soft glowing edges), more the further from her; inside her magic circle all is normal (the hitboxes stay as they are). She shoots nothing else than rings of arc beams (in a spinner too): every two beats a ring of 20 arcs with 20 gaps between them
        /// flies out from her as a circle, turned a little further every time; they hurt like a slider body.
        /// </summary>
        Silence,

        /// <summary>
        /// Ichirin Kumoi and Unzan: the cloud's head stands behind her, looking at the player. In her attacks every 8 beats a hand (left and right in turn) is drawn slowly back (a warning), then thrown at the player along an outer arc, speeding up a little, to the wall behind the player; Mokou's landing rings (no big circle) come out
        /// of it, the field shakes 1-2 px for 4 beats and the Moon's hit sound of Hecatia plays; 8 beats later the hand returns in a straight line. In a pause both returned hands clap in front of her: 4 rings of ellipses whose outline is an arrowhead bullet (a sharp tip towards the player, arc sides), and the same shake and sound. Hands at home swing a little, slowly. In the warning the head grows from nothing, the hands fade in and the first hand is already drawn back; it all goes the other way when her phase is over. She shoots nothing else (the spinner's stars are gone).
        /// </summary>
        Cloud,

        /// <summary>Daiyousei: in her attacks everything turns green and glows, hurts like a slider body, comes in again from the other side when it leaves the screen (once), and cannot be destroyed: others only get a copy.</summary>
        Verdant,

        /// <summary>Wakasagihime: small stars, twice as often; in her attacks the screen is ocean blue, bullets swim from side to side, some are bubbles that pop into rings, and seaweed grows from the bottom and floats upwards.</summary>
        Tide,

        /// <summary>Tojiko: lightning from the top of a dark screen, see-through and harmless at first, and at the player, throwing small bullets back from where it ends; every bullet that leaves through the top falls back as a small bright ellipse.</summary>
        Storm,

        /// <summary>Yumemi: flowers of beams; in her attacks every tenth bullet has a beam for a tail; in her pauses everything is pulled away from her and the screen shakes.</summary>
        Possibility,

        /// <summary>Eika: ellipses in rings; every four beats everything gets as much speed again sideways, the way depending on the distance from her; in her attacks bullets that touch stick together, as the law of impulse says.</summary>
        Stacking,

        /// <summary>Futo: everything loses speed the nearer it gets to the wall; when a pause starts a boat comes at the player out of the wall nearest her, from behind her; what it touches slides out and is turned once to fly straight out of it.</summary>
        Drift,

        /// <summary>Shion: talismans in hexagons that come back once from the border; every eight beats everything turns dark blue and flies back the way it came, with red arrows as a warning.</summary>
        Misfortune,

        /// <summary>Chimata: walls of talismans from two sides every four beats, rings of talismans round the player; the talismans of the walls that come near the player turn into knives that creep at them.</summary>
        Market,

        /// <summary>Hisami: rings of four; every four beats of an attack what is round the player leaves previews that fly off two beats later, and slider beams are fired again four beats later.</summary>
        Recording,

        /// <summary>Chiyari: bats that fly straight; in her attacks three rings of pools of blood turn round her, and a bullet that touches one turns red and is aimed at the player.</summary>
        Bloodlust,

        /// <summary>Yuugi: big basic bullets; every eight beats a stamp sends out a ring that throws the bullets it touches outwards, the faster and the brighter the closer to her.</summary>
        Shockwave,

        /// <summary>Joon: golden bullets that fall; every four beats part of the bullets turn gold and fall, bouncing twice like balls, losing half their energy every time.</summary>
        Fortune,

        /// <summary>Shizuha: she shoots autumn leaves (maple leaves); every fourth bullet turns orange in an attack, falls as a leaf in the pause, lies on the bottom of the screen and falls upwards in the next attack.</summary>
        Autumn,

        /// <summary>Saki: rings of beams; attacks like Remilia's, with a brown dim and a giant horse's head; every bullet turns the way from her to the player and speeds up to 1.2 times its speed over an attack, and back over the pause.</summary>
        Stampede,

        /// <summary>Wriggle: every sixteenth bullet on the screen is a firefly, twice as big, bright green, glowing, that drifts slowly and wanders from side to side.</summary>
        Swarm,

        /// <summary>Three planets fire different patterns at once.</summary>
        ThreeWorlds,

        /// <summary>
        /// Iku Nagae (2026-11-24): rings of basic bullets twice as big that spiral out round where they were fired, at one speed, every bullet leaving a narrow beam eight beats long behind it. In her section
        /// every five neighbouring bullets of a ring (not one that ricochets) are tied together by straight beams that never get longer than three osu! circles: none can fly further from the others.
        /// (A placeholder until then: "Lightning lines with a long telegraph".) Reworked 2026-11-26: every ring of her section - the circles', the sliders', hers - is five bullets joined as a five-pointed
        /// star of straight beams; half the stars hurt and half are harmless, swapping every four beats.
        /// </summary>
        Thunder,

        /// <summary>
        /// Sakuya: during her attacks several spirals of knives (pointing at her) appear round her, a good way off, and stay with her while every bullet and beam on the screen stands still.
        /// When the attack ends everything on the screen is mirrored along both axes and turns into knives; the held knives are mirrored too and fly out at the player without turning.
        /// She shoots knives instead of stars (in a spinner too).
        /// </summary>
        TimeStop,

        /// <summary>Bullets fire from random positions around the player.</summary>
        Unconscious,

        /// <summary>Bullets whose shape and colour are unknown until they are close.</summary>
        Unknown,

        /// <summary>
        /// Letty: no pauses (her attacks follow each other); she shoots arrowheads (which fly straight) instead of stars. ALL the sliders of her section are sliderwhistles, so every slider shoots its laser beams (from where it is, as a whistled slider does). Every slice of a beam lives 4 beats; then it is gone at once (the beam is eaten away from its oldest end at half the speed it grew) and
        /// dissipates into bullets (one per beam, round, half size and half speed, every eighth of a beat along the beam, so the whole beam is gone two slider-lengths after the first slice), which fly against the way the slider's path goes there.
        /// </summary>
        Winter,

        /// <summary>
        /// Sannyo Komakusa: in her attacks she throws a ring of 8 smoke clouds every 8 beats (grey, see-through, slowly swelling and swaying, half as fast as Raiko's ripples, never fading: they go on until they have left the playfield). Bullets inside smoke are half transparent, twice as big
        /// and hurt like a slider body (they are not used up, they cost the slider damage every interval). The smoke itself does not hurt. A sound plays at every throw (the one of Kyouko's walls).
        /// </summary>
        Smoke,

        /// <summary>
        /// Seiran: during an attack every ring has a quarter of its bullets, and every bullet is shot eight times in a row (the way Ringo's bullets have copies behind them): the first shot is the bullet alone,
        /// the second has one more bullet to its left and one to its right (turned a third as far as Yukari's side bullets are), and the third to the eighth have two on each side. Her bullets are as big as a plain bullet.
        /// </summary>
        Volley,

        /// <summary>
        /// Zanmu Nippaku: no pauses; she shoots basic bullets (also in a spinner) and has no big beams. Every sixteen beats she sends out one smooth, see-through grey ripple (twice as fast as Raiko's, it does not hurt; a power-up warning and an impact sound at every one): every bullet and every beam that it goes over stops
        /// where it is (grey, still hurting), and eight beats after the ripple started (at the latest when her section ends) everything it has stopped falls like it does when the player dies, in the direction of the line from her to the player (as it is when the fall begins; it does not change while it falls), getting darker as it falls (no warning). While her section lasts a giant grey see-through
        /// skull shows over a dimmed grey background and grows slightly, and the graveyard sound plays an octave down.
        /// </summary>
        Death,

        /// <summary>
        /// Watatsuki no Yorihime: she shoots paper talismans in rings shaped like a pentagon (also in a spinner). With other bosses on the map she does what they do herself: in a section she shares, what the boss beside her does, the whole section long and four beats behind; in a section of her own the last one first, each after a gap of
        /// four beats, with half their bullets and beams. When there is nobody to repeat, during an attack every second bullet that has passed all the way through the border of the screen is shot again from her, half as big and half as fast, towards the place where it left. Every slider's beam that reaches the border is copied from her too, towards that place, half as wide. She has no big beams of her own.
        /// </summary>
        Return,

        /// <summary>
        /// Doremy: in her attacks every circle and slider has a dark blue copy mirrored through the middle of the playfield, which shoots what the original shoots, mirrored, three quarters
        /// as big and twice as fast (the spinner's stars too). No beams; plain bullets, in two chains of three-bullet rings that turn opposite ways.
        /// </summary>
        Dream,

        /// <summary>Sekibanki: every eight beats of an attack she throws a homing head that leaves a beam behind it; the slices of the beam stay for 32 beats, then fly off.</summary>
        Heads,

        /// <summary>
        /// Sagume: as soon as an attack ends it is played again backwards - every circle and slider of it again where it was, white, the last one first (a slider the other way along its
        /// path), shooting what the original shot the same way, one and a half times as big and half as fast.
        /// </summary>
        Rewind,

        /// <summary>
        /// Gengetsu: no pauses; she shoots basic bullets in double rings. Every ring is shot twice, right after each other, every bullet on the screen speeds up evenly from its own speed to twice it over each of her long attacks,
        /// every fourth bullet is 1.2 times as big, and every fourth beam is twice as thick.
        /// </summary>
        Haste,

        /// <summary>
        /// Enoko Mitsugashira: bear traps, put down like Flandre's eyes (three every sixteen beats, two beats apart, on the player's place, with an approach circle), 2.25 circle radii wide. A closed approach circle arms
        /// the trap, which stays; stepping into it shuts it: it hurts, fades out, and holds the character for four beats. At most 24 on the map (the oldest fades out).
        /// </summary>
        Traps,

        /// <summary>
        /// Nemuno Sakata: she throws Remilia's knives with blades twice as long, in rings. In her attacks the bullets of every fifth circle or slider come out where the player is (not where it is) and fall the way
        /// from it to the player, eight times more gently than ellipses. Every tenth slider beam of her section stops when its slider ends, turns to point at the player, two copies of it come out on each side, and
        /// all five fall towards the player like Zanmu's.
        /// </summary>
        Blades,

        /// <summary>Mugetsu: she shoots arrowheads that fly straight, in rings. In her attacks every bullet goes round her as fast as it flies, half of them one way and half the other, and every fourth ring is three times as dense.</summary>
        Crescent,

        /// <summary>Mima: no pauses; stars with beams for tails; every sixteen beats a giant crescent moon on the player, its back to the outside, grows see-through for four beats, then is solid for eight: it hurts like a slider body and everything that flies into it bounces off it once; when it goes its edges fly off as stars with tails.</summary>
        HalfMoon,

        /// <summary>Kagerou Imaizumi: no pauses; every sixteen beats she throws herself at where the player was, shooting dense white rings only as she flies, and stays eight beats, clawing every beat: three arcs that reach anywhere, see-through first, that cut what is in them in two when they light up, one piece flying on and the other back.</summary>
        Claws,

        /// <summary>Elly: no pauses; Kagerou's claw, one big arc half the playfield's height from her, twice as slow; she slides after the player until they are in reach, and swings a scythe all the time whose blade hurts like a slider body.</summary>
        Reaping,

        /// <summary>
        /// Misumaru Tamatsukuri: she throws a yin-yang orb at the player every eight beats (one and a half times as big as Reimu's; it ricochets off the walls and off the other orbs, hurts like a slider body and is gone after
        /// sixteen beats), and every thirtieth bullet of her section turns into one. In her attacks bullets that touch ricochet off each other's bodies, once each.
        /// </summary>
        Orbs,

        /// <summary>
        /// Suika Ibuki: every four beats she stomps: what is within four circle radii of her is thrown on twice as fast, glowing like magma, with a narrow tail of beam two beats long, and bursts into four small ellipses at the
        /// wall; the stomp hurts the player there, and thick cracks of magma in the ground hurt like a slider body for two beats. Every sixteen beats a wide glowing crack, as jagged as the World's Ender's cut, grows
        /// from her towards the player over eight beats, with branches; it hurts like a slider body and eight beats later it explodes (an impact frame on it) into glowing ellipses.
        /// </summary>
        Fissure,

        /// <summary>
        /// Yuki: in her attacks one beam from her, twice as thick as a spinner's and growing (it was the old laser bursts, five beams), aimed at the player and turning slowly towards them; every slice of it goes out where the player was when it was fired, and leaves a
        /// scorch mark there (a spot of the beam, as wide as the beam was) for eight beats that hurts like a slider body; Marisa's star is on her while she fires. Every four beats she shoots rings of five ricochet stars from five places round her.
        /// </summary>
        Scorch,

        /// <summary>
        /// Yumeko: fans of five knives (yellow handles) at the player every two beats; every eighth bullet turns into a knife that falls towards where the player was. Everything that leaves the screen in sixteen beats
        /// comes back in the next four as knives, from where it left, straight across from its wall, four times as close together.
        /// </summary>
        Recall,

        /// <summary>
        /// Shou Toramaru: a cross of beams grows from the middle of the screen past its edges and turns, clockwise in her attacks and anticlockwise in her pauses; every fourth bullet fired comes out of the cross instead,
        /// spread evenly along it, flying across it to one side or the other. Every four beats she shoots a ring of sixteen beams that wave from side to side.
        /// </summary>
        Pagoda,

        /// <summary>
        /// Eirin Yagokoro: every eight beats the four nearest bullets of every group are joined into a constellation by a beam (see-through for four beats first); the bullets fly on as they were, each leaving a
        /// frozen copy of itself that stands with the beams for four beats while they hurt (since 2026-11-29; the bullets themselves stood before). Constellations do not overlap.
        /// </summary>
        Constellation,

        /// <summary>
        /// Megumu Iizunamaru: no pauses; every half beat five straight endless beams from her, see-through for four beats and solid for four, each set turned five degrees from the last (the other way every 32 beats).
        /// Every eight beats every bullet on the screen turns into a star like Marisa's and ricochets once.
        /// </summary>
        Galaxy,

        /// <summary>
        /// Kana Anaberal: every sixteen beats 64 bullets stop, grow to twice their size, turn white and glow; eight beats later they fly off, each its own way, twice as fast, and ricochet three times. Every eight beats
        /// she shoots a fan of three bullets twice as big as a plain one at the player.
        /// </summary>
        Poltergeist,

        /// <summary>
        /// Eternity Larva: she shoots butterflies that flap their wings and drift and wander as Wriggle's fireflies. Every eight beats every twentieth bullet on the screen turns aquamarine and flies at half its speed with
        /// a red ring round it (as Patchouli's fire) for four beats; then it swells to a big round bullet two circle radii wide, with Mokou's impact sound, and shrinks back over the next four beats.
        /// </summary>
        Metamorphosis,

        /// <summary>
        /// Nitori Kawashiro: in every attack a giant spinning icosahedron of beams (one for every edge) fades in round the middle of the playfield, turning about the line through two corners across the screen, every
        /// next attack the other way; it grows to a little wider than the playfield over eight beats and lasts the whole attack, and in the pause it comes apart into plain bullets half the size. She shoots an arc of beam ten
        /// degrees wide at the player every quarter beat.
        /// </summary>
        Icosahedron,

        /// <summary>
        /// Mai: no pauses; one giant snowflake of beams after another, standing where she was (thick arms narrowing to their tips, branches fewer and shorter further out, a see-through preview growing ahead): it grows from the middle out over eight beats as Yuyuko's tree does, then goes again from the middle out over the next
        /// eight, coming apart into plain bullets half the size that fly out from its middle.
        /// </summary>
        Snowflake,

        /// <summary>
        /// Benben Tsukumo: every slider's beam in her section has another above and below it (harmless for four beats); she throws three parallel beams as thin as a slider's at the player in her attacks; every second bullet that crosses a
        /// beam becomes a note that flies at half speed, swelling to twice it and back, and turns towards the player once.
        /// </summary>
        Strings,

        /// <summary>
        /// Ellen: a fan of twenty ellipses at the player every two beats, every two neighbouring ellipses joined by a beam over and over (see-through for a beat, hurting for a beat, gone for a beat); Socrates,
        /// her cat, comes out of her and every four beats (more often when far from the player) jumps onto a bullet within four circle radii, red arrows showing where a beat before, rides it, and hurts like a slider body.
        /// </summary>
        Familiar,

        /// <summary>
        /// Yoshika Miyako: as Seiga, but every fourth bullet that leaves the playfield in her section comes back, at its own speed, leaving static copies of the talisman behind it, end to end, each there for eight
        /// beats. She throws fans of five knives with red handles at the player.
        /// </summary>
        Jiangshi,

        /// <summary>
        /// Matenshi: always in the middle; her big wings come out of her and open, then sway, and hurt like a slider body; every second bullet fired comes out of the wings as a glowing feather, flying away from
        /// her. Every four beats two beams three circle radii wide come down from the top, one over the player and one elsewhere, after a preview of four beats, and last four beats.
        /// </summary>
        FallenAngel,

        /// <summary>
        /// Yatsuhashi Tsukumo: no pauses. Her section is an 18-key osu!mania convert of the map (osu!mania's own converter): every note falls down its lane from the top of the screen as a beam four times as thick as a
        /// normal one, in four beats from top to bottom, reaching the bottom on its note (an approach circle closes at the top of its lane first); a tap is a round dot of beam, a held note a beam exactly as long as it is held. The map's own objects stay.
        /// </summary>
        Koto,

        /// <summary>
        /// Keiki Haniyasushin: in her section the rings come half as often with twice as many bullets, and every ring is a square; every fifth bullet that goes out of the screen comes back the way it came as a
        /// beam four beats long. She shoots very dense squares of plain bullets every four beats.
        /// </summary>
        Haniwa,

        /// <summary>
        /// Tsukasa Kudamaki: every fourth beam of her section bounces once off the border of the screen. She shoots rings of six big balls (two circle radii, drawn sharp); every tenth bullet fired in her section
        /// comes out of the edge of the balls instead, the six in turn, and flies on as it was fired.
        /// </summary>
        PipeFox,

        /// <summary>
        /// Yamame Kurodani (2026-11-20): no pauses. Every sixteen beats a giant spider web of beams - twenty-five threads out from the middle and arcs between them, rung after rung - grows from where she is over
        /// eight beats (as Mai's snowflake, after a see-through preview of eight beats), swaying slowly, and is taken away again from the middle out over the next eight. Every second bullet that flies into it
        /// is caught there and sways with it, until the web goes and lets it fly on.
        /// </summary>
        Web,

        /// <summary>
        /// Hata no Kokoro (2026-11-20): no pauses. Every eight beats her mood changes - purple, blue, aquamarine, orange, and again - and everything on the screen with it, glowing in its colour: arrowheads aimed
        /// at the player, ellipses pulled at the player, stars that ricochet, then a fall to the bottom (arrows warn where each bullet will fall); a giant see-through mask of the mood shows on the background.
        /// She shoots very dense rings of bullets, of her mood.
        /// </summary>
        Masks,

        /// <summary>
        /// Merlin Prismriver (2026-11-20): in her attacks the map's circles and sliders do not hurt and shoot nothing of their own: each sends out a thick white ring instead, as Raiko's ripples go out, which
        /// hurts like a slider body - but when the player is on it as it is hit it clears every bullet and beam round it, and its ring is half as solid and harmless. They glow green, green arrows close in on
        /// them instead of their numbers. In a spinner she throws rings of six circles and sliders, each sending out such rings, half as solid and harmless while the player is on it.
        /// </summary>
        Trumpet,

        /// <summary>
        /// Rin Kaenbyou (2026-11-21): every bullet fired in her attacks stops 16 beats after it was fired and swells to twice its size (it hurts as big); 8 beats later it flies on as it flew, shrinking back.
        /// A flashing circle as big as it will swell warns of it. She shoots round bullets.
        /// </summary>
        Kasha,

        /// <summary>
        /// Aunn Komano (2026-11-21): she shoots curving beams, six at a time, that bend ever more, loop and fly out. Every bullet fired in her section swells to twice its size as it is fired (it hurts as
        /// big), then sets off at the player and moves four beats that way, stands four beats, sets off at the player again, and so on, each by its own clock; an arrow warns of every move.
        /// </summary>
        Komainu,

        /// <summary>
        /// Momiji Inubashiri (2026-11-21): no pauses. For 8 beats every bullet that crosses the top or the bottom of the screen is caught there and laid into a dense pile along it; then the two piles move to
        /// the middle until they crash, and every bullet flies off away from the middle, drawing a narrow beam 8 beats long behind it. For 8 beats nothing is caught, then again.
        /// </summary>
        Patrol,

        /// <summary>
        /// Star Sapphire (2026-11-21): no pauses; she stands in the middle. She shoots stars out that make a turning sphere of lines round her, growing for 8 beats until its edge is just past the screen's,
        /// turning as big for 8, and pulled back into her over 8; after 8 more beats again.
        /// </summary>
        Starlight,

        /// <summary>
        /// Shinki (2026-11-22): she stands at the top of the screen, as Kaguya does, with three pairs of swaying wings. Every bullet fired in her section comes out of the middle of a wing instead, the six in turn,
        /// as six turning streams (neighbours turning the other way round); every beam is fired again from a wing, at the player, straight.
        /// </summary>
        Creation,

        /// <summary>
        /// Watari Nina (2026-11-22): every 16 beats a golden beam along the line from her to the player: 8 beats a see-through preview, then it widens from its middle line and hurts for 8 beats. While it is
        /// there every bullet that leaves the screen comes back out of the beam's side, flying straight away from it. She shoots fans of three big balls.
        /// </summary>
        Mirage,

        /// <summary>
        /// Ubame Chirizuka (2026-11-22): every 8 beats she throws a fan of ten dolls that hurt like a slider body. Every bullet a doll touches is shot again from it at the player, half as big again, with a
        /// flash; such bullets of two different dolls bounce off each other once.
        /// </summary>
        Effigy,

        /// <summary>
        /// Ariya Iwanaga (2026-11-22): her section goes in stretches of 16 beats: what is flying when one begins stops, grey; every circle and slider that is over in it stays, grey and still, and shoots nothing;
        /// when it ends, after a big flash, they all shoot what they held at once and go, and the rest flies on. She shoots a grid of ellipses down from the top that bounce once off the bottom.
        /// </summary>
        Fossil,

        /// <summary>
        /// Aya Shameimaru (2026-11-22): no pauses. She dashes from edge to edge of the screen, fast, each time along the line through the most bullets (a see-through beam warns of it), leaving a beam behind her
        /// for eight beats; what she passes flies out to the side of her way, twice as fast. She shoots fans of five arrowheads that pull towards the player, as Chen's.
        /// </summary>
        Wind,

        /// <summary>
        /// Hatate Himekaidou (2026-11-22): no pauses. Every eight beats she throws a photo frame at where the player is, shrinking as it flies; when it gets there she takes the picture: everything flying
        /// turns to fly the way from the frame to the player, half as fast. A player in the frame is hit, and for four beats the character follows where the mouse was four beats before.
        /// </summary>
        Spoiler,

        /// <summary>
        /// Lyrica Prismriver (2026-11-23): every circle and slider of her section comes again four beats later, twice as far from the middle of the playfield (kept on the screen), with an approach twice as long,
        /// shooting half as many bullets and beams.
        /// </summary>
        Keyboard,

        /// <summary>
        /// Kurumi (2026-11-23): in her section every slider shoots a beam instead of bullets, every circle a ring of straight beams four beats long; every beam that leaves the screen altogether shoots a fan of
        /// basic bullets 120 degrees wide back in from where it left.
        /// </summary>
        Vampire,

        /// <summary>
        /// Son Biten (2026-11-23): every slider's beam stands still, twice as big and as thick, for four beats after it begins, then flies on as it would, spinning. She throws rings of 15 straight beams four
        /// beats long that spin as they fly out, every next one the other way round.
        /// </summary>
        Staff,

        /// <summary>
        /// Noroiko (2026-11-23): every half beat she throws a curse - the character 呪 drawn in beams - to her left and to her right; for eight beats each speeds up and turns towards the player. Every slider of her
        /// section throws one too instead of its beam, as big as the slider.
        /// </summary>
        Curse,

        /// <summary>
        /// Kogasa Tatara (2026-11-23): the circles and sliders of her section turn round the middle of the playfield (every second the other way round), standing where the map has them when they are due, and
        /// stay eight beats after they are over, red or blue, hurting as a slider's body does; instead of shooting all at once they shoot their bullets out from the middle over those eight beats. She shoots six
        /// very dense spirals of basic bullets.
        /// </summary>
        Surprise,

        /// <summary>
        /// Meira (2026-11-24): no pauses. Every sixteen beats she slides after the player three times in eight beats, as Elly does, leaving thick beams behind her; then for eight beats she shoots streams of
        /// fans of five basic bullets at the player. When she slides again the beams before go, every slice of them into a ring of five small basic bullets.
        /// </summary>
        Sword,

        /// <summary>
        /// Narumi Yatadera (2026-11-24): no pauses. Every bullet of her section starts at half its speed; her waves, sent out every two beats like Raiko's ripples, give a bullet they go over its speed back.
        /// Every eight beats she throws a big ball that homes on the player for eight beats, shooting a ring of ten basic bullets every two beats.
        /// </summary>
        Statue,

        /// <summary>
        /// Parsee Mizuhashi (2026-11-24): big balls every eight beats leave a trail of Yuyuko's flowers that stand eight beats and then fly apart into petals. Her clone in the middle of the playfield shoots
        /// arrowheads at the player every beat; one that leaves the screen fans half-size basic bullets back in, 120 degrees wide.
        /// </summary>
        Jealousy,

        /// <summary>
        /// Sara (2026-11-25): every bullet of her section flies at twice its speed by her, slowing evenly to half of it at the edge of the screen. Every sixteen beats two thick beams to her sides, after a
        /// preview, close in to 87 degrees apart over eight beats (with the Master Spark's sound and a shake) and fade. Gapless rings of basic bullets, every fourth left out, every two beats.
        /// </summary>
        Gatekeeper,

        /// <summary>
        /// Mai Teireida (2026-11-25): no pauses; she stays where she is. Every sixteen beats 36 thin beams from her to the edge of the screen, an eight-beat preview, then eight beats solid. Every bullet of
        /// her section moves in steps of four beats, by its own clock: twice as fast 45 degrees to the left of its way, stops, 45 degrees to the right, stops... Rings of thirty talismans every two beats.
        /// </summary>
        Bamboo,

        /// <summary>
        /// Satono Nishida (2026-11-25): every bullet that goes out of the top comes back down from there; every one that goes out of the bottom leaves a talisman behind, aimed at the player, flying straight.
        /// Every quarter beat a Marisa's star comes out somewhere in her magic circle, stands two beats and flies off along the line from her to the player.
        /// </summary>
        Myoga,

        /// <summary>
        /// Takane Yamashiro (2026-11-25): no pauses. The bullets of her section fly the slower the bigger they are (twice their speed for a basic bullet). Every bullet twice as big as a basic one or more
        /// grabs the smaller ones that come within an osu! circle of it: they go round it on tilted circles, like an atom's. Rings of ten big balls every eight beats.
        /// </summary>
        Satellites,

        /// <summary>
        /// Tewi Inaba (2026-11-25): every 32 beats four big beams from her, two to her left and two to her right (an X round the line to the player), after a preview; they swing and slide out into two
        /// parallel beams to either side of her, along the line to the player, solid for 16 beats in all. She stays where she is meanwhile.
        /// </summary>
        Hare,

        /// <summary>
        /// Orange (2026-11-25): she stands in the middle. A big orange, four osu! circles across, grows there in the warning and stands eight beats; then it splits into its ten slices, which fly
        /// out of the screen and come back, again and again, each time forming the orange as they meet. While one flies out another grows, and from then on one orange's slices come back as the other's go.
        /// </summary>
        Citrus,

        /// <summary>
        /// Yuiman Asama (2026-11-26): every bullet fired in her section comes out of one of four points that turn round her - red, yellow, green, blue - two side by side, in streams that curl into arcs
        /// round her, off her middle. Every eight beats of her attacks a ring of ten arrowheads that let basic bullets out to their left and right as they fly.
        /// </summary>
        Pinwheel,

        /// <summary>
        /// Yachie Kicchou (2026-11-26): no pauses. Rings of twelve turning arrowheads, three circle radii round, shot every beat each its own way, that close in to their middle over four beats and open
        /// out over four, again and again. One giant lattice of cubes in beams after another, standing where she was: see-through, then solid from the middle out, then gone again from the middle out.
        /// </summary>
        Cubes,

        /// <summary>
        /// Rikako Asakura (2026-11-26): the Earth seen from orbit over the screen in her attacks; asteroids fly across all through her section and every bullet bounces off them. Every attack a satellite
        /// comes in from behind her and flies on across, turning to the player every four beats; a big beam both ways for eight of every sixteen beats; a square grid of beams goes with it, see-through and
        /// harmless but where its grey waves, sent out every eight beats, go over it.
        /// </summary>
        Space,

        /// <summary>
        /// Shingyoku (2026-11-27): every so often she turns into a yin-yang orb as big as her magic circle and throws herself at the player, ricochets off the edges twice and goes back; while an orb she
        /// hurts, and bullets that fly into her bounce off. With other bosses on the screen she throws them instead, as orbs, and they go on with their mechanics.
        /// </summary>
        YinYang,

        /// <summary>
        /// YuugenMagan (2026-11-27): she stands where Kaguya stands, in five big eyes joined by lightning; the bottom four shoot every second bullet fired again at the player, each its own kind; the top one
        /// fires a beam at the player; every sixteen beats every eye throws lightning; the finished circles and sliders are thrown at the player out of the eyes in turn, golden.
        /// </summary>
        EvilEyes,

        /// <summary>
        /// Elis (2026-11-27): she turns into a big bat and flies after the player for eight beats, hurting, her magic circle taking every bullet she flies through; then she stands and shoots them all back
        /// at the player over eight beats, red, twice as big and fast, with beams behind them.
        /// </summary>
        BigBat,

        /// <summary>
        /// Sariel (2026-11-27): every beam that leaves the screen lets a bat out; she shoots rings of ten slow bats that stream bullets at the player; every eighth bullet that leaves the bottom or the top
        /// comes in at the other side three times, half as big; as her last section ends everything turns dark purple, the screen dims, and all of it turns at the player once.
        /// </summary>
        AngelOfDeath,

        /// <summary>
        /// Kikuri (2026-11-27): she always stands in the middle; in her attacks everything flies straight out from the middle; she shoots rings of 36 of Shou's waving beams; every fourth bullet that
        /// leaves the screen is shot again from her.
        /// </summary>
        Underworld,

        /// <summary>
        /// Konngara (2026-11-27): every sixteen beats (eight after the last sweep) an endless beam from her straight up, after a preview of four beats, sweeps once round her and fades; the bullets in its way are cut in two, across it.
        /// </summary>
        Sweep,

        /// <summary>
        /// Kisume (2026-11-27): everything fired in her section comes from the top of the screen and falls; she stays at the top, going along it over the player, and every four beats stops and shoots
        /// three thick beams straight down.
        /// </summary>
        WellBucket,

        /// <summary>
        /// Louise (2026-11-27): every twentieth bullet is twice as big and leaves a trail of knives behind it; each stays where it was left for eight beats, then flies at the player.
        /// </summary>
        KnifeTrail,

        /// <summary>
        /// Momoyo Himemushi (2026-11-27): in her attacks she throws stone blocks that are laid on a grid in from the walls of the screen, hurting like a slider body; in her pauses a big centipede comes in
        /// from behind the wall at her back, charges across at the player and out, and every block it goes through bursts into a square of twenty bullets.
        /// </summary>
        Mining,

        /// <summary>
        /// Kutaka Niwatari (2026-11-27): everything in her section flies at half its speed, and what the circles and sliders fire comes at the player in two streams side by side instead.
        /// </summary>
        Rooster,

        /// <summary>
        /// Lunasa Prismriver (2026-11-27): every eight beats five long parallel beams at the player; the circles and sliders break into pieces that hurt as they are hit or over - cut in two
        /// along her beams while they are solid.
        /// </summary>
        Violin,

        /// <summary>
        /// Keine Kamishirasawa (2026-11-28): in her attacks three streams of beam, eight beats long, out of three points on the edge of her magic circle; every sixteen beats she records ten circles and
        /// sliders, and sixteen beats after each, after a red flash there, five of them shoot five long straight beams and five a ring of five big bullets that split at the walls into five, and again.
        /// </summary>
        History,

        /// <summary>
        /// Minoriko Aki (2026-11-28): every sixteen beats she records where every bullet on the screen is and sixteen beats later shoots a maple leaf from there, the way it flew, a quarter as fast; every
        /// eight beats of her attacks pairs of long beams all round her, standing still while they are there; every leaf bounces off her beams once.
        /// </summary>
        Harvest,

        /// <summary>
        /// Mike Goutokuji (2026-11-28): rings of eight big bullets that burst into rings of eight ellipses eight beats later; every tenth bullet is three times as big and golden; her golden wave bursts
        /// every big bullet it goes over into a golden ring of as many bullets as would fit in it.
        /// </summary>
        Beckon,

        /// <summary>
        /// Chiyuri Kitashirakawa (2026-11-29): every eighth bullet that goes out of the wall behind her (from the player) leaves a straight beam along the way it flew; every eight beats, after a big
        /// golden flash on her, she shoots every bullet that went out of it again, in ten rings, twice as fast.
        /// </summary>
        Crossing,

        /// <summary>
        /// Rika (2026-11-29): in her attacks four huge miniguns come out on the wall nearest her (the top or a side) and spin up, then fire dense streams of glowing orange ellipses straight across, spread over 30 degrees, that
        /// bounce off the circles, sliders, beams and the bosses' things, the screen shaking; she stays where she came in. In her pauses she is in the middle, the circles and sliders are hidden,
        /// harmless and mute and what they fire comes from the edges inwards, and the miniguns, in the corners, fire a stream each at the player, under an interface and over a tech circle on the player.
        /// </summary>
        Miniguns,

        /// <summary>
        /// Yuuma Toutetsu (2026-11-29): fans of five dark purple ellipses that fall, the middle one thrown in an arc through where the player is; every bullet out of the bottom raises a see-through dark
        /// purple liquid (up to half the screen) that hurts like a slider body, its surface a row of ellipses, waving where things fall in; what falls in is half as fast and spouts three small ellipses
        /// up; every 32 beats it drains, its surface flying up and all in it set free.
        /// </summary>
        Petroleum,
    }
}