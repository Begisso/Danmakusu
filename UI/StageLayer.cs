using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Graphics.UserInterface;
using osuTK;
using osuTK.Graphics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace osu.Game.Rulesets.Danmakusu.UI
{
    /// <summary>The pictures that the stages of some bosses are drawn with (the first ones are files in Resources/Textures, the last ones are made here).</summary>
    public enum StageTexture
    {
        Earth,

        /// <summary>The Earth big enough for the World's Ender, with holes where its small chunks sit.</summary>
        EarthBig,

        /// <summary>The very big chunks its halves break into at the split, the thin cracks that warn of them, and the molten edges of the holes at each end of the cut.</summary>
        EarthChunk0,
        EarthChunk1,
        EarthChunk2,
        EarthChunk3,
        EarthChunk4,
        EarthChunk5,
        EarthChunk6,
        EarthChunk7,
        EarthChunk8,
        EarthChunk9,
        EarthChunk10,
        EarthChunk11,
        EarthDebris0,
        EarthDebris1,
        EarthDebris2,
        EarthDebris3,
        EarthDebris4,
        EarthDebris5,
        EarthDebris6,
        EarthDebris7,
        EarthDebris8,
        EarthDebris9,
        EarthDebris10,
        EarthDebris11,
        EarthDebris12,
        EarthDebris13,
        EarthDebris14,
        EarthDebris15,
        EarthDebris16,
        EarthDebris17,
        EarthDebris18,
        EarthDebris19,
        EarthDebris20,
        EarthDebris21,
        EarthDebris22,
        EarthDebris23,
        EarthDebris24,
        EarthDebris25,
        EarthDebris26,
        EarthDebris27,
        EarthDebris28,
        EarthDebris29,
        EarthDebris30,
        EarthDebris31,
        EarthDebris32,
        EarthDebris33,
        EarthDebris34,
        EarthDebris35,
        EarthDebris36,
        EarthDebris37,
        EarthDebris38,
        EarthDebris39,
        EarthDebris40,
        EarthDebris41,
        EarthDebris42,
        EarthDebris43,
        EarthDebris44,
        EarthDebris45,
        EarthDebris46,
        EarthDebris47,
        EarthCracks,
        EarthHoleGlow0,
        EarthHoleGlow1,

        /// <summary>The small chunks as they fly, their broken edges molten.</summary>
        EarthPieceHot0,
        EarthPieceHot1,
        EarthPieceHot2,
        EarthPieceHot3,
        EarthPieceHot4,
        EarthPieceHot5,
        EarthPieceHot6,
        EarthPieceHot7,
        EarthPieceHot8,
        EarthPieceHot9,
        EarthPieceHot10,
        EarthPieceHot11,
        EarthPieceHot12,
        EarthPieceHot13,
        EarthPieceHot14,
        EarthPieceHot15,

        /// <summary>The lit side of a ball, sharp: the white arc the World's Ender's impact frame puts on the side of a bullet that faces the middle (it faces the right edge of the picture).</summary>
        LitArc0,
        LitArc1,
        LitArc2,
        LitArc3,
        LitArc4,
        LitArc5,
        LitArc6,
        LitArc7,

        /// <summary>The chunks that break away from the Earth in the World's Ender (see EarthPieces).</summary>
        EarthPiece0,
        EarthPiece1,
        EarthPiece2,
        EarthPiece3,
        EarthPiece4,
        EarthPiece5,
        EarthPiece6,
        EarthPiece7,
        EarthPiece8,
        EarthPiece9,
        EarthPiece10,
        EarthPiece11,
        EarthPiece12,
        EarthPiece13,
        EarthPiece14,
        EarthPiece15,
        Moon,
        Sun,
        Ufo,
        Taiko,
        BlackHole,

        /// <summary>A wedge that fades out along its length (the apex is at the left edge, the wedge widens to the right): Nue's suction cone.</summary>
        Cone,

        /// <summary>A wedge that fades out along its length, from its apex (at the left edge, where it is brightest) to the right edge, where it is as high as the picture: the cone of light that shows where Utsuho's jets go.</summary>
        Wedge,

        /// <summary>A column of light: as wide as the picture is high, fading out along its length (the bright end is at the left edge).</summary>
        Light,

        /// <summary>A thin soft ring touching the edges of the picture: a ripple.</summary>
        Ring,

        /// <summary>A soft round glow.</summary>
        Glow,

        /// <summary>A pane of glass seen from the side: a thin strip (long side along the picture's width) with bright edges and a few faint glints.</summary>
        Pane,

        /// <summary>A yin-yang orb (red and white with a dark rim), upright.</summary>
        YinYang,

        /// <summary>A white disc with a sharp edge (to be tinted), baked large so that it stays sharp when it is drawn huge: the border and the body of Mokou's big circle.</summary>
        Orb,

        /// <summary>The white glow of a round bullet's body: opaque in the middle and fading out to nothing at the edge (the same curve as the small bullets').</summary>
        OrbGlow,

        /// <summary>A skull (white, with the dark parts of the picture as its opaque parts: to be tinted): Zanmu's.</summary>
        Skull,

        /// <summary>A red circle with a rim, with an eye in it (white lines): Flandre's eye; the circle is as big as her explosion. (Drawn from shapes; there is a vector file of the same picture.)</summary>
        Eye,

        /// <summary>Socrates, Ellen's cat: a white cat's face with a brown outline and whiskers (full colour, drawn white).</summary>
        CatFace,

        /// <summary>Matenshi's wings (the user's picture, cut out by Tools\Bake wings): the right wing, its shoulder at the left (see <see cref="StageLayer.WING_ROOT"/>); the left one its mirror image.</summary>
        WingRight,

        WingLeft,

        /// <summary>
        /// Matenshi's wings cut into their bones and feathers (<see cref="WingRig"/>, 2026-11-15; until then six slices of the angle round the shoulder): each piece the part of the picture that is it, cut to
        /// its own bounds (<see cref="StageLayer.WingPieceBounds"/>; neighbours overlap, more towards the tips, so that no gap opens when they turn a little differently: <see cref="WingRig.OverlapAt"/>).
        /// </summary>
        WingRightPiece0,
        WingRightPiece1,
        WingRightPiece2,
        WingRightPiece3,
        WingRightPiece4,
        WingRightPiece5,
        WingRightPiece6,
        WingRightPiece7,
        WingRightPiece8,
        WingRightPiece9,
        WingRightPiece10,
        WingRightPiece11,
        WingRightPiece12,
        WingRightPiece13,
        WingRightPiece14,
        WingRightPiece15,
        WingRightPiece16,
        WingRightPiece17,
        WingRightPiece18,
        WingRightPiece19,
        WingRightPiece20,
        WingLeftPiece0,
        WingLeftPiece1,
        WingLeftPiece2,
        WingLeftPiece3,
        WingLeftPiece4,
        WingLeftPiece5,
        WingLeftPiece6,
        WingLeftPiece7,
        WingLeftPiece8,
        WingLeftPiece9,
        WingLeftPiece10,
        WingLeftPiece11,
        WingLeftPiece12,
        WingLeftPiece13,
        WingLeftPiece14,
        WingLeftPiece15,
        WingLeftPiece16,
        WingLeftPiece17,
        WingLeftPiece18,
        WingLeftPiece19,
        WingLeftPiece20,

        /// <summary>The frames of a flapping bat (black, with a white outline that fades inwards), Koakuma's: <see cref="StageLayer.BatFrames"/> of them, one after the other; the bat is as wide as the picture over <see cref="StageLayer.BatExtent"/> (see <see cref="StageLayer.BatFrame"/>).</summary>
        Bat0,
        Bat1,
        Bat2,
        Bat3,
        Bat4,
        Bat5,
        Bat6,
        Bat7,

        /// <summary>A pane of glass in the shape of an equilateral triangle (Sunny Milk's prism): its corners are <see cref="StageLayer.PrismCorner"/> of the way from the middle to the edge of the picture, one pointing up.</summary>
        Prism,

        /// <summary>Like <see cref="Cone"/>, for the wider cone (<see cref="DanmakusuBalance.NUE_SHOOT_CONE_HALF_ANGLE_DEGREES"/>) that shows where Nue's UFOs shoot.</summary>
        ShootCone,

        /// <summary>A pool of blood (Chiyari's): an uneven dark red shape with a bright edge, and a vampire's jaw of eight teeth in it (two long fangs).</summary>
        BloodPool,

        /// <summary>Kaguya's giant moon: a big copy of Hecatia's picture.</summary>
        KaguyaMoon,

        /// <summary>The bottom of Kaguya's moon, the only part of it that shows, at a high resolution (made by Tools/MoonCap: the shapes of Hecatia's picture with fine craters of its own): 0.72 of its radius to either side of the middle, the bottom 0.3 of its radius.</summary>
        KaguyaMoonCap,


        /// <summary>A magic circle (white, to be tinted): a thick outer ring touching the edge of the picture, a band of rune marks inside it, a thin inner ring and an eight-pointed star: Toyohime's.</summary>
        MagicCircle,

        /// <summary>A chevron (white, to be tinted) pointing right: an arrow that shows which way something goes.</summary>
        Chevron,

        /// <summary>The big star that sits on a boss while she fires (see <see cref="SoftStar.CreateBig"/>), in Byakuren's colours, and its glow.</summary>
        ByakurenStar,

        ByakurenStarGlow,

        /// <summary>The pictures of Sekibanki's flying head, one after the other (Resources/Textures/sekibanki_head_N.png): <see cref="SekibankiHead0"/> + N.</summary>
        SekibankiHead0,
        SekibankiHead1,
        SekibankiHead2,
        SekibankiHead3,
        SekibankiHead4,
        SekibankiHead5,
        SekibankiHead6,
        SekibankiHead7,
        SekibankiHead8,
        SekibankiHead9,
        SekibankiHead10,
        SekibankiHead11,

        /// <summary>Unzan, Ichirin's cloud (Resources/Textures/unzan_*.png): the head behind her and her two hands.</summary>
        UnzanHead,
        UnzanHandLeft,
        UnzanHandRight,

        /// <summary>Enoko's bear trap seen from above, open (a ring of jaws with teeth pointing in, the brass plate in the middle) and shut (the jaws closed across the middle).</summary>
        BearTrapOpen,
        BearTrapClosed,

        /// <summary>A big five-pointed star in white (to be tinted): Sanae's, behind her attacks.</summary>
        BigStar,

        /// <summary>The glow of <see cref="BigStar"/> on its own (white, to be tinted, drawn additive behind it): Keine's stars where her recorded beams start (2026-11-29).</summary>
        BigStarGlow,

        /// <summary>The outline of a horse's head and neck in white (to be tinted), an eye left open in it: Saki's, behind her attacks.</summary>
        HorseHead,

        /// <summary>Kokoro's masks (2026-11-20), white (to be tinted), eyes and mouth left open: a calm one (purple), an oni's laughing one with horns and fangs (blue), a sad one (aquamarine), a smiling one (orange).</summary>
        MaskNeutral,

        MaskOni,
        MaskSad,
        MaskSmile,

        /// <summary>Futo's boat seen from above (Resources/Textures/futo_boat.png, the user's picture, made with Tools/Bake `boat`): a wooden ship, its stern on the left and its bow on the right, 1352 x 404.</summary>
        Boat,

        /// <summary>The arrow on Seija's dress, pointing right: a triangular head on a straight shaft, white (to be tinted) with a dark outline.</summary>
        SeijaArrow,

        /// <summary>The cracks of the Earth (<see cref="EarthCracks"/>) all white, as they are seen in the World's Ender's impact frame.</summary>
        EarthCracksWhite,

        /// <summary>Murasa's anchor (Resources/Textures/murasa_anchor.png, the user's picture, made with Tools/Bake `anchor`): silver, its ring on the left and its crown on the right, 512 x 433.</summary>
        Anchor,

        /// <summary>Eternity Larva's butterfly seen from above (Resources/Textures/larva_butterfly.png, the user's picture, its white background taken away with Tools/Bake `cutout`): its head at the top, its wings across, 512 x 331.</summary>
        Butterfly,

        /// <summary>Alice's fumo (Resources/Textures/alice_fumo.png, the user's photo of the plush, its white background and shadow taken away with Tools/Bake `fumo`): sitting, facing us, 186 x 256.</summary>
        Fumo,

        /// <summary>A boss's magic circle (Resources/Textures/magic_circle.png) all white, to be tinted (Alice's fumos stand on yellow ones).</summary>
        BossCircleWhite,

        /// <summary>Ubame's doll (Resources/Textures/rumia_fumo.png, the user's photo of a fumo, its white background taken away with Tools/Bake `fumo`): sitting, facing us, 256 x 226.</summary>
        RumiaFumo,

        /// <summary>Kogasa's umbrella (Resources/Textures/kogasa_umbrella.png, the user's photo of a purple paper umbrella with an eye and a tongue, unwrapped round its knob into a circle with Tools/Bake `umbrella`): 512 x 512.</summary>
        KogasaUmbrella,

        /// <summary>A block of Momoyo's stone (Resources/Textures/momoyo_stone.png, the user's picture of a stone block, 16 x 16 pixels made sharp again with Tools/Bake `pixels`, 2026-11-27): 128 x 128.</summary>
        MomoyoStone,

        /// <summary>
        /// Momoyo's centipede, piece by piece (2026-11-28: drawn here in the colours of the user's picture, which was a single 400 x 211 picture until then): a plate of its body seen from above, its
        /// way along x (the head to the right), 256 x 256 ...
        /// </summary>
        CentipedePlate,

        /// <summary>... its head, the way it goes to the right, 256 x 256 ...</summary>
        CentipedeHead,

        /// <summary>... and one joint of a leg (feelers, fangs), from its root on the left to its thin end on the right, 256 x 64.</summary>
        CentipedeLeg,

        /// <summary>One slice of Orange's orange (Resources/Textures/orange.png, the user's picture of an orange cut across: ten slices), the top one, cut out of the whole: the picture is the whole orange's square, see-through but for that slice, so that it turns round the orange's middle (2026-11-25): 512 x 512.</summary>
        OrangeSlice,

        /// <summary>Hatate's photo frame (2026-11-22, drawn here after the user's screenshot): a light rim, 3 : 2, with a white cross in its middle; since 2026-11-24 without its glass (<see cref="PhotoGlass"/>).</summary>
        PhotoFrame,

        /// <summary>The see-through grey glass of Hatate's photo frame (2026-11-24: "frame transparent gray body does not exist until flash happens"), shown as the picture is taken.</summary>
        PhotoGlass,

        /// <summary>
        /// Shinki's wings (2026-11-22, drawn here: white, pink towards the scalloped lower edge, the tip curling up), cut into <see cref="StageLayer.SHINKI_WING_STRIPS"/> strips from the root out, each a little wider than its share so
        /// that no gap opens where the wing bends (see <see cref="StageLayer.ShinkiWingStrip"/>): the right wing's, its root on the left, then the left one's, its mirror image.
        /// </summary>
        ShinkiWingRight0,
        ShinkiWingRight1,
        ShinkiWingRight2,
        ShinkiWingRight3,
        ShinkiWingRight4,
        ShinkiWingRight5,
        ShinkiWingRight6,
        ShinkiWingRight7,
        ShinkiWingLeft0,
        ShinkiWingLeft1,
        ShinkiWingLeft2,
        ShinkiWingLeft3,
        ShinkiWingLeft4,
        ShinkiWingLeft5,
        ShinkiWingLeft6,
        ShinkiWingLeft7,

        /// <summary>Rikako's Earth (Resources/Textures/rikako_earth.jpg, the user's picture of the Earth seen from orbit, 2026-11-26): 1920 x 1080, laid over the whole screen, see-through, in her attacks.</summary>
        RikakoEarth,

        /// <summary>Rikako's satellite (Resources/Textures/rikako_satellite.png, the user's picture, see-through round it): 496 x 371, its dish facing <see cref="StageLayer.SATELLITE_FORWARD_DEGREES"/>.</summary>
        RikakoSatellite,

        /// <summary>
        /// The parts Rikako's satellite comes apart into (round 609, "disassemble into body, radar, solar batteries": Resources/Textures/rikako_sat_*.png, cut out of its picture by Tools/Bake `satparts`),
        /// each its own box of the picture: where it lies in it and its line are <see cref="StageLayer.SATELLITE_PARTS"/>.
        /// </summary>
        RikakoSatBody,
        RikakoSatRadar,
        RikakoSatPanel0,
        RikakoSatPanel1,

        /// <summary>
        /// Rikako's asteroids (Resources/Textures/rikako_rock_N.png, cut out of the user's picture of rocks flying apart with Tools/Bake `rocks`: the 16 biggest, less a cluster of crumbs and one with crumbs
        /// stuck to it), each 256 px on its longer side (<see cref="StageLayer.ROCK_SIZES"/>); how far its hit circle reaches is <see cref="Bullets.Asteroids.HIT_SHARES"/>.
        /// </summary>
        RikakoRock0,
        RikakoRock1,
        RikakoRock2,
        RikakoRock3,
        RikakoRock4,
        RikakoRock5,
        RikakoRock6,
        RikakoRock7,
        RikakoRock8,
        RikakoRock9,
        RikakoRock10,
        RikakoRock11,
        RikakoRock12,
        RikakoRock13,

        /// <summary>Noroiko's 呪 (Resources/Textures/noroiko_curse.png, white, baked from the user's picture by Tools/Bake glyph: 2026-11-26).</summary>
        CurseGlyph,

        /// <summary>
        /// YuugenMagan's circles (Resources/Textures/yuugen_swirl.png: the user's red and white swirl, cut out round by Tools/Bake disc - 2026-11-28; its white made see-through the same day, "clear circles
        /// background": every pixel taken off white by how white it is, so the red arms and the black rim keep their smooth edges).
        /// </summary>
        YuugenSwirl,

        /// <summary>
        /// Rika's minigun (Resources/Textures/rika_minigun_N.png, 2026-11-29: the user's M134 side view, its muzzle on the left, by Tools/Bake rikagun): its six barrels turned a sixth of a step further
        /// round in every picture - <see cref="RikaGun0"/> + N, shown one after the other very quickly while it spins.
        /// </summary>
        RikaGun0,
        RikaGun1,
        RikaGun2,
        RikaGun3,
        RikaGun4,
        RikaGun5,

        /// <summary>
        /// Rika's muzzle flashes (Resources/Textures/rika_flash_N.png: the user's "realistic set of gun shots", an AVIF opened by headless Chrome and cut by Tools/Bake flashes, 2026-11-29): nine
        /// flashes pointing right, each with its hot core 15 % of the way across and half way down - <see cref="RikaFlash0"/> + N, another every 30 ms.
        /// </summary>
        RikaFlash0,
        RikaFlash1,
        RikaFlash2,
        RikaFlash3,
        RikaFlash4,
        RikaFlash5,
        RikaFlash6,
        RikaFlash7,
        RikaFlash8,

        /// <summary>The heat of the minigun's barrel tips (Resources/Textures/rika_minigun_heat.png: white where the gun is, strongest at the muzzle, gone 42 % of the way back), to be tinted orange and added over it.</summary>
        RikaGunHeat,

        /// <summary>Rika's interface (Resources/Textures/rika_frame.png: the user's "cybernetic link" frame, its middle see-through, by Tools/Bake hudframe).</summary>
        RikaFrame,

        /// <summary>Rika's tech circle (Resources/Textures/rika_tech_core/middle/outer.png: the user's second picture, glowing blue arcs, cut by Tools/Bake glowparts - 2026-11-29): the middle with its light, the ring round it, the outer ring - one size, one middle.</summary>
        RikaTechLens,
        RikaTechInner,
        RikaTechOuter,

        /// <summary>A filled triangle pointing right (white, to be tinted), its edges soft, a brighter rim: Rika's four arrows round the tech circle.</summary>
        TriangleArrow,

        /// <summary>A plain white square (to be tinted and stretched): Yuuma's liquid, a column of it at a time (2026-11-29).</summary>
        Solid,
    }

    /// <summary>
    /// A pile of sprites that the field refills every frame (the things of a boss's stage: planets, UFOs, drums, ripples, a tree, a black hole). Positions are the field's.
    /// A layer made <c>clipped</c> only shows what is inside the screen (a ripple is only seen inside the screen).
    /// </summary>
    public partial class StageLayer : CompositeDrawable
    {
        private Sprite[] pool;
        private readonly StageTexture[] wanted;
        private readonly Dictionary<StageTexture, Texture?> textures = new Dictionary<StageTexture, Texture?>();
        private readonly Container? clip;
        private readonly Container? content;
        private int used;
        private readonly CircularProgress[]? arcs;
        private int arcUsed;

        public StageLayer(int capacity, bool clipped, params StageTexture[] textures)
        {
            Origin = Anchor.TopLeft; // positioned manually: children use the field's coordinates
            wanted = textures;
            pool = new Sprite[capacity];

            // (a layer with rings also has a few arcs for the rings that must be exact: AddSolidRing)
            if (Array.IndexOf(textures, StageTexture.Ring) >= 0)
            {
                arcs = new CircularProgress[max_arcs];

                for (int i = 0; i < max_arcs; i++)
                {
                    arcs[i] = new CircularProgress { Origin = Anchor.Centre, Alpha = 0, Progress = 1 };
                }
            }

            for (int i = 0; i < capacity; i++)
                pool[i] = new Sprite { Origin = Anchor.Centre, Alpha = 0 };

            if (clipped)
            {
                content = new Container();

                foreach (var sprite in pool)
                    content.Add(sprite);

                if (arcs != null)
                {
                    foreach (var arc in arcs)
                        content.Add(arc);
                }

                clip = new Container { Masking = true, Child = content };
                AddInternal(clip);
            }
            else
            {
                foreach (var sprite in pool)
                    AddInternal(sprite);

                if (arcs != null)
                {
                    foreach (var arc in arcs)
                        AddInternal(arc);
                }
            }
        }

        private const int max_arcs = 384; // (64 until 2026-11-20: Merlin's rings are arcs too, many at once; 192 until 2026-11-21: and green parts of them where they go over a safe place)

        /// <summary>The layer takes as many sprites as it is given (otherwise what does not fit is left out).</summary>
        public bool Grows { get; init; }

        private void grow()
        {
            int had = pool.Length;

            Array.Resize(ref pool, had * 2);

            for (int i = had; i < pool.Length; i++)
            {
                pool[i] = new Sprite { Origin = Anchor.Centre, Alpha = 0 };

                if (content != null)
                    content.Add(pool[i]);
                else
                    AddInternal(pool[i]);
            }
        }

        [BackgroundDependencyLoader]
        private void load(IRenderer renderer)
        {
            foreach (var kind in wanted)
            {
                textures[kind] = kind switch
                {
                    StageTexture.Earth => BossCharacter.LoadResource(renderer, "Textures.earth.png"),
                    StageTexture.EarthBig => BossCharacter.LoadResource(renderer, "Textures.earth_big.webp"),
                    StageTexture.EarthChunk0 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_0.webp"),
                    StageTexture.EarthChunk1 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_1.webp"),
                    StageTexture.EarthChunk2 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_2.webp"),
                    StageTexture.EarthChunk3 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_3.webp"),
                    StageTexture.EarthChunk4 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_4.webp"),
                    StageTexture.EarthChunk5 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_5.webp"),
                    StageTexture.EarthChunk6 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_6.webp"),
                    StageTexture.EarthChunk7 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_7.webp"),
                    StageTexture.EarthChunk8 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_8.webp"),
                    StageTexture.EarthChunk9 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_9.webp"),
                    StageTexture.EarthChunk10 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_10.webp"),
                    StageTexture.EarthChunk11 => BossCharacter.LoadResource(renderer, "Textures.earth_chunk_11.webp"),
                    StageTexture.EarthDebris0 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_0.webp"),
                    StageTexture.EarthDebris1 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_1.webp"),
                    StageTexture.EarthDebris2 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_2.webp"),
                    StageTexture.EarthDebris3 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_3.webp"),
                    StageTexture.EarthDebris4 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_4.webp"),
                    StageTexture.EarthDebris5 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_5.webp"),
                    StageTexture.EarthDebris6 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_6.webp"),
                    StageTexture.EarthDebris7 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_7.webp"),
                    StageTexture.EarthDebris8 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_8.webp"),
                    StageTexture.EarthDebris9 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_9.webp"),
                    StageTexture.EarthDebris10 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_10.webp"),
                    StageTexture.EarthDebris11 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_11.webp"),
                    StageTexture.EarthDebris12 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_12.webp"),
                    StageTexture.EarthDebris13 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_13.webp"),
                    StageTexture.EarthDebris14 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_14.webp"),
                    StageTexture.EarthDebris15 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_15.webp"),
                    StageTexture.EarthDebris16 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_16.webp"),
                    StageTexture.EarthDebris17 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_17.webp"),
                    StageTexture.EarthDebris18 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_18.webp"),
                    StageTexture.EarthDebris19 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_19.webp"),
                    StageTexture.EarthDebris20 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_20.webp"),
                    StageTexture.EarthDebris21 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_21.webp"),
                    StageTexture.EarthDebris22 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_22.webp"),
                    StageTexture.EarthDebris23 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_23.webp"),
                    StageTexture.EarthDebris24 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_24.webp"),
                    StageTexture.EarthDebris25 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_25.webp"),
                    StageTexture.EarthDebris26 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_26.webp"),
                    StageTexture.EarthDebris27 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_27.webp"),
                    StageTexture.EarthDebris28 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_28.webp"),
                    StageTexture.EarthDebris29 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_29.webp"),
                    StageTexture.EarthDebris30 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_30.webp"),
                    StageTexture.EarthDebris31 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_31.webp"),
                    StageTexture.EarthDebris32 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_32.webp"),
                    StageTexture.EarthDebris33 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_33.webp"),
                    StageTexture.EarthDebris34 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_34.webp"),
                    StageTexture.EarthDebris35 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_35.webp"),
                    StageTexture.EarthDebris36 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_36.webp"),
                    StageTexture.EarthDebris37 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_37.webp"),
                    StageTexture.EarthDebris38 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_38.webp"),
                    StageTexture.EarthDebris39 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_39.webp"),
                    StageTexture.EarthDebris40 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_40.webp"),
                    StageTexture.EarthDebris41 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_41.webp"),
                    StageTexture.EarthDebris42 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_42.webp"),
                    StageTexture.EarthDebris43 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_43.webp"),
                    StageTexture.EarthDebris44 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_44.webp"),
                    StageTexture.EarthDebris45 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_45.webp"),
                    StageTexture.EarthDebris46 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_46.webp"),
                    StageTexture.EarthDebris47 => BossCharacter.LoadResource(renderer, "Textures.earth_debris_47.webp"),
                    StageTexture.EarthPieceHot0 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_0.webp"),
                    StageTexture.EarthPieceHot1 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_1.webp"),
                    StageTexture.EarthPieceHot2 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_2.webp"),
                    StageTexture.EarthPieceHot3 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_3.webp"),
                    StageTexture.EarthPieceHot4 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_4.webp"),
                    StageTexture.EarthPieceHot5 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_5.webp"),
                    StageTexture.EarthPieceHot6 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_6.webp"),
                    StageTexture.EarthPieceHot7 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_7.webp"),
                    StageTexture.EarthPieceHot8 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_8.webp"),
                    StageTexture.EarthPieceHot9 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_9.webp"),
                    StageTexture.EarthPieceHot10 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_10.webp"),
                    StageTexture.EarthPieceHot11 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_11.webp"),
                    StageTexture.EarthPieceHot12 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_12.webp"),
                    StageTexture.EarthPieceHot13 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_13.webp"),
                    StageTexture.EarthPieceHot14 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_14.webp"),
                    StageTexture.EarthPieceHot15 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_hot_15.webp"),
                    StageTexture.EarthCracks => BossCharacter.LoadResource(renderer, "Textures.earth_cracks.webp"),
                    StageTexture.EarthCracksWhite => whitened(renderer, "Textures.earth_cracks.webp"),
                    StageTexture.EarthHoleGlow0 => BossCharacter.LoadResource(renderer, "Textures.earth_hole_glow_0.webp"),
                    StageTexture.EarthHoleGlow1 => BossCharacter.LoadResource(renderer, "Textures.earth_hole_glow_1.webp"),
                    StageTexture.Moon => BossCharacter.LoadResource(renderer, "Textures.moon.png"),
                    StageTexture.KaguyaMoon => BossCharacter.LoadResource(renderer, "Textures.moon_big.webp"),
                    StageTexture.KaguyaMoonCap => BossCharacter.LoadResource(renderer, "Textures.moon_cap.webp"),
                    StageTexture.Sun => BossCharacter.LoadResource(renderer, "Textures.sun.png"),
                    StageTexture.Ufo => BossCharacter.LoadResource(renderer, "Textures.ufo.png"),
                    StageTexture.Taiko => BossCharacter.LoadResource(renderer, "Textures.taiko.png"),
                    StageTexture.Skull => BossCharacter.LoadResource(renderer, "Textures.skull.png"),
                    StageTexture.UnzanHead => BossCharacter.LoadResource(renderer, "Textures.unzan_head.png"),
                    StageTexture.UnzanHandLeft => BossCharacter.LoadResource(renderer, "Textures.unzan_hand_left.png"),
                    StageTexture.UnzanHandRight => BossCharacter.LoadResource(renderer, "Textures.unzan_hand_right.png"),
                    StageTexture.BlackHole => BossCharacter.LoadResource(renderer, "Textures.black_hole.png"),
                    StageTexture.Cone => bake(renderer, makeCone(ConeStartFor(DanmakusuBalance.NUE_CONE_HALF_ANGLE_DEGREES))),
                    StageTexture.ShootCone => bake(renderer, makeCone(ConeStartFor(DanmakusuBalance.NUE_SHOOT_CONE_HALF_ANGLE_DEGREES))),
                    StageTexture.Wedge => bake(renderer, makeWedge()),
                    StageTexture.BloodPool => bake(renderer, makeBloodPool()),
                    StageTexture.Light => bake(renderer, makeLight()),
                    StageTexture.Ring => bakeRings(renderer),
                    StageTexture.Glow => bake(renderer, makeGlow()),
                    StageTexture.Pane => bake(renderer, makePane()),
                    StageTexture.YinYang => bake(renderer, makeYinYang()),
                    StageTexture.Orb => bake(renderer, makeOrb()),
                    StageTexture.OrbGlow => bake(renderer, makeOrbGlow()),
                    StageTexture.Eye => bake(renderer, makeEye()),
                    StageTexture.BigStar => bake(renderer, SoftStar.CreateBig(256, 0.6f, Color4.White)), // (to be tinted: Sanae's star behind her attacks)
                    StageTexture.BigStarGlow => bake(renderer, SoftStar.CreateGlow(256, 0.6f, Color4.White)),
                    >= StageTexture.RikaGun0 and <= StageTexture.RikaGun5 => BossCharacter.LoadResource(renderer, $"Textures.rika_minigun_{kind - StageTexture.RikaGun0}.png"),
                    StageTexture.RikaFrame => BossCharacter.LoadResource(renderer, "Textures.rika_frame.png"),
                    StageTexture.RikaGunHeat => BossCharacter.LoadResource(renderer, "Textures.rika_minigun_heat.png"),
                    >= StageTexture.RikaFlash0 and <= StageTexture.RikaFlash8 => BossCharacter.LoadResource(renderer, $"Textures.rika_flash_{kind - StageTexture.RikaFlash0}.png"),
                    StageTexture.RikaTechLens => BossCharacter.LoadResource(renderer, "Textures.rika_tech_core.png"),
                    StageTexture.RikaTechInner => BossCharacter.LoadResource(renderer, "Textures.rika_tech_middle.png"),
                    StageTexture.RikaTechOuter => BossCharacter.LoadResource(renderer, "Textures.rika_tech_outer.png"),
                    StageTexture.TriangleArrow => bake(renderer, makeTriangleArrow()),
                    StageTexture.Solid => bake(renderer, new Image<Rgba32>(8, 8, new Rgba32(255, 255, 255, 255))),
                    StageTexture.HorseHead => bake(renderer, makeHorseHead()),
                    StageTexture.MaskNeutral => bake(renderer, makeMask(0)),
                    StageTexture.MaskOni => bake(renderer, makeMask(1)),
                    StageTexture.MaskSad => bake(renderer, makeMask(2)),
                    StageTexture.MaskSmile => bake(renderer, makeMask(3)),
                    StageTexture.CatFace => bake(renderer, makeCatFace()),
                    StageTexture.WingRight => BossCharacter.LoadResource(renderer, "Textures.matenshi_wing_right.png"),
                    StageTexture.WingLeft => BossCharacter.LoadResource(renderer, "Textures.matenshi_wing_left.png"),
                    StageTexture.Boat => BossCharacter.LoadResource(renderer, "Textures.futo_boat.png"),
                    StageTexture.BearTrapOpen => bake(renderer, makeBearTrap(false)),
                    StageTexture.BearTrapClosed => bake(renderer, makeBearTrap(true)),
                    StageTexture.Prism => bake(renderer, makePrism()),
                    StageTexture.MagicCircle => bake(renderer, makeMagicCircle()),
                    StageTexture.Chevron => bake(renderer, makeChevron()),
                    StageTexture.SeijaArrow => bake(renderer, makeSeijaArrow()),
                    StageTexture.Anchor => BossCharacter.LoadResource(renderer, "Textures.murasa_anchor.png"), StageTexture.Butterfly => BossCharacter.LoadResource(renderer, "Textures.larva_butterfly.png"),
                    StageTexture.Fumo => BossCharacter.LoadResource(renderer, "Textures.alice_fumo.png"),
                    StageTexture.RumiaFumo => BossCharacter.LoadResource(renderer, "Textures.rumia_fumo.png"),
                    StageTexture.KogasaUmbrella => BossCharacter.LoadResource(renderer, "Textures.kogasa_umbrella.png"),
                    StageTexture.MomoyoStone => BossCharacter.LoadResource(renderer, "Textures.momoyo_stone.png"),
                    StageTexture.CentipedePlate => bake(renderer, makeCentipedePlate(false)),
                    StageTexture.CentipedeHead => bake(renderer, makeCentipedePlate(true)),
                    StageTexture.CentipedeLeg => bake(renderer, makeCentipedeLeg()),
                    StageTexture.OrangeSlice => bake(renderer, makeOrangeSlice()),
                    StageTexture.PhotoFrame => bake(renderer, makePhotoFrame(false)),
                    StageTexture.PhotoGlass => bake(renderer, makePhotoFrame(true)),
                    StageTexture.BossCircleWhite => whitened(renderer, "Textures.magic_circle.png"),
                    StageTexture.LitArc0 => bake(renderer, makeLitArc(1f - (0 + 0.5f) / LIT_ARCS)),
                    StageTexture.LitArc1 => bake(renderer, makeLitArc(1f - (1 + 0.5f) / LIT_ARCS)),
                    StageTexture.LitArc2 => bake(renderer, makeLitArc(1f - (2 + 0.5f) / LIT_ARCS)),
                    StageTexture.LitArc3 => bake(renderer, makeLitArc(1f - (3 + 0.5f) / LIT_ARCS)),
                    StageTexture.LitArc4 => bake(renderer, makeLitArc(1f - (4 + 0.5f) / LIT_ARCS)),
                    StageTexture.LitArc5 => bake(renderer, makeLitArc(1f - (5 + 0.5f) / LIT_ARCS)),
                    StageTexture.LitArc6 => bake(renderer, makeLitArc(1f - (6 + 0.5f) / LIT_ARCS)),
                    StageTexture.LitArc7 => bake(renderer, makeLitArc(1f - (7 + 0.5f) / LIT_ARCS)),
                    StageTexture.EarthPiece0 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_0.webp"),
                    StageTexture.EarthPiece1 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_1.webp"),
                    StageTexture.EarthPiece2 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_2.webp"),
                    StageTexture.EarthPiece3 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_3.webp"),
                    StageTexture.EarthPiece4 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_4.webp"),
                    StageTexture.EarthPiece5 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_5.webp"),
                    StageTexture.EarthPiece6 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_6.webp"),
                    StageTexture.EarthPiece7 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_7.webp"),
                    StageTexture.EarthPiece8 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_8.webp"),
                    StageTexture.EarthPiece9 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_9.webp"),
                    StageTexture.EarthPiece10 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_10.webp"),
                    StageTexture.EarthPiece11 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_11.webp"),
                    StageTexture.EarthPiece12 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_12.webp"),
                    StageTexture.EarthPiece13 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_13.webp"),
                    StageTexture.EarthPiece14 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_14.webp"),
                    StageTexture.EarthPiece15 => BossCharacter.LoadResource(renderer, "Textures.earth_piece_15.webp"),
                    StageTexture.ByakurenStar => bake(renderer, SoftStar.CreateBig(256, 0.6f, byakurenColour(1, 0.45f))), // (her purple, lighter)
                    StageTexture.ByakurenStarGlow => bake(renderer, SoftStar.CreateGlow(256, 0.6f, byakurenColour(2, 0f))), // (her peach)
                    >= StageTexture.Bat0 and <= StageTexture.Bat7 => bake(renderer, makeBat(kind - StageTexture.Bat0)),
                    >= StageTexture.WingRightPiece0 and <= StageTexture.WingRightPiece20 => wingPiece(renderer, false, kind - StageTexture.WingRightPiece0),
                    >= StageTexture.WingLeftPiece0 and <= StageTexture.WingLeftPiece20 => wingPiece(renderer, true, kind - StageTexture.WingLeftPiece0),
                    >= StageTexture.ShinkiWingRight0 and <= StageTexture.ShinkiWingRight7 => bake(renderer, shinkiWingStrip(false, kind - StageTexture.ShinkiWingRight0)),
                    >= StageTexture.ShinkiWingLeft0 and <= StageTexture.ShinkiWingLeft7 => bake(renderer, shinkiWingStrip(true, kind - StageTexture.ShinkiWingLeft0)),
                    >= StageTexture.SekibankiHead0 and <= StageTexture.SekibankiHead11 => BossCharacter.LoadResource(renderer, $"Textures.sekibanki_head_{kind - StageTexture.SekibankiHead0}.png"),
                    StageTexture.RikakoEarth => BossCharacter.LoadResource(renderer, "Textures.rikako_earth.jpg"),
                    StageTexture.RikakoSatellite => BossCharacter.LoadResource(renderer, "Textures.rikako_satellite.png"),
                    StageTexture.RikakoSatBody => BossCharacter.LoadResource(renderer, "Textures.rikako_sat_body.png"),
                    StageTexture.RikakoSatRadar => BossCharacter.LoadResource(renderer, "Textures.rikako_sat_radar.png"),
                    StageTexture.RikakoSatPanel0 => BossCharacter.LoadResource(renderer, "Textures.rikako_sat_panel0.png"),
                    StageTexture.RikakoSatPanel1 => BossCharacter.LoadResource(renderer, "Textures.rikako_sat_panel1.png"),
                    >= StageTexture.RikakoRock0 and <= StageTexture.RikakoRock13 => BossCharacter.LoadResource(renderer, $"Textures.rikako_rock_{kind - StageTexture.RikakoRock0}.png"),
                    StageTexture.CurseGlyph => BossCharacter.LoadResource(renderer, "Textures.noroiko_curse.png"),
                    StageTexture.YuugenSwirl => BossCharacter.LoadResource(renderer, "Textures.yuugen_swirl.png"),
                    _ => null,
                };
            }
        }

        // The rings of ripples keep their width (in pixels) however big they get: a family of ring pictures, each a smooth bump whose width is a different share of
        // the radius (every one a step of ring_ratio thinner than the one before); a ring is drawn with the two that its width falls between, faded into each other.
        private const int ring_levels = 10;
        private const float ring_widest = 0.9f;
        private const float ring_ratio = 1.5f;
        private Texture[]? ringFamily;

        private Texture bakeRings(IRenderer renderer)
        {
            ringFamily = new Texture[ring_levels];

            for (int i = 0; i < ring_levels; i++)
                ringFamily[i] = bake(renderer, makeRing(ring_widest / MathF.Pow(ring_ratio, i)));

            return ringFamily[ring_levels / 2];
        }

        /// <summary>
        /// A solid ring (Raiko's ripples): its outer edge at <paramref name="radius"/>, <paramref name="thickness"/> pixels thick however big it is, with a sharp edge. Drawn as an arc by the framework, so it
        /// is exact at every size (no picture that has to be stretched, and nothing fading between two of them).
        /// </summary>
        public void AddSolidRing(Vector2 centre, float radius, float thickness, float alpha, Color4 colour, bool additive = true)
        {
            if (arcs == null || arcUsed >= arcs.Length || radius < 1f || alpha <= 0.002f)
                return;

            var arc = arcs[arcUsed++];
            arc.Position = centre;
            arc.Size = new Vector2(2f * radius);
            arc.InnerRadius = Math.Clamp(thickness / radius, 0.001f, 1f);
            arc.Alpha = Math.Min(alpha, 1f);
            arc.Colour = colour;
            arc.Blending = additive ? BlendingParameters.Additive : BlendingParameters.Mixture; // (not added: a dark ring - Merlin's black outlines - shows)
            arc.Progress = 1;
            arc.Rotation = 0f;
        }

        /// <summary>
        /// A part of a solid ring (see <see cref="AddSolidRing"/>): from <paramref name="from"/> (radians, 0 along +x, growing the way the screen turns clockwise) round over <paramref name="sweep"/> radians
        /// (Merlin's rings, green where they go over a safe place: 2026-11-21).
        /// </summary>
        public void AddArc(Vector2 centre, float radius, float thickness, float from, float sweep, float alpha, Color4 colour, bool additive = false)
        {
            if (arcs == null || arcUsed >= arcs.Length || radius < 1f || alpha <= 0.002f || sweep <= 1e-4f)
                return;

            var arc = arcs[arcUsed++];
            arc.Position = centre;
            arc.Size = new Vector2(2f * radius);
            arc.InnerRadius = Math.Clamp(thickness / radius, 0.001f, 1f);
            arc.Alpha = Math.Min(alpha, 1f);
            arc.Colour = colour;
            arc.Blending = additive ? BlendingParameters.Additive : BlendingParameters.Mixture;
            arc.Progress = Math.Min(sweep / MathF.Tau, 1f);
            arc.Rotation = from * 180f / MathF.PI + 90f; // (an arc is filled clockwise from its top)
        }

        /// <summary>A solid ring whose edges are softened over <paramref name="soft"/> pixels on each side: three solid rings over each other, each wider than the last, a third as bright (they add up: full in the middle).</summary>
        public void AddSoftRing(Vector2 centre, float radius, float thickness, float soft, float alpha, Color4 colour)
        {
            for (int i = 0; i < 3; i++)
            {
                float wider = soft * i / 2f;
                AddSolidRing(centre, radius + wider, thickness + 2f * wider, alpha / 3f, colour);
            }
        }

        /// <summary>A ring whose outer edge is at <paramref name="radius"/> and whose bright band is <paramref name="halfWidth"/> either side of its middle, a smooth bump however big it is.</summary>
        public void AddRing(Vector2 centre, float radius, float halfWidth, float alpha, Color4 colour)
        {
            if (ringFamily == null || radius < 1f)
                return;

            float fraction = Math.Clamp(halfWidth / radius, ring_widest / MathF.Pow(ring_ratio, ring_levels - 1), ring_widest);
            float level = MathF.Log(ring_widest / fraction) / MathF.Log(ring_ratio);
            int low = Math.Clamp((int)MathF.Floor(level), 0, ring_levels - 1);
            int high = Math.Min(low + 1, ring_levels - 1);
            float share = low == high ? 0f : level - low;
            var size = new Vector2(2f * radius);

            addSprite(ringFamily[low], centre, size, alpha * (1f - share), colour);

            if (share > 0.01f)
                addSprite(ringFamily[high], centre, size, alpha * share, colour);
        }

        /// <summary>
        /// A ring as <see cref="AddRing"/>, squashed across to <paramref name="flat"/> of its width and turned <paramref name="degrees"/>: an ellipse <paramref name="radius"/> along its long axis (Takane's orbits,
        /// 2026-11-28; the band is as thin as it is along it, thinner across).
        /// </summary>
        public void AddEllipse(Vector2 centre, float radius, float flat, float degrees, float halfWidth, float alpha, Color4 colour)
        {
            if (ringFamily == null || radius < 1f)
                return;

            int before = used;
            AddRing(centre, radius, halfWidth, alpha, colour);

            for (int i = before; i < used; i++)
            {
                pool[i].Size = new Vector2(2f * radius, 2f * radius * Math.Clamp(flat, 0.01f, 1f));
                pool[i].Rotation = degrees;
            }
        }

        private void addSprite(Texture? texture, Vector2 position, Vector2 size, float alpha, Color4 colour)
        {
            if (alpha <= 0.002f)
                return;

            if (used >= pool.Length)
            {
                if (!Grows)
                    return;

                grow();
            }

            var sprite = pool[used++];
            sprite.Texture = texture;
            sprite.Position = position;
            sprite.Size = size;
            sprite.Rotation = 0f;
            sprite.Alpha = Math.Min(alpha, 1f);
            sprite.Colour = colour;
            sprite.Blending = BlendingParameters.Additive;
        }

        /// <summary>A puff of cloud (white, to be tinted): like the glow, but its edge is half as wide. The bullet renderer draws these itself (Tojiko's clouds go between the beams and the bullets).</summary>
        public static Texture BakeCloud(IRenderer renderer) => bake(renderer, makeCloud());

        /// <summary>
        /// The lava inside Suika's cracks (2026-11-22, after the user's picture of cracked lava): dark, cooling rock broken into plates by a network of glowing cracks - wide bright ones between big plates, fine
        /// dim ones inside them - with a red haze round them. It repeats both ways without a seam (the plates go round; along its height too since 2026-11-25, when it was laid flat over the ground).
        /// </summary>
        public static Texture BakeLava(IRenderer renderer) => bake(renderer, lava_picture.Value.Clone());

        private static readonly Lazy<Image<Rgba32>> lava_picture = new Lazy<Image<Rgba32>>(makeLava);

        private static Image<Rgba32> makeLava()
        {
            const int width = 512, height = 256;
            var image = new Image<Rgba32>(width, height);

            // (a feature point in every square of a grid that goes round both ways, at a place of its own; the cracks lie where two points are about as near)
            static (float Edge, float Near) cells(float x, float y, int columns, int rows, int seed)
            {
                float cell = 1f / columns, cellY = 1f / rows;
                int cx = (int)MathF.Floor(x / cell), cy = (int)MathF.Floor(y / cellY);
                float first = float.MaxValue, second = float.MaxValue;

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int gx = cx + dx, gy = cy + dy;
                        int wrapped = ((gx % columns) + columns) % columns, wrappedY = ((gy % rows) + rows) % rows;
                        float px = (gx + 0.15f + 0.7f * hash(wrapped, wrappedY, seed)) * cell;
                        float py = (gy + 0.15f + 0.7f * hash(wrapped, wrappedY, seed + 1)) * cellY;
                        float ddx = (x - px) * columns, ddy = (y - py) * rows;
                        float d = MathF.Sqrt(ddx * ddx + ddy * ddy);

                        if (d < first)
                        {
                            second = first;
                            first = d;
                        }
                        else if (d < second)
                            second = d;
                    }
                }

                return (second - first, first);
            }

            static float hash(int a, int b, int seed)
            {
                unchecked
                {
                    uint h = (uint)(a * 374761393 + b * 668265263 + seed * 2147483647);
                    h = (h ^ (h >> 13)) * 1274126177u;
                    return ((h ^ (h >> 16)) & 0xffffff) / (float)0x1000000;
                }
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width, v = (y + 0.5f) / height;

                    // (big plates, and fine cracks inside them; the line wobbles a little so it is not ruled)
                    float wobble = 0.012f * MathF.Sin(MathF.Tau * (v * 3f + u * 2f)) + 0.008f * MathF.Sin(MathF.Tau * (u * 7f - v * 5f));
                    var (bigEdge, _) = cells(u + wobble, v, 8, 4, 11);
                    var (fineEdge, _) = cells(u - wobble, v + wobble, 22, 11, 29);

                    float crack = 1f - smooth(bigEdge / 0.075f);
                    float core = 1f - smooth(bigEdge / 0.025f);
                    float fine = (1f - smooth(fineEdge / 0.05f)) * 0.55f;
                    float haze = MathF.Exp(-bigEdge / 0.22f) * 0.55f;
                    float grain = 0.85f + 0.3f * hash(x / 4, y / 4, 47); // (in squares of four: 128 across, so it goes round too)

                    // (rock: almost black with a red-brown cast; hazed red near the cracks; the cracks orange, yellow-white in their middles)
                    var rock = new Vector3(0.11f, 0.035f, 0.025f) * grain;
                    var hazed = Vector3.Lerp(rock, new Vector3(0.55f, 0.09f, 0.02f), haze);
                    var lit = Vector3.Lerp(hazed, new Vector3(1f, 0.45f, 0.05f), Math.Max(crack, fine));
                    var colour = Vector3.Lerp(lit, new Vector3(1f, 0.88f, 0.45f), core);

                    image[x, y] = new Rgba32((byte)Math.Clamp((int)(colour.X * 255f), 0, 255), (byte)Math.Clamp((int)(colour.Y * 255f), 0, 255), (byte)Math.Clamp((int)(colour.Z * 255f), 0, 255), 255);
                }
            }

            return image;

            static float smooth(float t)
            {
                float c = Math.Clamp(t, 0f, 1f);
                return c * c * (3f - 2f * c);
            }
        }

        /// <summary>
        /// The top slice of Orange's orange (2026-11-25): the user's picture, the fruit found by what is neither see-through nor white, its middle and its radius by the box round it; everything outside the
        /// slice - the 36 degrees round straight up - and outside the rind see-through, with a soft edge a pixel wide, so that ten of them turned round the middle are the whole orange without a seam.
        /// </summary>
        private static Image<Rgba32> makeOrangeSlice()
        {
            const int size = 512;
            var image = new Image<Rgba32>(size, size);

            using var stream = typeof(StageLayer).Assembly.GetManifestResourceStream("osu.Game.Rulesets.Danmakusu.Resources.Textures.orange.png");

            if (stream == null)
                return image;

            using var source = SixLabors.ImageSharp.Image.Load<Rgba32>(stream);
            int minX = source.Width, minY = source.Height, maxX = -1, maxY = -1;

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    var p = source[x, y];

                    if (p.A < 128 || (p.R > 235 && p.G > 235 && p.B > 235))
                        continue;

                    minX = Math.Min(minX, x);
                    minY = Math.Min(minY, y);
                    maxX = Math.Max(maxX, x);
                    maxY = Math.Max(maxY, y);
                }
            }

            if (maxX < minX)
                return image;

            float cx = (minX + maxX + 1) * 0.5f, cy = (minY + maxY + 1) * 0.5f;
            float radius = Math.Max(maxX - minX + 1, maxY - minY + 1) * 0.5f;
            float half = MathF.PI / DanmakusuBalance.ORANGE_SLICES; // (half a slice)
            float perPixel = radius / (size * 0.5f); // (source pixels to one of ours)

            Rgba32 sample(float x, float y)
            {
                int x0 = Math.Clamp((int)MathF.Floor(x), 0, source.Width - 1), y0 = Math.Clamp((int)MathF.Floor(y), 0, source.Height - 1);
                int x1 = Math.Min(x0 + 1, source.Width - 1), y1 = Math.Min(y0 + 1, source.Height - 1);
                float fx = Math.Clamp(x - x0, 0f, 1f), fy = Math.Clamp(y - y0, 0f, 1f);
                var a = source[x0, y0].ToVector4();
                var b = source[x1, y0].ToVector4();
                var c = source[x0, y1].ToVector4();
                var d = source[x1, y1].ToVector4();
                var v = (a * (1 - fx) + b * fx) * (1 - fy) + (c * (1 - fx) + d * fx) * fy;
                return new Rgba32(v);
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size * 0.5f) * perPixel, dy = (y + 0.5f - size * 0.5f) * perPixel;
                    float distance = MathF.Sqrt(dx * dx + dy * dy);

                    // (inside the rind, and within the slice round straight up: how far inside its edges, in our pixels)
                    float rim = (radius - distance) / perPixel;
                    float angle = MathF.Atan2(dy, dx) + MathF.PI / 2f;

                    while (angle > MathF.PI)
                        angle -= MathF.Tau;

                    while (angle < -MathF.PI)
                        angle += MathF.Tau;

                    float side = (half - MathF.Abs(angle)) * distance / perPixel;
                    // (a pixel past its cut edges: two slices side by side cover their seam wholly, the same pale pith drawn twice)
                    float cover = Math.Clamp(rim + 0.5f, 0f, 1f) * (distance < perPixel ? 1f : Math.Clamp(side + 1.5f, 0f, 1f));

                    if (cover <= 0f)
                        continue;

                    var p = sample(cx + dx, cy + dy);

                    // (the pale pith between two slices, half of it along each edge of this one, from a little core in the middle out to the pale ring under the rind: the picture's own lines are not
                    // where ten even slices cut it)
                    float share = distance / radius;
                    float pith = Math.Clamp(orange_pith_half / perPixel * radius - side + 0.5f, 0f, 1f) * (1f - Math.Clamp((share - orange_pith_out) / 0.02f, 0f, 1f));
                    pith = Math.Max(pith, Math.Clamp((orange_core - share) / 0.01f, 0f, 1f));

                    if (pith > 0f)
                        p = new Rgba32((byte)(p.R + (orange_pith.R - p.R) * pith), (byte)(p.G + (orange_pith.G - p.G) * pith), (byte)(p.B + (orange_pith.B - p.B) * pith), p.A);

                    image[x, y] = new Rgba32(p.R, p.G, p.B, (byte)Math.Clamp((int)(p.A * cover + 0.5f), 0, 255));
                }
            }

            return image;
        }

        // (Orange's slices: the pith, how wide half its line is and how far out it goes - to the pale ring under the rind - as shares of the radius, and the core in the middle)
        private static readonly Rgba32 orange_pith = new Rgba32(238, 252, 192);
        private const float orange_pith_half = 0.018f;
        private const float orange_pith_out = 0.86f;
        private const float orange_core = 0.07f;

        /// <summary>The soft light of <see cref="StageTexture.Glow"/>, for the flashes in the clouds.</summary>
        public static Texture BakeGlow(IRenderer renderer) => bake(renderer, makeGlow());

        private static Texture bake(IRenderer renderer, Image<Rgba32> image)
        {
            var texture = renderer.CreateTexture(image.Width, image.Height);
            texture.SetData(new TextureUpload(image));
            return texture;
        }

        /// <summary>A picture of the resources made all white, keeping how see-through it is everywhere (null if it is not there).</summary>
        private static Texture? whitened(IRenderer renderer, string path)
        {
            try
            {
                using var stream = typeof(StageLayer).Assembly.GetManifestResourceStream($"osu.Game.Rulesets.Danmakusu.Resources.{path}");

                if (stream == null)
                    return null;

                var image = SixLabors.ImageSharp.Image.Load<Rgba32>(stream);

                for (int y = 0; y < image.Height; y++)
                {
                    for (int x = 0; x < image.Width; x++)
                        image[x, y] = new Rgba32(255, 255, 255, image[x, y].A);
                }

                return bake(renderer, image);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>A smooth bump (no hard edge on either side) with its outer end at the picture's edge and half <paramref name="fraction"/> of the radius either side of its middle.</summary>
        private static Image<Rgba32> makeRing(float fraction)
        {
            const int size = 512;
            float middle = 1f - fraction;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size / 2f) / (size / 2f);
                    float dy = (y + 0.5f - size / 2f) / (size / 2f);
                    float rho = MathF.Sqrt(dx * dx + dy * dy);
                    float t = Math.Clamp(MathF.Abs(rho - middle) / fraction, 0f, 1f);
                    float a = 1f - t * t * (3f - 2f * t);
                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        /// <summary>Colour <paramref name="index"/> of Byakuren's signature, <paramref name="lighter"/> of the way to white.</summary>
        private static Color4 byakurenColour(int index, float lighter)
        {
            Color4[]? colours = null;

            foreach (var boss in Bosses.BossRoster.All)
            {
                if (boss.Id == "byakuren_hijiri")
                    colours = boss.Colours;
            }

            Color4 colour = colours != null && colours.Length > 0 ? colours[Math.Min(index, colours.Length - 1)] : new Color4(0.6f, 0.45f, 0.75f, 1f);
            return BossHud.Interpolate(colour, Color4.White, lighter);
        }

        /// <summary>How much of a line of half width <paramref name="halfWidth"/> covers a pixel <paramref name="distance"/> from its middle (soft over <paramref name="aa"/>).</summary>
        private static float line(float distance, float halfWidth, float aa) => Math.Clamp(1f - (distance - halfWidth) / aa, 0f, 1f);

        private static float segmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float u = Math.Clamp(Vector2.Dot(p - a, ab) / Math.Max(ab.LengthSquared, 1e-9f), 0f, 1f);
            return (p - (a + ab * u)).Length;
        }

        /// <summary>
        /// A magic circle (white, to be tinted): a thick outer ring at the edge, a thin ring just inside it, a band of rune marks (bars, diamonds and dashes in turn) between them, a thin
        /// inner ring and an eight-pointed star (two squares) inside that, fainter, so the middle (where the player is) stays clear to see.
        /// </summary>
        private static Image<Rgba32> makeMagicCircle()
        {
            const int size = 1024;
            const int runes = 48;
            float aa = 2.5f / size;
            var image = new Image<Rgba32>(size, size);
            var star = new Vector2[8];

            for (int i = 0; i < 8; i++)
                star[i] = new Vector2(MathF.Cos(i * MathF.PI / 4f - MathF.PI / 2f), MathF.Sin(i * MathF.PI / 4f - MathF.PI / 2f)) * 0.78f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f - size / 2f) / (size / 2f), (y + 0.5f - size / 2f) / (size / 2f));
                    float rho = p.Length;

                    if (rho > 1.01f)
                    {
                        image[x, y] = new Rgba32(255, 255, 255, 0);
                        continue;
                    }

                    float a = 0f;

                    // the rings: thick at the edge, thin inside it, thin round the star
                    a = Math.Max(a, line(MathF.Abs(rho - 0.975f), 0.012f, aa));
                    a = Math.Max(a, line(MathF.Abs(rho - 0.895f), 0.004f, aa));
                    a = Math.Max(a, 0.8f * line(MathF.Abs(rho - 0.80f), 0.003f, aa));

                    // the runes, in the band between the outer rings
                    if (rho > 0.88f && rho < 0.99f)
                    {
                        float angle = MathF.Atan2(p.Y, p.X);
                        float step = MathF.Tau / runes;
                        int k = (int)MathF.Round(angle / step);
                        float across = (angle - k * step) * rho;
                        float along = rho - 0.935f;
                        int kind = ((k % 3) + 3) % 3;

                        float rune = kind switch
                        {
                            0 => Math.Min(line(MathF.Abs(across), 0.004f, aa), line(MathF.Abs(along), 0.022f, aa)), // (a bar across the band)
                            1 => line(MathF.Abs(across) / 0.014f + MathF.Abs(along) / 0.024f, 1f, aa * 60f), // (a diamond)
                            _ => Math.Max(Math.Min(line(MathF.Abs(along), 0.004f, aa), line(MathF.Abs(across), 0.014f, aa)), line(new Vector2(across, along - 0.016f).Length, 0.005f, aa)), // (a dash with a dot)
                        };

                        a = Math.Max(a, rune);
                    }

                    // the eight-pointed star: two squares, fainter
                    if (rho < 0.82f)
                    {
                        float d = float.MaxValue;

                        for (int i = 0; i < 8; i++)
                            d = Math.Min(d, segmentDistance(p, star[i], star[(i + 2) % 8]));

                        a = Math.Max(a, 0.55f * line(d, 0.003f, aa));
                    }

                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        // ---- Rikako's pictures (2026-11-26) ----

        /// <summary>Which way the satellite's dish faces in its picture (degrees, the screen's way: 0 to the right, 90 down): square to its solar panels, down to the left.</summary>
        public const float SATELLITE_FORWARD_DEGREES = 126f;

        /// <summary>How big the satellite's picture is for how far its body and panels reach (its longer side over its height).</summary>
        public const float SATELLITE_ASPECT = 371f / 496f;

        /// <summary>The satellite's picture's width, px (its parts are measured in its pixels).</summary>
        public const float SATELLITE_PICTURE_WIDTH = 496f;

        /// <summary>
        /// The satellite's parts (round 609; Tools/Bake `satparts rikako_satellite.png ... 250 183 310 230 -55 50 215 235.5 45.5 38`), in the picture's pixels: the middle of the part's box from the
        /// picture's middle, the box's size (with a pad of 2), and the line it lies along - its angle in the picture (degrees) and how far it reaches along it and across (half length, half width) round
        /// the box's middle: what hurts.
        /// </summary>
        public static readonly (StageTexture Texture, Vector2 Offset, Vector2 Size, float LineDegrees, float HalfLength, float HalfWidth)[] SATELLITE_PARTS =
        {
            (StageTexture.RikakoSatBody, new Vector2(-13f, 16f), new Vector2(133f, 140f), 11.3f, 55.0f, 47.2f),
            (StageTexture.RikakoSatRadar, new Vector2(-32f, 48f), new Vector2(93f, 76f), 20.1f, 41.2f, 27.3f),
            (StageTexture.RikakoSatPanel0, new Vector2(-144f, -102f), new Vector2(203f, 160f), 34.9f, 104.4f, 28.6f),
            (StageTexture.RikakoSatPanel1, new Vector2(140f, 103f), new Vector2(209f, 156f), 34.0f, 105.7f, 26.8f),
        };

        /// <summary>The asteroids' pictures, px (256 on the longer side; how far each one's hit circle reaches is <see cref="Bullets.Asteroids.HIT_SHARES"/>).</summary>
        public static readonly Vector2[] ROCK_SIZES =
        {
            new Vector2(246, 256), new Vector2(256, 246), new Vector2(256, 208), new Vector2(251, 256), new Vector2(256, 254), new Vector2(256, 235), new Vector2(256, 217),
            new Vector2(256, 256), new Vector2(256, 250), new Vector2(256, 237), new Vector2(256, 225), new Vector2(219, 256), new Vector2(241, 256), new Vector2(239, 256),
        };

        // ---- Shinki's wings (2026-11-22: the user's picture of her old sprite - long white wings, pink towards their scalloped lower edge, three on each side, rubbery: they bend, they have no joints) ----

        /// <summary>How many strips a wing of Shinki's is cut into, and how much (of the wing's length) each reaches into its neighbours.</summary>
        public const int SHINKI_WING_STRIPS = 8;

        public const float SHINKI_WING_OVERLAP = 0.012f;

        /// <summary>The wing picture: this tall for its length; its root (where it grows out of her) this far along and this far down, in shares of the picture.</summary>
        public const float SHINKI_WING_ASPECT = 240f / 512f;

        public const float SHINKI_WING_ROOT_U = 0.03f;
        public const float SHINKI_WING_ROOT_V = 0.55f;

        /// <summary>Where strip <paramref name="k"/> of a wing begins and ends, in shares of the picture's length from its root end.</summary>
        public static (float From, float To) ShinkiWingStrip(int k)
            => (Math.Max(0f, k / (float)SHINKI_WING_STRIPS - SHINKI_WING_OVERLAP), Math.Min(1f, (k + 1) / (float)SHINKI_WING_STRIPS + SHINKI_WING_OVERLAP));

        private static readonly Lazy<Image<Rgba32>> shinki_wing = new Lazy<Image<Rgba32>>(makeShinkiWing);

        /// <summary>The top edge of the wing at <paramref name="u"/> (shares of the picture): it rises towards the tip, which curls up.</summary>
        private static float shinkiTop(float u) => 0.31f - 0.23f * MathF.Pow(u, 1.3f) - 0.05f * MathF.Sin(MathF.PI * Math.Clamp(u, 0f, 1f));

        /// <summary>The cusps of its lower edge, from the root out (the last is the tip).</summary>
        private static readonly float[] shinki_cusps = { 0.03f, 0.24f, 0.46f, 0.66f, 0.84f, 0.985f };

        /// <summary>The line its lower edge hangs from, without the scallops.</summary>
        private static float shinkiHang(float u) => 0.9f + (0.1f - 0.9f) * MathF.Pow(Math.Clamp((u - 0.03f) / 0.955f, 0f, 1f), 1.35f);

        /// <summary>The lower edge at <paramref name="u"/>: between every two cusps it arcs up, a scallop.</summary>
        private static float shinkiBottom(float u)
        {
            for (int k = 1; k < shinki_cusps.Length; k++)
            {
                if (u > shinki_cusps[k])
                    continue;

                float w = (u - shinki_cusps[k - 1]) / (shinki_cusps[k] - shinki_cusps[k - 1]);
                return shinkiHang(u) - 0.17f * (1f - 0.55f * u) * MathF.Pow(MathF.Sin(Math.Clamp(w, 0f, 1f) * MathF.PI), 0.7f);
            }

            return shinkiHang(u);
        }

        /// <summary>
        /// A wing of Shinki's, the right one, its root on the left: long and tapering to a tip that curls up, its lower edge in scallops between pointed cusps; white, going pink towards the lower edge, a pink
        /// line from the root to every cusp (as the fingers of a bat's wing), a darker pink rim.
        /// </summary>
        private static Image<Rgba32> makeShinkiWing()
        {
            const int width = 512;
            int height = (int)MathF.Round(width * SHINKI_WING_ASPECT);
            var image = new Image<Rgba32>(width, height);
            var root = new Vector2(0.06f, SHINKI_WING_ROOT_V);
            float aa = 1.5f / height;
            var white = new Vector3(1f, 0.99f, 1f);
            var pink = new Vector3(0.97f, 0.78f, 0.88f);
            var rim = new Vector3(0.9f, 0.56f, 0.74f);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width, v = (y + 0.5f) / height;
                    float top = shinkiTop(u), bottom = shinkiBottom(u);

                    // (the root end is round)
                    bool outsideRoot = u < root.X && ((new Vector2(u, v) - root) * new Vector2(1f, SHINKI_WING_ASPECT)).Length > 0.085f;

                    if (u < 0.0f || u > shinki_cusps[^1] || v < top - aa || v > bottom + aa || bottom <= top || outsideRoot)
                    {
                        image[x, y] = new Rgba32(255, 255, 255, 0);
                        continue;
                    }

                    // (how far in from the edge, in shares of the picture's height: the rim, and the soft edge outside it)
                    float edge = Math.Min(v - top, bottom - v);
                    edge = Math.Min(edge, (shinki_cusps[^1] - u) * SHINKI_WING_ASPECT * 0.4f);
                    float alpha = Math.Clamp(edge / aa + 0.5f, 0f, 1f);
                    float across = (v - top) / (bottom - top);

                    Vector3 colour = Vector3.Lerp(white, pink, smooth((across - 0.55f) / 0.45f) * 0.9f);

                    // (the fingers: a pink line from the root to every cusp)
                    float finger = 0f;

                    for (int k = 1; k < shinki_cusps.Length; k++)
                    {
                        var cusp = new Vector2(shinki_cusps[k], shinkiHang(shinki_cusps[k]));
                        float d = segmentDistance(new Vector2(u, v * SHINKI_WING_ASPECT), new Vector2(root.X, root.Y * SHINKI_WING_ASPECT), new Vector2(cusp.X, cusp.Y * SHINKI_WING_ASPECT));
                        finger = Math.Max(finger, line(d, 0.002f, 0.003f) * Math.Clamp(u / Math.Max(cusp.X, 0.05f), 0f, 1f));
                    }

                    colour = Vector3.Lerp(colour, rim, finger * 0.35f);
                    colour = Vector3.Lerp(colour, rim, Math.Clamp(1f - (edge - 0.012f) / 0.012f, 0f, 1f) * 0.85f);

                    image[x, y] = new Rgba32((byte)Math.Clamp((int)(colour.X * 255f), 0, 255), (byte)Math.Clamp((int)(colour.Y * 255f), 0, 255), (byte)Math.Clamp((int)(colour.Z * 255f), 0, 255),
                        (byte)Math.Clamp((int)(alpha * 255f), 0, 255));
                }
            }

            return image;

            static float smooth(float x)
            {
                float t = Math.Clamp(x, 0f, 1f);
                return t * t * (3f - 2f * t);
            }
        }

        /// <summary>Strip <paramref name="k"/> of a wing of Shinki's (<see cref="ShinkiWingStrip"/>); the left wing's are mirrored, from its root out too.</summary>
        private static Image<Rgba32> shinkiWingStrip(bool left, int k)
        {
            var full = shinki_wing.Value;
            var (from, to) = ShinkiWingStrip(k);
            int x0 = (int)MathF.Floor(from * full.Width), x1 = Math.Max((int)MathF.Ceiling(to * full.Width), x0 + 1);
            var strip = new Image<Rgba32>(x1 - x0, full.Height);

            for (int y = 0; y < full.Height; y++)
            {
                for (int i = 0; i < x1 - x0; i++)
                    strip[i, y] = full[left ? x1 - 1 - i : x0 + i, y];
            }

            return strip;
        }

        /// <summary>
        /// Hatate's photo frame (2026-11-22, after the user's screenshot of her spell, made solid and sharp): a rectangle three wide to two tall, see-through grey, a light rim round it with a thin dark line outside
        /// that, and a white cross in its middle, as a viewfinder's. <paramref name="glass"/>: only the grey glass inside the rim (2026-11-24, shown as the picture is taken); otherwise all but the glass.
        /// </summary>
        private static Image<Rgba32> makePhotoFrame(bool glass)
        {
            const int width = 768, height = 512;
            const float rim = 7f, outline = 2.5f, crossArm = 46f, crossHalf = 3.5f;
            var image = new Image<Rgba32>(width, height);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float edge = Math.Min(Math.Min(px, width - px), Math.Min(py, height - py)); // (how far in from the outer edge)
                    float dx = MathF.Abs(px - width / 2f), dy = MathF.Abs(py - height / 2f);
                    bool cross = (dx <= crossArm && dy <= crossHalf) || (dy <= crossArm && dx <= crossHalf);

                    Rgba32 colour;
                    bool inside = edge >= outline + rim && !cross;

                    if (glass != inside)
                        colour = new Rgba32(0, 0, 0, 0); // (the other part)
                    else if (edge < outline)
                        colour = new Rgba32(40, 40, 46, 230); // (the thin dark line outside the rim)
                    else if (edge < outline + rim)
                        colour = new Rgba32(236, 236, 240, 240); // (the light rim)
                    else if (cross)
                        colour = new Rgba32(255, 255, 255, 235);
                    else
                    {
                        // (the glass: grey, a little lighter towards the rim)
                        float lift = Math.Clamp(1f - (edge - outline - rim) / 40f, 0f, 1f) * 18f;
                        byte grey = (byte)(150 + lift);
                        colour = new Rgba32(grey, grey, (byte)(grey + 4), 140);
                    }

                    image[x, y] = colour;
                }
            }

            return image;
        }

        /// <summary>A chevron pointing right (white, to be tinted), with soft edges.</summary>
        private static Image<Rgba32> makeChevron()
        {
            const int size = 128;
            var image = new Image<Rgba32>(size, size);
            Vector2 top = new Vector2(0.22f, 0.12f), tip = new Vector2(0.78f, 0.5f), bottom = new Vector2(0.22f, 0.88f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f) / size, (y + 0.5f) / size);
                    float d = Math.Min(segmentDistance(p, top, tip), segmentDistance(p, tip, bottom));
                    float a = line(d, 0.075f, 2f / size);
                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        /// <summary>
        /// The arrow on Seija's dress, pointing right: a triangular head (two fifths of its length, as wide as it is long) on a straight shaft two fifths as wide as the head, white inside (to be tinted) with a thin dark outline,
        /// soft at its edge.
        /// </summary>
        private static Image<Rgba32> makeSeijaArrow()
        {
            const int size = 256;
            const float shaft = 0.18f, head = 0.46f, back = 0.04f, neck = 0.56f, tip = 0.96f, rim = 0.011f;
            var image = new Image<Rgba32>(size, size);
            Vector2[] outline =
            {
                new Vector2(back, 0.5f - shaft), new Vector2(neck, 0.5f - shaft), new Vector2(neck, 0.5f - head), new Vector2(tip, 0.5f),
                new Vector2(neck, 0.5f + head), new Vector2(neck, 0.5f + shaft), new Vector2(back, 0.5f + shaft),
            };
            float aa = 1.5f / size;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f) / size, (y + 0.5f) / size);
                    float d = float.MaxValue;
                    bool inside = false;

                    for (int i = 0, j = outline.Length - 1; i < outline.Length; j = i++)
                    {
                        d = Math.Min(d, segmentDistance(p, outline[j], outline[i]));

                        if ((outline[i].Y > p.Y) != (outline[j].Y > p.Y) && p.X < outline[j].X + (outline[i].X - outline[j].X) * (p.Y - outline[j].Y) / (outline[i].Y - outline[j].Y))
                            inside = !inside;
                    }

                    // (the outline is dark, the inside white; outside, the edge fades over a pixel and a half)
                    float alpha = inside ? 1f : Math.Clamp(1f - d / aa, 0f, 1f);
                    float dark = inside ? Math.Clamp(1f - (d - rim) / aa, 0f, 1f) : 1f;
                    byte shade = (byte)Math.Clamp((int)((1f - 0.8f * dark) * 255f), 0, 255);

                    image[x, y] = new Rgba32(shade, shade, shade, (byte)Math.Clamp((int)(alpha * 255f), 0, 255));
                }
            }

            return image;
        }

        /// <summary>
        /// Murasa's anchor picture as a shape to touch (made once, from the picture): for every 4 x 4 pixels of it, how far (pixels of the picture) it is to the nearest place where the picture is not
        /// see-through (by the middle pixel of each 4 x 4). Empty when the picture is missing (nothing to touch then).
        /// </summary>
        private static readonly Lazy<(float[] Distance, int Columns, int Rows, int Width, int Height)> anchor_shape = new Lazy<(float[], int, int, int, int)>(makeAnchorShape);

        private const int anchor_cell = 4;

        /// <summary>Makes the shape of the anchor now (at load), so that the first anchor thrown does not make a frame wait.</summary>
        public static void PrepareAnchorShape() => _ = anchor_shape.Value;

        /// <summary>The size of the anchor picture in pixels (along it, across it).</summary>
        public static (int Width, int Height) AnchorPictureSize => (anchor_shape.Value.Width, anchor_shape.Value.Height);

        /// <summary>How far (pixels of the picture) the point (<paramref name="x"/> along the picture from its ring end, <paramref name="y"/> across it from its top) is from the anchor: 0 on it.</summary>
        public static float AnchorDistance(float x, float y)
        {
            var (distance, columns, rows, width, height) = anchor_shape.Value;

            if (columns == 0)
                return float.PositiveInfinity;

            // (outside the picture: as far as from the nearest point of the picture, and that point's distance on top)
            float cx = Math.Clamp(x, 0f, width - 1f), cy = Math.Clamp(y, 0f, height - 1f);
            float outside = MathF.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            int column = Math.Min((int)(cx / anchor_cell), columns - 1), row = Math.Min((int)(cy / anchor_cell), rows - 1);
            return outside + distance[row * columns + column];
        }

        /// <summary>
        /// For every pixel of the right wing's picture the piece it belongs to and, where another reaches into it (<see cref="WingRig.OverlapAt"/>), that one too (255: none); and the bounds of every piece (its
        /// pixels and their overlap), in pixels of the right wing. Made once, from the picture's solid part.
        /// </summary>
        private static readonly Lazy<(byte[] First, byte[] Second, int Width, int Height, (int X0, int Y0, int X1, int Y1)[] Bounds)> wing_pieces = new Lazy<(byte[], byte[], int, int, (int, int, int, int)[])>(() =>
        {
            int pieces = WingRig.Pieces;
            var bounds = new (int X0, int Y0, int X1, int Y1)[pieces];

            for (int i = 0; i < pieces; i++)
                bounds[i] = (int.MaxValue, int.MaxValue, int.MinValue, int.MinValue);

            try
            {
                using var stream = typeof(StageLayer).Assembly.GetManifestResourceStream("osu.Game.Rulesets.Danmakusu.Resources.Textures.matenshi_wing_right.png");

                if (stream == null)
                    return (Array.Empty<byte>(), Array.Empty<byte>(), 0, 0, bounds);

                using var image = SixLabors.ImageSharp.Image.Load<Rgba32>(stream);
                int width = image.Width, height = image.Height;
                var first = new byte[width * height];
                var second = new byte[width * height];

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int index = y * width + x;
                        first[index] = second[index] = 255;

                        if (image[x, y].A == 0)
                            continue;

                        // (every piece scored once: the nearest, and the next nearest if it reaches in)
                        var p = new Vector2(x + 0.5f, y + 0.5f);
                        int nearest = 0, next = -1;
                        float best = float.MaxValue, nextScore = float.MaxValue;

                        for (int i = 0; i < pieces; i++)
                        {
                            float score = WingRig.Score(i, p);

                            if (score < best)
                            {
                                next = nearest;
                                nextScore = best;
                                nearest = i;
                                best = score;
                            }
                            else if (score < nextScore)
                            {
                                next = i;
                                nextScore = score;
                            }
                        }

                        int other = next >= 0 && next != nearest && nextScore <= best + WingRig.OverlapAt(p, nearest) ? next : 255;

                        first[index] = (byte)nearest;
                        second[index] = (byte)other;

                        foreach (int i in new[] { nearest, other })
                        {
                            if (i == 255)
                                continue;

                            var b = bounds[i];
                            bounds[i] = (Math.Min(b.X0, x), Math.Min(b.Y0, y), Math.Max(b.X1, x + 1), Math.Max(b.Y1, y + 1));
                        }
                    }
                }

                return (first, second, width, height, bounds);
            }
            catch
            {
                return (Array.Empty<byte>(), Array.Empty<byte>(), 0, 0, bounds);
            }
        });

        /// <summary>(Matenshi's wings) Where piece <paramref name="piece"/> of the right wing lies in its picture (pixels): what its texture covers. Empty (0 wide) when it has no pixels.</summary>
        public static (int X0, int Y0, int X1, int Y1) WingPieceBounds(int piece)
        {
            var b = wing_pieces.Value.Bounds[piece];
            return b.X1 > b.X0 ? b : (0, 0, 0, 0);
        }

        /// <summary>A piece of a wing (<paramref name="left"/>: the left wing, the mirror image): the part of the picture that is it, see-through elsewhere, cut to its bounds (mirrored for the left wing).</summary>
        private static Texture? wingPiece(IRenderer renderer, bool left, int piece)
        {
            try
            {
                var map = wing_pieces.Value;
                var (x0, y0, x1, y1) = WingPieceBounds(piece);

                if (map.Width == 0 || x1 <= x0)
                    return null;

                using var stream = typeof(StageLayer).Assembly.GetManifestResourceStream($"osu.Game.Rulesets.Danmakusu.Resources.Textures.matenshi_wing_{(left ? "left" : "right")}.png");

                if (stream == null)
                    return null;

                using var image = SixLabors.ImageSharp.Image.Load<Rgba32>(stream);
                int width = x1 - x0, height = y1 - y0;
                var cut = new Image<Rgba32>(width, height);

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        // (in the right wing's pixels; the left wing's picture is the mirror image, and so is its piece)
                        int rx = x0 + x, ry = y0 + y;
                        int index = ry * map.Width + rx;

                        if (map.First[index] != piece && map.Second[index] != piece)
                            continue;

                        cut[left ? width - 1 - x : x, y] = image[left ? map.Width - 1 - rx : rx, ry];
                    }
                }

                return bake(renderer, cut);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Matenshi's right wing picture as a shape to touch, as the anchor's (the left wing is its mirror image).</summary>
        private static readonly Lazy<(float[] Distance, int Columns, int Rows, int Width, int Height)> wing_shape = new Lazy<(float[], int, int, int, int)>(() => makePictureShape("matenshi_wing_right.png"));

        /// <summary>Makes the shape of the wing now (at load), so that her section does not make a frame wait.</summary>
        public static void PrepareWingShape() => _ = wing_shape.Value;

        /// <summary>Works out which bone or feather every pixel of the wing belongs to now (at load), so that her section does not make a frame wait.</summary>
        public static void PrepareWingPieces() => _ = wing_pieces.Value;

        /// <summary>The size of the wing picture in pixels.</summary>
        public static (int Width, int Height) WingPictureSize => (wing_shape.Value.Width, wing_shape.Value.Height);

        /// <summary>How far (pixels of the picture) the point (from the picture's top left) is from the right wing: 0 on it.</summary>
        public static float WingDistance(float x, float y) => pictureDistance(wing_shape.Value, x, y);

        private static float pictureDistance((float[] Distance, int Columns, int Rows, int Width, int Height) shape, float x, float y)
        {
            var (distance, columns, rows, width, height) = shape;

            if (columns == 0)
                return float.PositiveInfinity;

            float cx = Math.Clamp(x, 0f, width - 1f), cy = Math.Clamp(y, 0f, height - 1f);
            float outside = MathF.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            int column = Math.Min((int)(cx / anchor_cell), columns - 1), row = Math.Min((int)(cy / anchor_cell), rows - 1);
            return outside + distance[row * columns + column];
        }

        private static (float[], int, int, int, int) makeAnchorShape() => makePictureShape("murasa_anchor.png");

        private static (float[], int, int, int, int) makePictureShape(string picture)
        {
            try
            {
                using var stream = typeof(StageLayer).Assembly.GetManifestResourceStream($"osu.Game.Rulesets.Danmakusu.Resources.Textures.{picture}");

                if (stream == null)
                    return (Array.Empty<float>(), 0, 0, 0, 0);

                using var image = SixLabors.ImageSharp.Image.Load<Rgba32>(stream);
                int columns = (image.Width + anchor_cell - 1) / anchor_cell, rows = (image.Height + anchor_cell - 1) / anchor_cell;
                var solid = new bool[columns * rows];

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                        solid[r * columns + c] = image[Math.Min(c * anchor_cell + anchor_cell / 2, image.Width - 1), Math.Min(r * anchor_cell + anchor_cell / 2, image.Height - 1)].A > 128;
                }

                // (the nearest solid cell of every cell is on the edge of the solid part: only those are looked at)
                var edge = new List<(int C, int R)>();

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        if (!solid[r * columns + c])
                            continue;

                        bool inner = c > 0 && r > 0 && c < columns - 1 && r < rows - 1 && solid[r * columns + c - 1] && solid[r * columns + c + 1] && solid[(r - 1) * columns + c] && solid[(r + 1) * columns + c];

                        if (!inner)
                            edge.Add((c, r));
                    }
                }

                var distance = new float[columns * rows];

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        if (solid[r * columns + c])
                            continue;

                        float best = float.PositiveInfinity;

                        foreach (var (ec, er) in edge)
                            best = Math.Min(best, (ec - c) * (ec - c) + (er - r) * (er - r));

                        distance[r * columns + c] = MathF.Sqrt(best) * anchor_cell;
                    }
                }

                return (distance, columns, rows, image.Width, image.Height);
            }
            catch
            {
                return (Array.Empty<float>(), 0, 0, 0, 0);
            }
        }

        /// <summary>
        /// Futo's boat as a shape to touch and to push out of (made once, from its picture): its outline as a loop of points, x from -1 (the stern) to 1 (the bow), y from -1 (the top of the picture) to 1 (its bottom), along
        /// the top from the stern to the bow and back along the bottom; and how many times as long as it is wide the picture is. A plain pointed hull of 3.35 when the picture is missing.
        /// </summary>
        private static readonly Lazy<(Vector2[] Outline, float Aspect)> boat_shape = new Lazy<(Vector2[], float)>(makeBoatShape);

        /// <summary>Makes the shape of the boat now (at load), so that the first boat thrown does not make a frame wait.</summary>
        public static void PrepareBoatShape() => _ = boat_shape.Value;

        public static Vector2[] BoatOutline => boat_shape.Value.Outline;

        public static float BoatAspect => boat_shape.Value.Aspect;

        private const int boat_columns = 48;

        private static (Vector2[], float) makeBoatShape()
        {
            try
            {
                using var stream = typeof(StageLayer).Assembly.GetManifestResourceStream("osu.Game.Rulesets.Danmakusu.Resources.Textures.futo_boat.png");

                if (stream != null)
                {
                    using var image = SixLabors.ImageSharp.Image.Load<Rgba32>(stream);
                    var top = new List<Vector2>();
                    var bottom = new List<Vector2>();

                    // (where the picture is solid in every column it is looked at, from the first that has any of it to the last: the hull's top edge and its bottom edge there)
                    for (int k = 0; k <= boat_columns; k++)
                    {
                        int x = Math.Min((int)Math.Round(k / (float)boat_columns * (image.Width - 1)), image.Width - 1);
                        int first = -1, last = -1;

                        for (int y = 0; y < image.Height; y++)
                        {
                            if (image[x, y].A <= 128)
                                continue;

                            if (first < 0)
                                first = y;

                            last = y;
                        }

                        if (first < 0)
                            continue;

                        float u = (x + 0.5f) / image.Width * 2f - 1f;
                        top.Add(new Vector2(u, (first + 0.5f) / image.Height * 2f - 1f));
                        bottom.Add(new Vector2(u, (last + 0.5f) / image.Height * 2f - 1f));
                    }

                    if (top.Count >= 3)
                    {
                        bottom.Reverse();
                        top.AddRange(bottom);
                        return (top.ToArray(), image.Width / (float)image.Height);
                    }
                }
            }
            catch
            {
            }

            return (new[] { new Vector2(-1f, -0.7f), new Vector2(0.3f, -1f), new Vector2(1f, 0f), new Vector2(0.3f, 1f), new Vector2(-1f, 0.7f) }, 3.35f);
        }

        /// <summary>A yin-yang: a dark rim, a red and a white half, a small circle of the other colour (with a dot of its own) on each, and the picture is round (clear outside).</summary>
        /// <summary>How many pictures of the lit side of a ball there are, from next to nothing to half of it.</summary>
        public const int LIT_ARCS = 8;

        /// <summary>A ball lit from the right: what lies between its edge and the line between light and dark (half an ellipse, as on the moon, <paramref name="line"/> of the radius out from the middle at its widest: 1 next to nothing is lit, 0 half of it), with sharp edges.</summary>
        private static Image<Rgba32> makeLitArc(float line)
        {
            const int size = 128, samples = 4;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int inside = 0;

                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float px = (x + (sx + 0.5f) / samples) / size * 2f - 1f, py = (y + (sy + 0.5f) / samples) / size * 2f - 1f;
                            float rest = 1f - py * py;

                            if (rest > 0f && px * px + py * py <= 1f && px >= line * MathF.Sqrt(rest))
                                inside++;
                        }
                    }

                    image[x, y] = new Rgba32((byte)255, (byte)255, (byte)255, (byte)(255 * inside / (samples * samples)));
                }
            }

            return image;
        }

        private static Image<Rgba32> makeYinYang()
        {
            const int size = 256;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size / 2f) / (size / 2f);
                    float dy = (y + 0.5f - size / 2f) / (size / 2f);
                    float rho = MathF.Sqrt(dx * dx + dy * dy);

                    if (rho >= 1f)
                    {
                        image[x, y] = new Rgba32(0, 0, 0, 0);
                        continue;
                    }

                    float top = MathF.Sqrt(dx * dx + (dy + 0.5f) * (dy + 0.5f));
                    float bottom = MathF.Sqrt(dx * dx + (dy - 0.5f) * (dy - 0.5f));
                    bool red = dx > 0f;

                    if (top < 0.5f)
                        red = true;

                    if (bottom < 0.5f)
                        red = false;

                    if (top < 0.14f)
                        red = false;

                    if (bottom < 0.14f)
                        red = true;

                    float rim = Math.Clamp((rho - 0.92f) / 0.04f, 0f, 1f);
                    float edge = Math.Clamp((1f - rho) * size / 2f, 0f, 1f); // (a soft outer edge, one pixel wide)
                    float r = red ? 214f : 248f, g = red ? 44f : 246f, b = red ? 50f : 240f;

                    r += (30f - r) * rim;
                    g += (24f - g) * rim;
                    b += (26f - b) * rim;

                    image[x, y] = new Rgba32((byte)r, (byte)g, (byte)b, (byte)(edge * 255f));
                }
            }

            return image;
        }

        // The eye (in the units of the 512-pixel picture of the eye, centred, so 1 = 256 px): a pointed oval (two circle arcs: half the width a, half the height h) with an oval hole, a ring (the iris) and a dot (the pupil).
        // The vector file flandre_eye.svg is made of exactly these shapes.
        private const float eye_outer_a = 254f / 256f, eye_outer_h = 139f / 256f, eye_inner_a = 226f / 256f, eye_inner_h = 107f / 256f;
        private const float eye_iris_outer = 122f / 256f, eye_iris_inner = 75f / 256f, eye_pupil = 25f / 256f;
        private const float eye_in_circle = 0.74f; // (how much of the circle the picture of the eye is wide)
        private const float eye_rim = 0.93f;

        private static bool inLens(float x, float y, float a, float h)
        {
            float rho = (a * a + h * h) / (2f * h);
            float c = rho - h;
            float d = MathF.Abs(y) + c;

            return x * x + d * d <= rho * rho;
        }

        private static bool eyeInk(float x, float y)
        {
            if (!inLens(x, y, eye_outer_a, eye_outer_h))
                return false;

            if (!inLens(x, y, eye_inner_a, eye_inner_h))
                return true;

            float iris = MathF.Sqrt(x * x + y * y);

            if (iris <= eye_iris_outer && iris >= eye_iris_inner)
                return true;

            float dx = x + 25f / 256f, dy = y + 20f / 256f;
            return dx * dx + dy * dy <= eye_pupil * eye_pupil;
        }

        /// <summary>A red circle with a dark rim and the eye in it in white: Flandre's eye (the circle is what her explosion reaches).</summary>
        private static Image<Rgba32> makeEye()
        {
            const int size = 512;
            const int samples = 3;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f;

                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float u = (x + (sx + 0.5f) / samples - size / 2f) / (size / 2f);
                            float v = (y + (sy + 0.5f) / samples - size / 2f) / (size / 2f);
                            float rho = MathF.Sqrt(u * u + v * v);

                            if (rho > 1f)
                                continue;

                            a += 1f;

                            if (rho > eye_rim)
                            {
                                r += 120f;
                                g += 0f;
                                b += 10f;
                            }
                            else if (eyeInk(u / eye_in_circle, v / eye_in_circle))
                            {
                                r += 255f;
                                g += 236f;
                                b += 236f;
                            }
                            else
                            {
                                r += 215f;
                                g += 24f;
                                b += 32f;
                            }
                        }
                    }

                    if (a <= 0f)
                    {
                        image[x, y] = new Rgba32(0, 0, 0, 0);
                        continue;
                    }

                    image[x, y] = new Rgba32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / (samples * samples) * 255f));
                }
            }

            return image;
        }


        // ---- Enoko's bear trap ----

        private const int trap_teeth = 14;

        /// <summary>
        /// A bear trap seen from above (white-ish steel, to be drawn as it is): open, a ring of two jaws with teeth pointing in and the round brass plate in the middle; <paramref name="closed"/>, the two jaws shut:
        /// a narrow band across the picture with the teeth meshed along its middle.
        /// </summary>
        private static Image<Rgba32> makeBearTrap(bool closed)
        {
            const int size = 512;
            const int samples = 3;
            var image = new Image<Rgba32>(size, size);
            var steel = new Vector3(150, 156, 168);
            var dark = new Vector3(62, 64, 72);
            var tooth = new Vector3(214, 218, 228);
            var brass = new Vector3(196, 152, 70);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector3 sum = Vector3.Zero;
                    float a = 0f;

                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float u = (x + (sx + 0.5f) / samples - size / 2f) / (size / 2f);
                            float v = (y + (sy + 0.5f) / samples - size / 2f) / (size / 2f);
                            Vector3? colour = closed ? closedTrapAt(u, v, steel, dark, tooth) : openTrapAt(u, v, steel, dark, tooth, brass);

                            if (colour == null)
                                continue;

                            sum += colour.Value;
                            a += 1f;
                        }
                    }

                    if (a <= 0f)
                    {
                        image[x, y] = new Rgba32(0, 0, 0, 0);
                        continue;
                    }

                    sum /= a;
                    image[x, y] = new Rgba32((byte)sum.X, (byte)sum.Y, (byte)sum.Z, (byte)(a / (samples * samples) * 255f));
                }
            }

            return image;
        }

        private static Vector3? openTrapAt(float u, float v, Vector3 steel, Vector3 dark, Vector3 tooth, Vector3 brass)
        {
            float rho = MathF.Sqrt(u * u + v * v);

            // the springs: two flat bars out to the left and the right
            if (MathF.Abs(v) < 0.06f && MathF.Abs(u) > 0.9f && MathF.Abs(u) < 1f)
                return MathF.Abs(v) > 0.04f ? dark : steel;

            if (rho > 0.92f)
                return null;

            // the jaws: a steel ring with dark edges, the hinges (left and right) a little wider
            if (rho > 0.8f)
                return rho > 0.89f || rho < 0.83f ? dark : steel;

            // the teeth, pointing in from the jaws
            float angle = MathF.Atan2(v, u);
            float step = MathF.Tau / trap_teeth;
            float local = angle - MathF.Round(angle / step) * step;
            float depth = (0.8f - rho) / 0.22f; // (0 at the jaw, 1 at the tips)

            if (depth >= 0f && depth <= 1f && MathF.Abs(local) < step * 0.42f * (1f - depth))
                return MathF.Abs(local) > step * 0.32f * (1f - depth) ? dark : tooth;

            // the pressure plate in the middle
            if (rho < 0.3f)
                return rho > 0.26f ? dark * 1.2f : brass;

            // the cross bar under the plate
            if (MathF.Abs(v) < 0.035f && rho < 0.8f)
                return dark;

            return null;
        }

        private static Vector3? closedTrapAt(float u, float v, Vector3 steel, Vector3 dark, Vector3 tooth)
        {
            if (MathF.Abs(u) > 0.95f)
                return MathF.Abs(v) < 0.06f && MathF.Abs(u) < 1f ? dark : null;

            // the two shut jaws: a band, thickest in the middle
            float half = 0.26f * MathF.Sqrt(Math.Max(1f - u * u / 0.9f, 0f));

            if (MathF.Abs(v) > half)
                return null;

            if (MathF.Abs(v) > half - 0.035f)
                return dark;

            // the teeth meshed along the middle: a zigzag line
            float zig = 0.07f * (MathF.Abs(((u * trap_teeth * 0.5f) % 2f + 2f) % 2f - 1f) * 2f - 1f);

            if (MathF.Abs(v - zig) < 0.03f)
                return tooth;

            return steel;
        }

        // ---- Koakuma's bat ----

        /// <summary>How many pictures a bat has in one flap.</summary>
        public const int BatFrames = 8;

        /// <summary>The picture is this many times as wide as half the bat's wingspan: the wings never reach its edge when they are raised, and there is room for the faint glow round it.</summary>
        public const float BatExtent = 1.3f;

        public static StageTexture BatFrame(int frame) => StageTexture.Bat0 + Math.Clamp(frame, 0, BatFrames - 1);

        // The outline of a bat with its wings spread (traced from the picture that was asked for): x runs from -1 to 1 over the wingspan, y downwards, the head with its two ears is at the top.
        private static readonly float[] bat_outline =
        {
            -1.000f, -0.585f, -0.949f, -0.324f, -0.801f, 0.085f, -0.710f, 0.102f, -0.614f, 0.148f, -0.523f, 0.239f, -0.483f, 0.324f, -0.409f, 0.295f, -0.341f, 0.290f, -0.267f, 0.307f, -0.182f, 0.352f, -0.148f, 0.381f, -0.085f, 0.466f, -0.068f, 0.472f, -0.006f, 0.580f, 0.017f, 0.574f, 0.045f, 0.511f, 0.102f, 0.432f, 0.216f, 0.330f, 0.330f, 0.290f, 0.398f, 0.295f, 0.477f, 0.324f, 0.511f, 0.244f, 0.602f, 0.153f, 0.705f, 0.102f, 0.795f, 0.091f, 0.932f, -0.290f, 0.994f, -0.585f, 0.778f, -0.528f, 0.557f, -0.432f, 0.341f, -0.295f, 0.364f, -0.284f, 0.364f, -0.250f, 0.312f, -0.131f, 0.233f, -0.028f, 0.165f, 0.011f, 0.114f, 0.017f, 0.131f, -0.017f, 0.102f, -0.188f, 0.074f, -0.085f, 0.057f, -0.062f, 0.017f, -0.074f, -0.062f, -0.062f, -0.080f, -0.085f, -0.108f, -0.188f, -0.136f, -0.017f, -0.114f, 0.017f, -0.125f, 0.023f, -0.205f, -0.006f, -0.284f, -0.080f, -0.358f, -0.210f, -0.375f, -0.267f, -0.358f, -0.301f, -0.375f, -0.318f, -0.523f, -0.409f, -0.688f, -0.489f, -0.875f, -0.557f
        };

        private const float bat_shoulder_x = 0.15f;
        private const float bat_shoulder_y = 0.10f;

        /// <summary>The outline of the bat in frame <paramref name="frame"/>: each wing turns about its shoulder, up and then down again.</summary>
        private static void batPolygon(int frame, out float[] xs, out float[] ys)
        {
            int n = bat_outline.Length / 2;
            xs = new float[n];
            ys = new float[n];

            float flap = MathF.Cos(frame * MathF.Tau / BatFrames);
            float angle = flap > 0f ? flap * 0.55f : flap * 0.4f;

            for (int i = 0; i < n; i++)
            {
                float x = bat_outline[i * 2], y = bat_outline[i * 2 + 1];
                float d = MathF.Abs(x);
                float sign = x < 0f ? -1f : 1f;
                float w = Math.Clamp((d - 0.12f) / 0.33f, 0f, 1f);
                w = w * w * (3f - 2f * w); // (the part near the body stays, the tips turn the most)
                float a = angle * w;
                float dx = d - bat_shoulder_x, dy = y - bat_shoulder_y;
                float c = MathF.Cos(a), s = MathF.Sin(a);

                xs[i] = sign * (bat_shoulder_x + dx * c + dy * s);
                ys[i] = bat_shoulder_y - dx * s + dy * c;
            }
        }

        private static Image<Rgba32> makeBat(int frame)
        {
            const int size = 256;
            batPolygon(frame, out var xs, out var ys);
            int n = xs.Length;
            float pixel = 2f * BatExtent / size;
            var image = new Image<Rgba32>(size, size);

            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = ((px + 0.5f) / size * 2f - 1f) * BatExtent;
                    float y = ((py + 0.5f) / size * 2f - 1f) * BatExtent;
                    bool inside = false;
                    float best = float.MaxValue;

                    for (int i = 0, j = n - 1; i < n; j = i++)
                    {
                        float ax = xs[j], ay = ys[j], bx = xs[i], by = ys[i];

                        if ((ay > y) != (by > y) && x < (bx - ax) * (y - ay) / (by - ay) + ax)
                            inside = !inside;

                        float ex = bx - ax, ey = by - ay;
                        float t = Math.Clamp(((x - ax) * ex + (y - ay) * ey) / Math.Max(ex * ex + ey * ey, 1e-9f), 0f, 1f);
                        float qx = ax + ex * t - x, qy = ay + ey * t - y;
                        best = Math.Min(best, qx * qx + qy * qy);
                    }

                    float sd = MathF.Sqrt(best) * (inside ? -1f : 1f); // (negative inside)
                    float coverage = Math.Clamp(0.5f - sd / pixel, 0f, 1f);
                    float depth = -sd;

                    // inside: a white outline, then white that fades away towards the black middle; outside: a faint white glow
                    const float line = 0.04f;
                    float inner = Math.Clamp((depth - line) / 0.30f, 0f, 1f);
                    inner = inner * inner * (3f - 2f * inner);
                    float body = 0.55f * MathF.Pow(1f - inner, 1.5f);
                    float outline = Math.Clamp((line - depth) / pixel + 0.5f, 0f, 1f);
                    float level = body + (1f - body) * outline;
                    float halo = sd > 0f ? 0.3f * MathF.Exp(-sd / 0.04f) : 0f;
                    float alpha = coverage + (1f - coverage) * halo;
                    float premultiplied = level * coverage + halo * (1f - coverage);
                    byte grey = (byte)(Math.Clamp(alpha > 1e-4f ? premultiplied / alpha : 0f, 0f, 1f) * 255f);

                    image[px, py] = new Rgba32(grey, grey, grey, (byte)(alpha * 255f));
                }
            }

            return image;
        }


        // ---- Sunny Milk's prism ----

        /// <summary>How far from the middle of the prism picture its corners are, as a share of half the picture.</summary>
        public const float PrismCorner = 0.94f;

        private static Image<Rgba32> makePrism()
        {
            const int size = 512;
            var image = new Image<Rgba32>(size, size);
            float circumradius = PrismCorner;
            float inradius = circumradius * 0.5f;
            float pixel = 2f / size;

            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = (px + 0.5f) / size * 2f - 1f;
                    float y = (py + 0.5f) / size * 2f - 1f;
                    float depth = float.MaxValue; // (how far inside the triangle: the distance to the nearest side)

                    for (int k = 0; k < 3; k++)
                    {
                        float a = -MathF.PI / 2f + k * MathF.Tau / 3f + MathF.PI / 3f;
                        depth = Math.Min(depth, inradius - (x * MathF.Cos(a) + y * MathF.Sin(a)));
                    }

                    float coverage = Math.Clamp(0.5f + depth / pixel, 0f, 1f);

                    if (coverage <= 0f)
                    {
                        image[px, py] = new Rgba32(0, 0, 0, 0);
                        continue;
                    }

                    // glass: clearer in the middle, brighter towards the sides, with a bright edge and a soft glint across it
                    float rim = 1f - Math.Clamp(depth / 0.035f, 0f, 1f);
                    float edge = Math.Clamp(1f - depth / 0.35f, 0f, 1f);
                    float glint = MathF.Max(0f, 1f - MathF.Abs((x + y * 0.6f) + 0.15f) / 0.12f) * 0.25f;
                    float alpha = Math.Clamp((0.16f + 0.30f * edge * edge + glint) * coverage + rim * coverage, 0f, 1f);
                    float whiteness = Math.Clamp(0.70f + 0.30f * rim + 0.2f * edge, 0f, 1f);

                    image[px, py] = new Rgba32((byte)(255 * (0.78f + 0.22f * whiteness)), (byte)(255 * (0.90f + 0.10f * whiteness)), 255, (byte)(alpha * 255f));
                }
            }

            return image;
        }

        private static Image<Rgba32> makeOrb()
        {
            const int size = 512;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size / 2f) / (size / 2f);
                    float dy = (y + 0.5f - size / 2f) / (size / 2f);
                    float rho = MathF.Sqrt(dx * dx + dy * dy);
                    float edge = Math.Clamp((1f - rho) * size / 2f / 1.5f, 0f, 1f); // (a sharp edge: a pixel and a half wide)

                    image[x, y] = new Rgba32(255, 255, 255, (byte)(edge * 255f));
                }
            }

            return image;
        }

        /// <summary>The glow of a small bullet's body: its alpha is <c>(1 - distance) ^ 1.4</c> (distance as a share of the radius).</summary>
        private static Image<Rgba32> makeOrbGlow()
        {
            const int size = 256;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size / 2f) / (size / 2f);
                    float dy = (y + 0.5f - size / 2f) / (size / 2f);
                    float rho = MathF.Sqrt(dx * dx + dy * dy);
                    float a = rho >= 1f ? 0f : MathF.Pow(1f - rho, 1.4f);

                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f + 0.5f), 0, 255));
                }
            }

            return image;
        }

        private static Image<Rgba32> makePane()
        {
            const int width = 128, height = 32;
            var image = new Image<Rgba32>(width, height);
            float[] glints = { 0.14f, 0.5f, 0.83f };

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width;
                    float v = (y + 0.5f) / height;
                    float edge = MathF.Exp(-MathF.Pow(Math.Min(v, 1f - v) / 0.09f, 2f)); // (bright along both long edges)
                    float glint = 0f;

                    foreach (float centre in glints)
                    {
                        float away = Math.Clamp(MathF.Abs(u + 0.3f * (v - 0.5f) - centre) / 0.045f, 0f, 1f);
                        glint = Math.Max(glint, 1f - away * away * (3f - 2f * away));
                    }

                    float a = 0.2f + 0.55f * edge + 0.22f * glint;
                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        /// <summary>Where the wing's root (its shoulder) is in Matenshi's wing picture (the right wing, as a share of its width and height; the left one is its mirror image): it turns about this point.</summary>
        public static readonly Vector2 WING_ROOT = new Vector2(0.04f, 0.722f);

        /// <summary>How tall the wing picture is for its width.</summary>
        public const float WING_ASPECT = 0.846f;

        /// <summary>
        /// The places on the right wing the feathers come out of (from the root, in shares of the picture's width; +x outwards, +y down; the left wing's are mirrored): a grid over everything the wing covers
        /// (made by Tools\Bake wings with the pictures).
        /// </summary>
        public static readonly Vector2[] WING_SPOTS =
        {
            new Vector2(0.882f, -0.591f), new Vector2(0.759f, -0.55f), new Vector2(0.595f, -0.509f), new Vector2(0.718f, -0.509f), new Vector2(0.882f, -0.509f), new Vector2(0.554f, -0.468f),
            new Vector2(0.677f, -0.468f), new Vector2(0.8f, -0.468f), new Vector2(0.513f, -0.427f), new Vector2(0.636f, -0.427f), new Vector2(0.759f, -0.427f), new Vector2(0.882f, -0.427f),
            new Vector2(0.513f, -0.386f), new Vector2(0.636f, -0.386f), new Vector2(0.759f, -0.386f), new Vector2(0.431f, -0.345f), new Vector2(0.554f, -0.345f), new Vector2(0.677f, -0.345f),
            new Vector2(0.8f, -0.345f), new Vector2(0.39f, -0.304f), new Vector2(0.513f, -0.304f), new Vector2(0.636f, -0.304f), new Vector2(0.759f, -0.304f), new Vector2(0.39f, -0.263f),
            new Vector2(0.513f, -0.263f), new Vector2(0.636f, -0.263f), new Vector2(0.759f, -0.263f), new Vector2(0.308f, -0.222f), new Vector2(0.431f, -0.222f), new Vector2(0.554f, -0.222f),
            new Vector2(0.677f, -0.222f), new Vector2(0.185f, -0.181f), new Vector2(0.308f, -0.181f), new Vector2(0.431f, -0.181f), new Vector2(0.554f, -0.181f), new Vector2(0.677f, -0.181f),
            new Vector2(0.185f, -0.14f), new Vector2(0.308f, -0.14f), new Vector2(0.431f, -0.14f), new Vector2(0.554f, -0.14f), new Vector2(0.677f, -0.14f), new Vector2(0.103f, -0.099f),
            new Vector2(0.226f, -0.099f), new Vector2(0.349f, -0.099f), new Vector2(0.472f, -0.099f), new Vector2(0.595f, -0.099f), new Vector2(0.021f, -0.058f), new Vector2(0.144f, -0.058f),
            new Vector2(0.267f, -0.058f), new Vector2(0.39f, -0.058f), new Vector2(0.513f, -0.058f), new Vector2(0.636f, -0.058f), new Vector2(0.103f, -0.017f), new Vector2(0.226f, -0.017f),
            new Vector2(0.349f, -0.017f), new Vector2(0.472f, -0.017f), new Vector2(0.021f, 0.024f), new Vector2(0.144f, 0.024f), new Vector2(0.267f, 0.024f), new Vector2(0.39f, 0.024f),
            new Vector2(0.513f, 0.024f), new Vector2(0.103f, 0.065f), new Vector2(0.226f, 0.065f), new Vector2(0.349f, 0.065f), new Vector2(0.021f, 0.106f), new Vector2(0.144f, 0.106f),
            new Vector2(0.267f, 0.106f), new Vector2(0.39f, 0.106f), new Vector2(0.103f, 0.147f), new Vector2(0.226f, 0.147f), new Vector2(0.349f, 0.147f), new Vector2(0.103f, 0.188f),
            new Vector2(0.226f, 0.188f),
        };

        /// <summary>
        /// Socrates, Ellen's cat (2026-11-13): a white cat's face, drawn from shapes in the style of the user's picture (not the picture: it was a watermarked stock image) - a round head with two pointed ears, a
        /// brown outline, dark brown eyes, a pink nose, a small mouth, pink cheeks and two whiskers to each side, reaching out past the head. Full colour (drawn white, not tinted).
        /// </summary>
        private static Image<Rgba32> makeCatFace()
        {
            const int size = 256;
            var image = new Image<Rgba32>(size, size);

            var brown = new Vector3(0.42f, 0.22f, 0.12f);
            var white = new Vector3(1f, 1f, 1f);
            var pink = new Vector3(1f, 0.72f, 0.78f);
            var eyeColour = new Vector3(0.32f, 0.17f, 0.08f);

            Vector2[] earLeft = { new Vector2(-0.74f, -0.05f), new Vector2(-0.58f, -0.78f), new Vector2(-0.18f, -0.38f) };
            Vector2[] earRight = { new Vector2(0.74f, -0.05f), new Vector2(0.18f, -0.38f), new Vector2(0.58f, -0.78f) };
            const float aa = 0.012f;
            const float outlineWidth = 0.035f;

            // (the head: a wide ellipse, with the ears)
            float headDistance(Vector2 p)
            {
                Vector2 q = new Vector2(p.X / 0.76f, (p.Y - 0.16f) / 0.58f);
                float ellipse = (q.Length - 1f) * 0.58f;
                return Math.Min(ellipse, Math.Min(Bullets.PolygonShape.SignedDistance(p, earLeft), Bullets.PolygonShape.SignedDistance(p, earRight)));
            }

            static float segment(Vector2 p, Vector2 a, Vector2 b)
            {
                Vector2 ab = b - a;
                float t = Math.Clamp(Vector2.Dot(p - a, ab) / Math.Max(ab.LengthSquared, 1e-9f), 0f, 1f);
                return (p - (a + ab * t)).Length;
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f - size / 2f) / (size / 2f), (y + 0.5f - size / 2f) / (size / 2f));
                    float head = headDistance(p);
                    float inside = Math.Clamp(-(head) / aa + 0.5f, 0f, 1f);
                    Vector3 colour = white;
                    float alpha = inside;

                    // cheeks (soft pink), eyes, nose, mouth
                    float cheek = Math.Max(Math.Clamp((0.11f - (p - new Vector2(-0.5f, 0.32f)).Length) / 0.04f, 0f, 1f), Math.Clamp((0.11f - (p - new Vector2(0.5f, 0.32f)).Length) / 0.04f, 0f, 1f));
                    colour = Vector3.Lerp(colour, pink, cheek * 0.85f);

                    float eye = Math.Max(line((p - new Vector2(-0.3f, 0.1f)).Length, 0.085f, aa), line((p - new Vector2(0.3f, 0.1f)).Length, 0.085f, aa));
                    colour = Vector3.Lerp(colour, eyeColour, eye);

                    float nose = line((p - new Vector2(0f, 0.25f)) .Length, 0.045f, aa);
                    colour = Vector3.Lerp(colour, pink * 0.9f, nose);

                    // (the mouth: two little arcs under the nose, a "w")
                    float mouth = 1f;

                    foreach (float side in new[] { -1f, 1f })
                    {
                        Vector2 c = new Vector2(side * 0.075f, 0.3f);
                        Vector2 d = p - c;

                        if (d.Y > 0f)
                            mouth = Math.Min(mouth, MathF.Abs(d.Length - 0.075f));
                    }

                    colour = Vector3.Lerp(colour, brown, line(mouth, 0.016f, aa) * inside);

                    // the outline of the head
                    float outline = line(MathF.Abs(head), outlineWidth, aa);

                    // whiskers, two to each side, out past the head
                    float whisker = float.MaxValue;

                    foreach (float side in new[] { -1f, 1f })
                    {
                        whisker = Math.Min(whisker, segment(p, new Vector2(side * 0.5f, 0.22f), new Vector2(side * 0.98f, 0.17f)));
                        whisker = Math.Min(whisker, segment(p, new Vector2(side * 0.5f, 0.34f), new Vector2(side * 0.95f, 0.46f)));
                    }

                    float whiskers = line(whisker, 0.018f, aa);
                    float dark = Math.Max(outline, whiskers);
                    colour = Vector3.Lerp(colour, brown, dark);
                    alpha = Math.Max(alpha, dark);

                    image[x, y] = new Rgba32(colour.X, colour.Y, colour.Z, alpha);
                }
            }

            return image;
        }

        /// <summary>The outline of a horse's head (looking right, from the neck at the bottom left over the ear to the muzzle at the right), with a soft edge and an eye left open.</summary>
        private static Image<Rgba32> makeHorseHead()
        {
            const int size = 512;
            var image = new Image<Rgba32>(size, size);

            Vector2[] outline =
            {
                new Vector2(-0.95f, 0.98f), new Vector2(-0.88f, 0.48f), new Vector2(-0.72f, 0.06f), new Vector2(-0.52f, -0.28f), new Vector2(-0.40f, -0.44f), new Vector2(-0.31f, -0.93f),
                new Vector2(-0.14f, -0.52f), new Vector2(0.06f, -0.42f), new Vector2(0.30f, -0.22f), new Vector2(0.60f, 0.08f), new Vector2(0.82f, 0.30f), new Vector2(0.93f, 0.42f),
                new Vector2(0.96f, 0.58f), new Vector2(0.88f, 0.70f), new Vector2(0.72f, 0.72f), new Vector2(0.62f, 0.80f), new Vector2(0.50f, 0.74f), new Vector2(0.30f, 0.52f),
                new Vector2(0.10f, 0.42f), new Vector2(-0.05f, 0.50f), new Vector2(-0.15f, 0.62f), new Vector2(-0.10f, 0.80f), new Vector2(-0.05f, 0.98f),
            };

            Vector2 eye = new Vector2(0.16f, -0.14f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f - size / 2f) / (size / 2f), (y + 0.5f - size / 2f) / (size / 2f));
                    float inside = Math.Clamp(-Bullets.PolygonShape.SignedDistance(p, outline) / 0.015f, 0f, 1f);
                    float open = Math.Clamp((0.055f - (p - eye).Length) / 0.015f, 0f, 1f);

                    image[x, y] = new Rgba32(255, 255, 255, (byte)(255f * inside * (1f - open)));
                }
            }

            return image;
        }

        /// <summary>
        /// One of Kokoro's masks (<paramref name="kind"/>: 0 calm, 1 an oni laughing, 2 sad, 3 smiling): a white egg-shaped face, a little wider above, with its eyes and mouth left open and its brows drawn thin
        /// and see-through; the oni's has two horns and a wide open grin with two fangs.
        /// </summary>
        private static Image<Rgba32> makeMask(int kind)
        {
            const int size = 256; // (soft and see-through, drawn big: enough, and a quarter of the work when it is made)
            const float aa = 0.016f;
            var image = new Image<Rgba32>(size, size);

            static float segment(Vector2 p, Vector2 a, Vector2 b)
            {
                Vector2 ab = b - a;
                float u = Math.Clamp(Vector2.Dot(p - a, ab) / Math.Max(ab.LengthSquared, 1e-9f), 0f, 1f);
                return (p - (a + ab * u)).Length;
            }

            // (a curve through three points, as two segments and a bend: thick strokes are enough at this size)
            static float bend(Vector2 p, Vector2 a, Vector2 middle, Vector2 b)
            {
                float best = float.MaxValue;
                Vector2 previous = a;

                for (int i = 1; i <= 12; i++)
                {
                    float u = i / 12f;
                    Vector2 q = (1 - u) * (1 - u) * a + 2 * (1 - u) * u * middle + u * u * b;
                    best = Math.Min(best, segment(p, previous, q));
                    previous = q;
                }

                return best;
            }

            static float cover(float distance, float width) => Math.Clamp((width - distance) / aa, 0f, 1f);

            static float ellipse(Vector2 p, Vector2 c, float rx, float ry, float tilt)
            {
                Vector2 d = p - c;
                float cos = MathF.Cos(tilt), sin = MathF.Sin(tilt);
                Vector2 q = new Vector2(d.X * cos + d.Y * sin, -d.X * sin + d.Y * cos);
                float e = MathF.Sqrt(q.X * q.X / (rx * rx) + q.Y * q.Y / (ry * ry));
                return Math.Clamp((1f - e) * Math.Min(rx, ry) / aa, 0f, 1f);
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f - size / 2f) / (size / 2f), (y + 0.5f - size / 2f) / (size / 2f));

                    // the face: an egg, wider above
                    float half = 0.6f - 0.07f * p.Y;
                    float face = Math.Clamp((1f - MathF.Sqrt(p.X * p.X / (half * half) + (p.Y + 0.02f) * (p.Y + 0.02f) / 0.78f)) / aa * 0.5f, 0f, 1f);
                    float open = 0f, brows = 0f;
                    var mirror = new Vector2(-1f, 1f);

                    switch (kind)
                    {
                        case 0:
                            // calm: long narrow eyes, small brows high up, a small closed mouth
                            open = Math.Max(ellipse(p, new Vector2(-0.24f, -0.1f), 0.13f, 0.03f, 0f), ellipse(p, new Vector2(0.24f, -0.1f), 0.13f, 0.03f, 0f));
                            brows = Math.Max(ellipse(p, new Vector2(-0.2f, -0.45f), 0.07f, 0.035f, 0f), ellipse(p, new Vector2(0.2f, -0.45f), 0.07f, 0.035f, 0f));
                            open = Math.Max(open, cover(segment(p, new Vector2(-0.09f, 0.42f), new Vector2(0.09f, 0.42f)), 0.018f));
                            break;

                        case 1:
                            // an oni laughing: horns, brows slanting down to the middle, eyes slanting up, a wide open grin with two fangs
                            face = Math.Max(face, Math.Max(cover(bend(p, new Vector2(-0.3f, -0.62f), new Vector2(-0.52f, -0.8f), new Vector2(-0.46f, -1f)), 0.07f - 0.04f * Math.Clamp(-p.Y - 0.62f, 0f, 0.4f) * 2.5f),
                                cover(bend(p * mirror, new Vector2(-0.3f, -0.62f), new Vector2(-0.52f, -0.8f), new Vector2(-0.46f, -1f)), 0.07f - 0.04f * Math.Clamp(-p.Y - 0.62f, 0f, 0.4f) * 2.5f)));
                            brows = Math.Max(cover(segment(p, new Vector2(-0.42f, -0.36f), new Vector2(-0.1f, -0.22f)), 0.035f), cover(segment(p * mirror, new Vector2(-0.42f, -0.36f), new Vector2(-0.1f, -0.22f)), 0.035f));
                            open = Math.Max(ellipse(p, new Vector2(-0.24f, -0.1f), 0.12f, 0.06f, -0.35f), ellipse(p, new Vector2(0.24f, -0.1f), 0.12f, 0.06f, 0.35f));

                            float grin = ellipse(p, new Vector2(0f, 0.36f), 0.4f, 0.2f, 0f) * Math.Clamp((p.Y - 0.3f + 0.25f * p.X * p.X) / aa, 0f, 1f);
                            float fangs = Math.Max(cover(segment(p, new Vector2(-0.2f, 0.27f), new Vector2(-0.17f, 0.42f)), 0.035f * Math.Clamp((0.44f - p.Y) / 0.17f, 0f, 1f)),
                                cover(segment(p * mirror, new Vector2(-0.2f, 0.27f), new Vector2(-0.17f, 0.42f)), 0.035f * Math.Clamp((0.44f - p.Y) / 0.17f, 0f, 1f)));
                            open = Math.Max(open, grin * (1f - fangs));
                            break;

                        case 2:
                            // sad: eyes and brows sloping down to the outside, a mouth bent down
                            open = Math.Max(cover(bend(p, new Vector2(-0.36f, -0.04f), new Vector2(-0.24f, -0.13f), new Vector2(-0.11f, -0.1f)), 0.03f),
                                cover(bend(p * mirror, new Vector2(-0.36f, -0.04f), new Vector2(-0.24f, -0.13f), new Vector2(-0.11f, -0.1f)), 0.03f));
                            brows = Math.Max(cover(segment(p, new Vector2(-0.38f, -0.3f), new Vector2(-0.12f, -0.42f)), 0.028f), cover(segment(p * mirror, new Vector2(-0.38f, -0.3f), new Vector2(-0.12f, -0.42f)), 0.028f));
                            open = Math.Max(open, cover(bend(p, new Vector2(-0.2f, 0.5f), new Vector2(0f, 0.36f), new Vector2(0.2f, 0.5f)), 0.03f));
                            break;

                        default:
                            // smiling: eyes closed in arcs, brows raised, a wide mouth bent up
                            open = Math.Max(cover(bend(p, new Vector2(-0.36f, -0.06f), new Vector2(-0.24f, -0.18f), new Vector2(-0.12f, -0.06f)), 0.032f),
                                cover(bend(p * mirror, new Vector2(-0.36f, -0.06f), new Vector2(-0.24f, -0.18f), new Vector2(-0.12f, -0.06f)), 0.032f));
                            brows = Math.Max(cover(bend(p, new Vector2(-0.38f, -0.36f), new Vector2(-0.25f, -0.46f), new Vector2(-0.12f, -0.38f)), 0.025f),
                                cover(bend(p * mirror, new Vector2(-0.38f, -0.36f), new Vector2(-0.25f, -0.46f), new Vector2(-0.12f, -0.38f)), 0.025f));

                            float mouth = ellipse(p, new Vector2(0f, 0.3f), 0.3f, 0.16f, 0f) * Math.Clamp((p.Y - 0.3f) / aa, 0f, 1f);
                            open = Math.Max(open, mouth);
                            break;
                    }

                    float alpha = face * (1f - open) * (1f - 0.55f * brows);
                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(alpha * 255f), 0, 255));
                }
            }

            return image;
        }

        // ---- Momoyo's centipede (2026-11-28) ----

        /// <summary>
        /// A plate of the centipede's body seen from above (its way along x), or its head: golden, darker to its sides and its rim, lighter across its middle, a seam at its back edge and a line down its
        /// middle (as the user's picture); the head rounder and more orange, with two dark eyes.
        /// </summary>
        private static Image<Rgba32> makeCentipedePlate(bool head)
        {
            const int size = 256;
            const int samples = 3;
            var image = new Image<Rgba32>(size, size);
            float ax = head ? 0.82f : 0.6f, ay = head ? 0.8f : 0.97f, power = head ? 2.2f : 2.8f;
            Vector3 inner = head ? new Vector3(232, 164, 60) : new Vector3(240, 188, 76);
            Vector3 outer = head ? new Vector3(180, 104, 32) : new Vector3(196, 128, 40);
            Vector3 light = new Vector3(255, 236, 168), rim = new Vector3(118, 70, 22), eye = new Vector3(58, 28, 10);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector3 sum = Vector3.Zero;
                    float a = 0f;

                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float u = (x + (sx + 0.5f) / samples - size / 2f) / (size / 2f);
                            float v = (y + (sy + 0.5f) / samples - size / 2f) / (size / 2f);
                            float s = MathF.Pow(MathF.Pow(MathF.Abs(u) / ax, power) + MathF.Pow(MathF.Abs(v) / ay, power), 1f / power);

                            if (s > 1f)
                                continue;

                            a += 1f;
                            Vector3 colour = Vector3.Lerp(inner, outer, MathF.Pow(s, 1.5f));

                            // (lighter across its middle, a little to the front)
                            float shine = MathF.Exp(-MathF.Pow((u - 0.1f * ax) / (0.42f * ax), 2f)) * MathF.Sqrt(Math.Max(0f, 1f - MathF.Abs(v) / ay)) * 0.35f;
                            colour = Vector3.Lerp(colour, light, shine);

                            if (!head)
                            {
                                // (the seam at its back edge, under the plate behind it, and the line down its middle)
                                colour *= 1f - 0.22f * Math.Clamp((-u / ax - 0.62f) / 0.2f, 0f, 1f);

                                if (MathF.Abs(v) < 0.03f)
                                    colour *= 0.88f;
                            }
                            else
                            {
                                colour *= 1f - 0.18f * Math.Clamp((u / ax - 0.55f) / 0.4f, 0f, 1f); // (its front darker)

                                if (MathF.Abs(v) < 0.025f && u > -0.2f)
                                    colour *= 0.86f;

                                for (int side = -1; side <= 1; side += 2)
                                {
                                    float du = (u - 0.42f) / 0.12f, dv = (v - side * 0.42f) / 0.1f;

                                    if (du * du + dv * dv <= 1f)
                                        colour = (du + 0.4f) * (du + 0.4f) + (dv + 0.4f) * (dv + 0.4f) < 0.12f ? new Vector3(230, 220, 200) : eye; // (a spot of light in it)
                                }
                            }

                            // (its dark rim)
                            float edge = Math.Clamp((s - 0.86f) / 0.11f, 0f, 1f);
                            sum += Vector3.Lerp(colour, rim, edge * edge * (3f - 2f * edge));
                        }
                    }

                    if (a <= 0f)
                    {
                        image[x, y] = new Rgba32(0, 0, 0, 0);
                        continue;
                    }

                    sum /= a;
                    image[x, y] = new Rgba32((byte)Math.Clamp(sum.X, 0, 255), (byte)Math.Clamp(sum.Y, 0, 255), (byte)Math.Clamp(sum.Z, 0, 255), (byte)(a / (samples * samples) * 255f));
                }
            }

            return image;
        }

        /// <summary>One joint of a centipede's leg: a golden rod narrowing from its round root on the left to its thin round end on the right, with a dark rim and a darker knob at its root.</summary>
        /// <summary>Where the rod of <see cref="StageTexture.CentipedeLeg"/> runs (shares of its width, from the middle of its root to the middle of its end), and how thick its root is (a share of its height).</summary>
        public const float CENTIPEDE_LEG_FROM = (32f * CENTIPEDE_LEG_ROOT + 1f) / 256f, CENTIPEDE_LEG_TO = (256f - 32f * 0.35f - 1f) / 256f, CENTIPEDE_LEG_ROOT = 0.85f;

        private static Image<Rgba32> makeCentipedeLeg()
        {
            const int width = 256, height = 64;
            const int samples = 3;
            const float root = CENTIPEDE_LEG_ROOT, tip = 0.35f;
            var image = new Image<Rgba32>(width, height);
            float half = height / 2f;
            float x0 = CENTIPEDE_LEG_FROM * width, x1 = CENTIPEDE_LEG_TO * width;
            Vector3 inner = new Vector3(236, 182, 72), outer = new Vector3(180, 112, 36), rim = new Vector3(110, 64, 20);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector3 sum = Vector3.Zero;
                    float a = 0f;

                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float px = x + (sx + 0.5f) / samples, py = y + (sy + 0.5f) / samples;
                            float t = Math.Clamp((px - x0) / (x1 - x0), 0f, 1f);
                            float radius = half * (root + (tip - root) * t);
                            float dx = px - (x0 + t * (x1 - x0)), dy = py - half;
                            float distance = MathF.Sqrt(dx * dx + dy * dy);

                            if (distance > radius)
                                continue;

                            a += 1f;
                            Vector3 colour = Vector3.Lerp(inner, outer, MathF.Pow(distance / radius, 1.6f));

                            if (t < 0.1f)
                                colour *= 0.85f; // (the knob of the joint)

                            float edge = Math.Clamp((distance - (radius - 3f)) / 3f, 0f, 1f);
                            sum += Vector3.Lerp(colour, rim, edge);
                        }
                    }

                    if (a <= 0f)
                    {
                        image[x, y] = new Rgba32(0, 0, 0, 0);
                        continue;
                    }

                    sum /= a;
                    image[x, y] = new Rgba32((byte)Math.Clamp(sum.X, 0, 255), (byte)Math.Clamp(sum.Y, 0, 255), (byte)Math.Clamp(sum.Z, 0, 255), (byte)(a / (samples * samples) * 255f));
                }
            }

            return image;
        }

        private static Image<Rgba32> makeGlow()
        {
            const int size = 128;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size / 2f) / (size / 2f);
                    float dy = (y + 0.5f - size / 2f) / (size / 2f);
                    float rho = MathF.Sqrt(dx * dx + dy * dy);
                    float a = rho >= 1f ? 0f : (1f - rho) * (1f - rho);
                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        /// <summary>
        /// The apex of the wedge is at the left edge; the wedge fills the picture's height at the right edge. The part before <paramref name="start"/> (where the cone really starts: the
        /// UFO's width wide, see <see cref="ConeStartFor"/>) is empty, from there the wedge fades out towards the far end.
        /// </summary>
        private static Image<Rgba32> makeCone(float start)
        {
            const int size = 256;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size;
                    float v = ((y + 0.5f) / size - 0.5f) * 2f;
                    float a = 0f;

                    if (u >= start)
                    {
                        float inside = Math.Clamp((u - MathF.Abs(v)) * 14f, 0f, 1f);
                        float along = 1f - (u - start) / (1f - start);
                        a = inside * 0.6f * MathF.Pow(Math.Clamp(along, 0f, 1f), 1.3f);
                    }

                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        private static Image<Rgba32> makeCloud()
        {
            const int size = 128;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size / 2f) / (size / 2f);
                    float dy = (y + 0.5f - size / 2f) / (size / 2f);
                    float edge = Math.Clamp((1f - MathF.Sqrt(dx * dx + dy * dy)) * 2f, 0f, 1f);

                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(edge * edge * 255f), 0, 255));
                }
            }

            return image;
        }

        private static Image<Rgba32> makeBloodPool()
        {
            const int size = 256;
            var image = new Image<Rgba32>(size, size);

            // (a vampire's jaw: two long fangs above with two small teeth between them, and four shorter fangs below pointing up between and beside them; all well inside the pool, which is narrow in places)
            Vector2[] tooth(float x, float halfWidth, float baseY, float tipY) => new[] { new Vector2(x - halfWidth, baseY), new Vector2(x + halfWidth, baseY), new Vector2(x, tipY) };

            Vector2[][] teeth =
            {
                tooth(-0.24f, 0.10f, -0.40f, 0.18f), tooth(0.24f, 0.10f, -0.40f, 0.18f),
                tooth(-0.07f, 0.06f, -0.40f, -0.24f), tooth(0.07f, 0.06f, -0.40f, -0.24f),
                tooth(-0.12f, 0.07f, 0.42f, 0.10f), tooth(0.12f, 0.07f, 0.42f, 0.10f),
                tooth(-0.36f, 0.07f, 0.36f, 0.08f), tooth(0.36f, 0.07f, 0.36f, 0.08f),
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f - size / 2f) / (size / 2f), (y + 0.5f - size / 2f) / (size / 2f));
                    float angle = MathF.Atan2(p.Y, p.X);

                    // (not a circle: the edge goes in and out, in waves of different lengths)
                    float edge = 0.8f + 0.09f * MathF.Sin(angle * 3f + 0.7f) + 0.06f * MathF.Sin(angle * 5f + 2.1f) + 0.04f * MathF.Sin(angle * 9f + 4f);
                    float inside = edge - p.Length;

                    if (inside <= 0f)
                        continue;

                    float fang = float.MaxValue;

                    foreach (var one in teeth)
                        fang = Math.Min(fang, Bullets.PolygonShape.SignedDistance(p, one));

                    Rgba32 colour = inside < 0.07f ? new Rgba32(235, 30, 40, 255) : new Rgba32((byte)(120f - 60f * inside), 4, 12, 255);

                    if (fang < 0f)
                        colour = fang > -0.025f ? new Rgba32(120, 20, 30, 255) : new Rgba32(245, 240, 232, 255);

                    colour.A = (byte)(255f * Math.Clamp(inside * size * 0.5f, 0f, 1f));
                    image[x, y] = colour;
                }
            }

            return image;
        }

        private static Image<Rgba32> makeWedge()
        {
            const int size = 256;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size;
                    float v = ((y + 0.5f) / size - 0.5f) * 2f;
                    float inside = Math.Clamp((u - MathF.Abs(v)) * 14f, 0f, 1f);
                    float a = inside * 0.5f * MathF.Pow(Math.Clamp(1f - u, 0f, 1f), 0.8f);
                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        private static Image<Rgba32> makeLight()
        {
            const int size = 256;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size;
                    float v = ((y + 0.5f) / size - 0.5f) * 2f;
                    float across = Math.Clamp((1f - MathF.Abs(v)) * 10f, 0f, 1f);
                    float a = across * 0.6f * MathF.Pow(1f - u, 1.3f);
                    image[x, y] = new Rgba32(255, 255, 255, (byte)Math.Clamp((int)(a * 255f), 0, 255));
                }
            }

            return image;
        }

        /// <summary>Where along the picture of a cone with this half angle (0..1) the cone itself starts: the distance of the apex from the UFO as a part of the whole length of the picture.</summary>
        public static float ConeStartFor(float halfAngleDegrees)
        {
            float apex = DanmakusuBalance.NUE_UFO_WIDTH * 0.5f / MathF.Tan(halfAngleDegrees * MathF.PI / 180f);
            return apex / (apex + DanmakusuBalance.NUE_CONE_LENGTH);
        }

        /// <summary>Only what is inside the rectangle <paramref name="min"/>..<paramref name="max"/> (the field's coordinates) is shown (a clipped layer only).</summary>
        public void SetClip(Vector2 min, Vector2 max)
        {
            if (clip == null || content == null)
                return;

            clip.Position = min;
            clip.Size = Vector2.ComponentMax(max - min, Vector2.Zero);
            content.Position = -min;
        }

        /// <summary>Starts a new frame: every sprite that is not added again is hidden.</summary>
        public void Begin()
        {
            used = 0;
            arcUsed = 0;
        }

        /// <summary>(Tools/SectionCheck, DRAW_AT: sees every picture added to any layer - what, where, how big, turned how far; null when unused)</summary>
        public static Action<StageTexture, Vector2, Vector2, float>? AddProbe;

        /// <summary>(Tools/SectionCheck, DRAW_AT: the colour, alpha and blending of the picture <see cref="AddProbe"/> was just told of)</summary>
        public static Action<Color4, float, bool>? AddColourProbe;

        /// <summary>(Tools/SectionCheck, DRAW_AT) The picture of one of the textures drawn here (only those made here that a tool looks at), or null.</summary>
        public static Image<Rgba32>? PictureOf(StageTexture texture) => texture switch
        {
            StageTexture.CentipedePlate => makeCentipedePlate(false),
            StageTexture.CentipedeHead => makeCentipedePlate(true),
            StageTexture.CentipedeLeg => makeCentipedeLeg(),
            StageTexture.BigStar => SoftStar.CreateBig(256, 0.6f, Color4.White),
            StageTexture.BigStarGlow => SoftStar.CreateGlow(256, 0.6f, Color4.White),
            >= StageTexture.RikaGun0 and <= StageTexture.RikaGun5 => resourcePicture($"Textures.rika_minigun_{texture - StageTexture.RikaGun0}.png"),
            StageTexture.RikaFrame => resourcePicture("Textures.rika_frame.png"),
            StageTexture.RikaGunHeat => resourcePicture("Textures.rika_minigun_heat.png"),
            >= StageTexture.RikaFlash0 and <= StageTexture.RikaFlash8 => resourcePicture($"Textures.rika_flash_{texture - StageTexture.RikaFlash0}.png"),
            StageTexture.RikaTechLens => resourcePicture("Textures.rika_tech_core.png"),
            StageTexture.RikaTechInner => resourcePicture("Textures.rika_tech_middle.png"),
            StageTexture.RikaTechOuter => resourcePicture("Textures.rika_tech_outer.png"),
            StageTexture.TriangleArrow => makeTriangleArrow(),
            StageTexture.RikakoSatellite => resourcePicture("Textures.rikako_satellite.png"),
            StageTexture.RikakoSatBody => resourcePicture("Textures.rikako_sat_body.png"),
            StageTexture.RikakoSatRadar => resourcePicture("Textures.rikako_sat_radar.png"),
            StageTexture.RikakoSatPanel0 => resourcePicture("Textures.rikako_sat_panel0.png"),
            StageTexture.RikakoSatPanel1 => resourcePicture("Textures.rikako_sat_panel1.png"),
            >= StageTexture.RikakoRock0 and <= StageTexture.RikakoRock13 => resourcePicture($"Textures.rikako_rock_{texture - StageTexture.RikakoRock0}.png"),
            StageTexture.Glow => makeGlowPicture(),
            StageTexture.Solid => new Image<Rgba32>(8, 8, new Rgba32(255, 255, 255, 255)),
            _ => null,
        };

        /// <summary>(Tools/SectionCheck) A picture of the resources, as it is.</summary>
        private static Image<Rgba32>? resourcePicture(string path)
        {
            using var stream = typeof(StageLayer).Assembly.GetManifestResourceStream($"osu.Game.Rulesets.Danmakusu.Resources.{path}");
            return stream == null ? null : SixLabors.ImageSharp.Image.Load<Rgba32>(stream);
        }

        /// <summary>(Tools/SectionCheck) A soft white glow, light in the middle and gone at the edge, as <see cref="StageTexture.Glow"/> looks.</summary>
        private static Image<Rgba32> makeGlowPicture()
        {
            const int size = 64;
            var image = new Image<Rgba32>(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = MathF.Sqrt((x + 0.5f - size / 2f) * (x + 0.5f - size / 2f) + (y + 0.5f - size / 2f) * (y + 0.5f - size / 2f)) / (size / 2f);
                    float a = Math.Clamp(1f - d, 0f, 1f);
                    image[x, y] = new Rgba32(1f, 1f, 1f, a * a);
                }
            }

            return image;
        }

        /// <summary>A triangle pointing right, filling most of a square, white, its edge soft and its rim a little brighter than its body (Rika's arrows, 2026-11-29: tinted blue).</summary>
        private static Image<Rgba32> makeTriangleArrow()
        {
            const int size = 64;
            var image = new Image<Rgba32>(size, size);
            Vector2 tip = new Vector2(size - 4f, size / 2f), top = new Vector2(6f, 8f), bottom = new Vector2(6f, size - 8f);

            static float side(Vector2 p, Vector2 a, Vector2 b)
            {
                Vector2 edge = b - a;
                Vector2 normal = Vector2.Normalize(new Vector2(edge.Y, -edge.X));
                return Vector2.Dot(p - a, normal);
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    // (how far inside every edge it is: the least of the three, in pixels)
                    float inside = Math.Min(Math.Min(side(p, tip, top), side(p, top, bottom)), side(p, bottom, tip));
                    float alpha = Math.Clamp(inside + 0.5f, 0f, 1f);

                    if (alpha <= 0f)
                        continue;

                    float body = inside < 3f ? 1f : 0.75f; // (the rim brighter)
                    image[x, y] = new Rgba32(body, body, body, alpha);
                }
            }

            return image;
        }

        public void Add(StageTexture texture, Vector2 position, Vector2 size, float degrees, float alpha, Color4 colour, bool additive = false)
        {
            if (alpha <= 0.002f)
                return;

            AddProbe?.Invoke(texture, position, size, degrees);
            AddColourProbe?.Invoke(colour, alpha, additive);

            if (used >= pool.Length)
            {
                if (!Grows)
                    return;

                grow();
            }

            var sprite = pool[used++];
            sprite.Texture = textures.TryGetValue(texture, out var picture) ? picture : null;
            sprite.Position = position;
            sprite.Size = size;
            sprite.Rotation = degrees;
            sprite.Alpha = Math.Min(alpha, 1f);
            sprite.Colour = colour;
            sprite.Blending = additive ? BlendingParameters.Additive : BlendingParameters.Inherit;
        }

        /// <summary>Ends the frame.</summary>
        public void End()
        {
            for (int i = used; i < pool.Length; i++)
                pool[i].Alpha = 0;

            if (arcs != null)
            {
                for (int i = arcUsed; i < arcs.Length; i++)
                    arcs[i].Alpha = 0;
            }
        }
    }
}
