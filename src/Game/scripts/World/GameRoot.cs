using LaUltimaLlama.Game.Dev;
using Godot;
using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.UseCases;
using LaUltimaLlama.Domain.Ai;
using LaUltimaLlama.Domain.Characters;
using LaUltimaLlama.Domain.Characters.Passives;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Combat.Combos;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Expeditions;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Game.Combat;
using LaUltimaLlama.Game.Composition;
using LaUltimaLlama.Game.Audio;
using LaUltimaLlama.Game.Portadores;
using LaUltimaLlama.Game.Ui;
using LaUltimaLlama.Infrastructure.Content;

namespace LaUltimaLlama.Game.World;

/// <summary>
/// Raíz de la partida. Genera el mapa con el dominio, monta cada sala, conecta actores y efectos,
/// y gestiona los cambios de sala, el Santuario, la muerte y el pago.
/// </summary>
public partial class GameRoot : Node2D, IPortadorArena
{
    private const string World = "bosque";
    private const float SanctuaryHoldSeconds = 2f;

    private readonly WorldId _worldId = PrototypeContent.Forest;
    private GameServices _services = null!;
    private FloorGenerator _generator = null!;
    private IReadOnlyList<RoomTemplate> _templates = [];
    private BrainRegistry _brains = null!;
    private EnemyCombat _combat = null!;
    private WorldDefinitionView _world = null!;
    private RoomTemplate _sanctuary = null!;

    private RunState? _run;
    private CharacterClass _character = null!;
    private IPortadorPassive _passive = null!;
    private readonly ResourceRegistry _resources = ResourceRegistry.Default();
    private RoomView? _room;
    private PlayerNode _hero = null!;
    private World3DView _hd = null!;
    private Hud _hud = null!;
    private CanvasLayer _ui = null!;
    private ColorRect _fade = null!;
    private Overlay? _overlay;
    private bool _transitioning;
    private bool _inSanctuary;
    private GridPos _returnCell;
    private Vector2 _returnPosition;
    private float _lanternHold;
    private int _spawnSeed;
    private int _runSeed;
    private string _lastHint = "";
    private Tween? _fadeTween;
    private double _enteredAt;
    private Reticle _reticle = null!;

    public RoomView Room => _room!;
    public RunState? Run => _run;
    RunState IPortadorArena.Run => _run!;
    public IPortadorPassive Passive => _passive;
    public PlayerNode Hero => _hero;
    public bool InDialogue => _overlay is DialogueOverlay;

    public override void _Ready()
    {
        Loc.Init();
        Sfx.Init(this);
        Sfx.Ambience("ambiente_bosque");
        InputSetup.Register();
        _services = CompositionRoot.Services;
        _templates = ContentFiles.Rooms(World);
        _generator = new FloorGenerator(_templates);
        _sanctuary = ContentFiles.Single($"res://content/worlds/{World}/santuario.room");
        _brains = BrainRegistry.Default();
        _combat = new EnemyCombat(new CombatResolver(ComboResolver.Default()));
        _world = new WorldDefinitionView(_services.Content.GetWorld(_worldId));

        _hd = new World3DView { Name = "Vista3D" };
        AddChild(_hd);
        _ui = new CanvasLayer { Layer = 10 };
        AddChild(_ui);
        _hud = new Hud { Content = _services.Content };
        _ui.AddChild(_hud);
        _reticle = new Reticle();
        _ui.AddChild(_reticle);
        _fade = new ColorRect { Color = new Color(0, 0, 0, 0), MouseFilter = Control.MouseFilterEnum.Ignore };
        _fade.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _ui.AddChild(_fade);

        _ = BeginExpeditionAsync();
    }

    // ---------------------------------------------------------------- expedición

    /// <summary>
    /// Primera pantalla al abrir el juego: continuar la expedición a medias, elegir Portador
    /// (primera partida o pago ya hecho) o el menú de la llama apagada.
    /// </summary>
    private async Task BeginExpeditionAsync()
    {
        try
        {
            var launch = await _services.GetLaunchState.ExecuteAsync();
            switch (launch.Step)
            {
                case LaunchStep.Resume:
                    NewRun(launch.Resumed!.Expedition, launch.Resumed.Seed);
                    break;
                case LaunchStep.ChooseCharacter:
                    ShowCharacterSelect(launch.Seed);
                    break;
                default:
                    var overlay = new RekindleOverlay(launch.Price, launch.Seed);
                    overlay.PayRequested += async newSeed => await PayAndContinueAsync(overlay, false, newSeed, launch.Seed);
                    ShowOverlay(overlay);
                    break;
            }
        }
        catch (Exception e)
        {
            GD.PushError(e.ToString());
        }
    }

    private void ShowCharacterSelect(int seed)
    {
        var overlay = new CharacterSelectOverlay(_services.Content.AllCharacters, seed);
        overlay.Chosen += async character => await StartExpeditionAsync(overlay, character);
        ShowOverlay(overlay);
    }

    private async Task StartExpeditionAsync(CharacterSelectOverlay overlay, CharacterClassId character)
    {
        overlay.Busy = true;
        overlay.Status = Loc.T("STATUS_LIGHTING");
        var started = await _services.StartExpedition.ExecuteAsync(character, _worldId);
        if (!started.IsSuccess)
        {
            overlay.Status = Loc.T(started.Error ?? "");
            overlay.Busy = false;
            return;
        }
        NewRun(started.Value!.Expedition, started.Value.Seed);
    }

    private void NewRun(Expedition expedition, int seed)
    {
        var character = _services.Content.GetCharacter(expedition.Character);
        _character = character;
        _passive = PortadorPassives.Create(character.PassiveId);
        // Cada Portador empieza con sus 4 habilidades base (GDD §3); el resto llegará con el botín (tarea 04).
        var learned = character.StartingAttacks.ToHashSet();
        var loadout = new Loadout();
        for (var i = 0; i < character.StartingAttacks.Count && i < Loadout.ActiveSlots; i++)
            loadout.Equip(i, character.StartingAttacks[i], learned);

        // Misma semilla = misma partida: el número de expedición no cambia el mapa ni los niveles.
        var settings = new FloorSettings(_world.Definition.Families, ExpeditionNumber: 1);
        var plan = _generator.Generate(seed, settings);
        _runSeed = seed;
        var player = new Player(resource: _resources.Create(character.ResourceId), dashCharges: character.DashCharges);
        _run = new RunState(expedition, plan, player, loadout, learned, character.BasicAttack);
        _hud.Run = _run;
        _overlay?.QueueFree();
        _overlay = null;

        if (_hero is not null) _hero.QueueFree();
        _fadeTween?.Kill();
        _fade.Color = new Color(0, 0, 0, 0);
        _inSanctuary = false;
        _transitioning = false;
        _lanternHold = 0;
        _hud.Boss = null;
        _hud.SanctuaryHold = 0;
        _hero = new PlayerNode { Name = "Heroe" };
        _hero.Setup(_run.Player, character.Id.Value);
        _hud.ResourceColor = ResourceColor(character.ResourceId);
        _ = PlayStoryAsync("inicio_expedicion", null);
        _hd.Hero = _hero;
        EnterRoom(plan.Start, null);
    }

    // ---------------------------------------------------------------- salas

    private void EnterRoom(GridPos cell, Direction? cameFrom)
    {
        var run = _run!;
        run.Current = cell;
        run.Visited.Add(cell);
        if (cameFrom is not null) run.Expedition.EnterRoom($"{run.Plan[cell].Depth + 1}-{run.Visited.Count}");
        var planned = run.Plan[cell];
        Vector2? spawnAt = null;
        if (cameFrom is { } dir)
        {
            var door = planned.Template.Door(dir.Opposite());
            spawnAt = RoomView.TileCenter(door.Entry.Step(dir)) + (door.Tiles.Count > 1 ? Half(dir) : Vector2.Zero);
        }
        BuildRoom(planned.Template, planned.Doors, run.ChestsOpened.Contains(cell), spawnAt);
        _passive.EnterRoom(this);

        if (!run.IsCleared(cell))
        {
            foreach (var spawn in planned.Spawns) SpawnEnemy(spawn.Family, spawn.Level, RoomView.TileCenter(spawn.Tile), false, null);
            if (planned.Type == RoomType.Boss && planned.Template.BossSpawn is { } bossTile)
            {
                var level = Math.Clamp(1 + planned.Depth * 3, 1, 60);
                var boss = SpawnEnemy(PrototypeContent.StagKing, level, RoomView.TileCenter(bossTile), true, null);
                _hud.Boss = boss;
                _hud.ShowBanner(Loc.T("ENEMY_REY_CIERVO"));
            }
            _room!.SetLocked(_room.Enemies.Count > 0);
        }
        if (planned.Type != RoomType.Boss) _hud.ShowBanner(Loc.T(planned.Template.Name));
    }

    private static Vector2 Half(Direction d) => d is Direction.North or Direction.South ? new Vector2(8, 0) : new Vector2(0, 8);

    private void BuildRoom(RoomTemplate template, IReadOnlySet<Direction> doors, bool chestOpened, Vector2? spawnAt)
    {
        _room?.QueueFree();
        _hud.Boss = null;
        _room = new RoomView { Name = "Sala" };
        _hd.Play.AddChild(_room);
        _room.Build(template, doors, chestOpened);
        var firstTime = _hero.GetParent() is null;
        if (_hero.GetParent() is { } parent) parent.RemoveChild(_hero);
        _room.Actors.AddChild(_hero);
        if (firstTime) _hd.Track(_hero);
        _hero.Position = spawnAt ?? RoomView.TileCenter(template.PlayerStart ?? template.Doors[0].Entry);
        _hero.Velocity = Vector2.Zero;
        _hd.ShowRoom(_room);
        FadeIn();
    }

    private EnemyNode SpawnEnemy(EnemyFamilyId familyId, int level, Vector2 at, bool boss, EnemyNode? summoner)
    {
        var family = _services.Content.GetFamily(familyId);
        var enemy = family.Spawn(Math.Clamp(level, family.Levels.Min, family.Levels.Max));
        var formIndex = family.Forms.ToList().IndexOf(enemy.Form);
        var node = new EnemyNode { Position = at, Summoner = summoner };
        node.Setup(this, enemy, _brains.Create(enemy.Form.BehaviourId, ++_spawnSeed), formIndex, boss);
        _room!.Enemies.Add(node);
        _room.Actors.AddChild(node);
        _hd.Track(node);
        return node;
    }

    private void TryLeaveRoom()
    {
        if (_transitioning || _inSanctuary || _room is null || _room.Locked || JustEntered) return;
        var tile = RoomView.TileOf(_hero.Position);
        foreach (var door in _room.Template.Doors.Where(d => _room.UsedDoors.Contains(d.Direction)))
        {
            if (!door.Tiles.Contains(tile)) continue;
            var dir = door.Direction;
            var moving = new Vector2(dir.Delta().X, dir.Delta().Y).Dot(_hero.Velocity) > 10;
            if (!moving) continue;
            _transitioning = true;
            FadeOut(() =>
            {
                EnterRoom(_run!.Current.Step(dir), dir);
                _transitioning = false;
            });
            return;
        }
    }

    // ---------------------------------------------------------------- bucle

    public override void _Process(double delta)
    {
        UpdateReticle();
        if (_overlay is not null) MenuSounds();
        if (_run is null || _room is null || _overlay is not null) return;
        var dt = (float)delta;
        _hud.BigMap = Input.IsActionPressed(InputSetup.Map);

        if (_run.Player.IsDead)
        {
            if (!_hero.Frozen) _ = HandleDeathAsync();
            return;
        }

        // El básico se repite mientras se mantiene el clic; su recarga marca el ritmo.
        if (Input.IsActionPressed(InputSetup.Basic) && _run.Basic is { } basic) UseAttack(basic, quiet: true);
        for (var slot = 0; slot < 4; slot++)
            if (Input.IsActionJustPressed($"attack_{slot + 1}") && _run.Loadout.Active[slot] is { } id) UseAttack(id);

        _passive.Tick(this, dt);
        CleanupDefeated();
        TryLeaveRoom();
        HandleInteract();
        HandleLantern(dt);
    }

    /// <summary>En juego el cursor es la mira; con un menú abierto vuelve el cursor normal.</summary>
    private void UpdateReticle()
    {
        var playing = _run is not null && _overlay is null && _hero is { Frozen: false } && !_run.Player.IsDead;
        Input.MouseMode = playing && !DevCapture.Active ? Input.MouseModeEnum.Hidden : Input.MouseModeEnum.Visible;
        _reticle.Visible = false;
        if (!playing)
        {
            _hd.SetAim(null);
            return;
        }
        // Mira en el suelo (GDD §10): bajo el puntero o, con mando, delante del Portador.
        _hd.SetAim(_hero.AimingWithStick || _hero.AimOverride is not null || _hero.AimPoint is null
            ? _hero.Position + _hero.Facing * 28
            : _hero.AimPoint);
    }

    private void CleanupDefeated()
    {
        var room = _room!;
        foreach (var enemy in room.Enemies.Where(e => e.Model.IsDefeated).ToList())
        {
            room.Enemies.Remove(enemy);
            _run!.Expedition.RecordEnemyDefeated();
            enemy.PlayDeath();
            Sfx.Play(enemy.IsBoss ? "rugido" : "muerte", -2);
            if (enemy.IsBoss) OnBossDefeated();
        }
        if (room.Locked && room.Enemies.Count == 0 && !_inSanctuary)
        {
            room.SetLocked(false);
            _run!.Cleared.Add(_run.Current);
            _run.Expedition.RecordRoomCleared();
            _hud.ShowBanner(Loc.T("ROOM_CLEARED"));
        }
    }

    private void HandleInteract()
    {
        var hint = "";
        if (_inSanctuary)
        {
            var mesa = _sanctuary.Chests[0];
            if (_hero.Position.DistanceTo(RoomView.TileCenter(mesa)) < 22)
            {
                hint = Loc.T("PROMPT_MESA");
                if (Input.IsActionJustPressed(InputSetup.Interact)) OpenLoadout();
            }
            else hint = Loc.T("PROMPT_BACK");
        }
        else if (_run!.Room.Type == RoomType.Treasure && !_run.ChestsOpened.Contains(_run.Current))
        {
            var chest = _run.Room.Template.Chests[0];
            if (_hero.Position.DistanceTo(RoomView.TileCenter(chest)) < 22)
            {
                hint = Loc.T("PROMPT_CHEST");
                if (Input.IsActionJustPressed(InputSetup.Interact))
                {
                    _run.ChestsOpened.Add(_run.Current);
                    _room!.OpenChest(chest);
                    Sfx.Play("cofre", -2, 0);
                    _run.Player.Heal(_run.Player.MaxHalfHearts);
                    Popup(Loc.T("CHEST_REWARD"), RoomView.TileCenter(chest), UiStyle.Gold);
                }
            }
        }
        _hud.Hint = hint;
        _lastHint = hint;
    }

    private void HandleLantern(float dt)
    {
        var canUse = !_inSanctuary && _run!.IsCleared(_run.Current) && _run.Room.Type != RoomType.Boss;
        if (_inSanctuary && Input.IsActionJustPressed(InputSetup.Lantern))
        {
            LeaveSanctuary();
            return;
        }
        _lanternHold = canUse && Input.IsActionPressed(InputSetup.Lantern) ? _lanternHold + dt : 0;
        _hud.SanctuaryHold = Math.Clamp(_lanternHold / SanctuaryHoldSeconds, 0, 1);
        if (_lanternHold >= SanctuaryHoldSeconds)
        {
            _lanternHold = 0;
            _hud.SanctuaryHold = 0;
            EnterSanctuary();
        }
    }

    // ---------------------------------------------------------------- combate

    private void UseAttack(AttackId id, bool quiet = false)
    {
        var run = _run!;
        var definition = _services.Content.GetAttack(id);
        var attack = new DataDrivenAttack(definition);
        if (!run.Player.Use(attack))
        {
            if (!quiet && !run.Player.Resource.CanAfford(attack.Cost))
                Popup(Loc.T("NO_RESOURCE", Loc.T(_character.ResourceName)), _hero.Position + new Vector2(0, -16), UiStyle.Muted);
            return;
        }
        // La Corrupción de Hollow al máximo multiplica el daño de todo lo que lanza.
        var hit = attack.Resolve(new AttackContext(run.Player.Resource.PowerMultiplier));
        var visual = AttackVisuals.For(id);
        _hero.PlayAttack(cast: visual.Shape is AttackShape.Nova or AttackShape.Self
            || (visual.Shape == AttackShape.Projectile && definition.Type is not (DamageType.Slash or DamageType.Pierce or DamageType.Impact)));
        Sfx.Play(SoundFor(definition.Type), definition.IsBasic ? -6 : -2);
        if (visual.Shape == AttackShape.Projectile) Sfx.Play("proyectil", -10);
        var effect = AbilityEffects.For(definition.Effect);
        var use = new AbilityUse(this, definition, hit, _hero.Facing, visual);
        effect.Before(use);
        var facing = _hero.Facing;
        var origin = _hero.Position;
        var color = UiStyle.For(definition.Type);

        switch (visual.Shape)
        {
            case AttackShape.Self:
                break;
            case AttackShape.Projectile:
                ShootHeroProjectile(definition, hit, origin + facing * 6, facing);
                break;
            case AttackShape.Nova:
                _room!.Effects.AddChild(new SwingFx(visual.Shape, visual.Range, 0, color) { Position = origin });
                foreach (var e in _room.Enemies.ToList())
                    if (e.Position.DistanceTo(origin) <= visual.Range + e.Radius) StrikeEnemy(e, effect.ModifyHit(e, hit), origin);
                if (definition.Type == DamageType.Fire) BurnAround(origin, visual.Range);
                break;
            default:
                _room!.Effects.AddChild(new SwingFx(visual.Shape, visual.Range, facing.Angle(), color) { Position = origin });
                var cos = MathF.Cos(Mathf.DegToRad(visual.HalfAngleDegrees));
                foreach (var e in _room.Enemies.ToList())
                {
                    var to = e.Position - origin;
                    if (to.Length() > visual.Range + e.Radius) continue;
                    if (to.Length() > 6 && facing.Dot(to.Normalized()) < cos) continue;
                    StrikeEnemy(e, effect.ModifyHit(e, hit), origin);
                }
                if (definition.Type == DamageType.Fire) BurnAround(origin + facing * visual.Range * 0.6f, visual.Range * 0.6f);
                break;
        }
        effect.After(use);
    }

    /// <summary>El Fuego quema el musgo y las nubes de Vacío de la zona.</summary>
    private void BurnAround(Vector2 center, float radius)
    {
        _room!.BurnMoss(center, radius);
        foreach (var cloud in _room.Effects.GetChildren().OfType<SporeCloudNode>())
            if (cloud.Position.DistanceTo(center) < radius * 1.15f + cloud.Radius) cloud.Burn();
    }

    public void StrikeArea(Vector2 center, float radius, Hit hit, Color color)
    {
        _room!.Effects.AddChild(new SwingFx(AttackShape.Nova, radius, 0, color) { Position = center });
        foreach (var e in _room.Enemies.ToList())
            if (e.Position.DistanceTo(center) <= radius + e.Radius) StrikeEnemy(e, hit, center);
    }

    public void ShootHeroProjectile(AttackDefinition attack, Hit hit, Vector2 from, Vector2 direction)
    {
        _room!.Effects.AddChild(new PlayerProjectile(this, attack, hit, direction, AttackVisuals.For(attack.Id)) { Position = from });
    }

    public bool TryAbsorbProjectile() => _passive.TryAbsorbProjectile(this);

    /// <summary>Sonidos de los menús y diálogos: mover la selección y aceptar.</summary>
    private static void MenuSounds()
    {
        if (Input.IsActionJustPressed(InputSetup.Up) || Input.IsActionJustPressed(InputSetup.Down)
            || Input.IsActionJustPressed(InputSetup.Left) || Input.IsActionJustPressed(InputSetup.Right))
            Sfx.Play("ui_mover", -10, 0.02f);
        if (Input.IsActionJustPressed(InputSetup.Interact)) Sfx.Play("ui_aceptar", -8, 0);
    }

    /// <summary>Sonido de una habilidad según su tipo de daño.</summary>
    private static string SoundFor(DamageType type) => type switch
    {
        DamageType.Fire => "fuego",
        DamageType.Frost => "hielo",
        DamageType.Lightning => "rayo",
        DamageType.Light => "hechizo",
        DamageType.Poison => "vacio",
        _ => "tajo",
    };

    private static Color ResourceColor(string resourceId) => resourceId switch
    {
        "egida" => new Color("6AE8FF"),
        "mana_cristalino" => new Color("8AA8FF"),
        "corrupcion" => new Color("B07AFF"),
        "impulso" => new Color("FFE45C"),
        "ascuas" => new Color("FF8A2A"),
        _ => new Color("FFD58A"),
    };

    public void StrikeEnemy(EnemyNode enemy, Hit hit, Vector2 from)
    {
        if (enemy.Model.IsDefeated) return;
        var critical = Critical.Is(enemy.Model);
        hit = _passive.BeforeStrike(enemy, hit, critical);
        var result = _combat.Strike(hit, enemy.Model, enemy.Brain,
            new Vec2(from.X, from.Y), new Vec2(enemy.Position.X, enemy.Position.Y), _world.Definition.Affinity);
        enemy.Flash();
        var at = enemy.Position + new Vector2(0, -enemy.Radius - 8);
        if (result.Reflected) Popup(Loc.T("REFLECTED"), at, UiStyle.Muted);
        else if (result.Outcome.Nullified) Popup(Loc.T("IMMATERIAL"), at, UiStyle.Muted);
        else Popup(result.Outcome.DamageDealt.ToString(), at, result.Outcome.DamageDealt == 0 ? UiStyle.Muted : UiStyle.Ink);
        if (result.Outcome.GuardBroken)
        {
            Popup(Loc.T("GUARD_BROKEN"), at + new Vector2(0, -10), UiStyle.Gold);
            _run!.Expedition.RecordGuardBroken();
        }
        if (result.Outcome.Combo is { } combo) Popup(UiStyle.Name(combo), at + new Vector2(0, -20), new Color("FFE45C"));
        foreach (var action in result.DeathActions) Execute(action, enemy);
        if (result.Outcome.DamageDealt > 0) _run!.Player.Resource.OnDealtHit(critical);
        Sfx.Play(result.Reflected || result.Outcome.DamageDealt < hit.Damage / 2 ? "golpe_duro" : "golpe", -4, 0.12f);
        if (critical && result.Outcome.DamageDealt > 0) Popup(Loc.T("CRITICAL"), at + new Vector2(0, -30), UiStyle.Gold);
        _passive.AfterStrike(this, enemy, result.Outcome.DamageDealt);
        var knock = (enemy.Position - from).Normalized() * (enemy.IsBoss ? 2 : 6);
        enemy.Position += knock;
    }

    public void Execute(EnemyAction action, EnemyNode source)
    {
        var room = _room!;
        switch (action)
        {
            case FireProjectile p:
                room.Effects.AddChild(new EnemyProjectile(this, new Vector2(p.Direction.X, p.Direction.Y), p.Speed, p.HalfHearts, p.Type)
                    { Position = source.Position });
                break;
            case SporeCloud c:
                Sfx.Play("estallido", -4);
                room.Effects.AddChild(new SporeCloudNode(this, c.Radius, c.Duration, c.HalfHeartsPerSecond) { Position = new Vector2(c.At.X, c.At.Y) });
                break;
            case RootSpikes r:
                room.Effects.AddChild(new RootSpikesNode(this, r.Delay, r.Radius, r.HalfHearts) { Position = new Vector2(r.At.X, r.At.Y) });
                break;
            case SpawnMinions m:
                for (var i = 0; i < m.Count; i++)
                {
                    var offset = Vector2.FromAngle(i * MathF.Tau / m.Count + (float)GD.RandRange(0, 1)) * 20;
                    SpawnEnemy(m.Family, m.Level, source.Position + offset, false, source);
                }
                room.SetLocked(true);
                break;
            case BossPhaseChanged phase:
                Sfx.Play("rugido", 0, 0.02f);
                room.SetRunesLit(phase.Phase == 2);
                _hud.ShowBanner(Loc.T(phase.Phase == 2 ? "BOSS_RUNES" : "BOSS_HEART"));
                break;
        }
    }

    public void HurtPlayer(int halfHearts)
    {
        var player = _run!.Player;
        var warded = player.HasWard;
        if (!player.TakeHit(halfHearts))
        {
            if (warded && !player.HasWard) Popup(Loc.T("BLOCKED"), _hero.Position + new Vector2(0, -14), new Color("FF9A3A"));
        }
        else
        {
            _hero.PlayHurt();
            Sfx.Play("herido", -3);
            Popup($"-{halfHearts}", _hero.Position + new Vector2(0, -14), UiStyle.Danger);
            _hd.Shake(1f);
        }
    }

    public void Popup(string text, Vector2 at, Color color)
    {
        _room?.Effects.AddChild(new FloatingText(text, color) { Position = at });
    }

    private void OnBossDefeated()
    {
        _run!.BossDefeated = true;
        _room!.SetRunesLit(false);
        _ = PlayStoryAsync("jefe_vencido", () =>
        {
            var victory = new VictoryOverlay();
            victory.Continue += () =>
            {
                victory.QueueFree();
                _overlay = null;
            };
            ShowOverlay(victory);
        });
    }

    // ---------------------------------------------------------------- historia

    /// <summary>Solo para pruebas (--zoom): acerca o aleja la cámara.</summary>
    public void DebugZoom(float zoom) => _hd.Zoom = zoom;

    /// <summary>Solo para pruebas (--galeria): todos los modelos 3D en fila.</summary>
    public void DebugGallery(string which)
    {
        string[] creatures = [.. new[] { "fatuo", "escarabajo", "corteza", "jabali", "buho", "oso" }.SelectMany(f => new[] { $"{f}_1", $"{f}_2", $"{f}_3" })];
        string[] heroes = ["aegis", "selene", "hollow", "wren", "ash"];
        _hd.ShowGallery(which switch
        {
            "heroes" => heroes,
            "criaturas" => creatures,
            _ => [.. heroes, "rey_ciervo", .. creatures],
        });
    }

    /// <summary>Solo para pruebas (--dialogo=id): pone un diálogo concreto aunque ya se haya visto.</summary>
    public void DebugDialogue(string id)
    {
        var portrait = GD.Load<Texture2D>($"res://art/heroes/{_character.Id.Value}.png");
        var overlay = new DialogueOverlay(new Domain.Dialogues.DialogueRunner(_services.Story.All, id), _character.Name, portrait);
        overlay.Finished += _ =>
        {
            overlay.QueueFree();
            _overlay = null;
        };
        ShowOverlay(overlay);
    }

    /// <summary>
    /// Pone el diálogo que toque en ese momento (si aún no se ha visto) y, al acabar, sigue con <paramref name="then"/>.
    /// El Portador no se mueve mientras se habla.
    /// </summary>
    private async Task PlayStoryAsync(string trigger, Action? then)
    {
        var story = _services.Story;
        var dialogue = await story.NextForAsync(trigger);
        if (dialogue is null)
        {
            then?.Invoke();
            return;
        }
        _hero.Frozen = true;
        var portrait = GD.Load<Texture2D>($"res://art/heroes/{_character.Id.Value}.png");
        var overlay = new DialogueOverlay(new Domain.Dialogues.DialogueRunner(story.All, dialogue.Id), _character.Name, portrait);
        overlay.Finished += async seen =>
        {
            overlay.QueueFree();
            if (_overlay == overlay) _overlay = null;
            _hero.Frozen = false;
            await story.MarkSeenAsync(seen);
            then?.Invoke();
        };
        ShowOverlay(overlay);
    }

    // ---------------------------------------------------------------- santuario

    private void EnterSanctuary()
    {
        _transitioning = true;
        FadeOut(() =>
        {
            _returnCell = _run!.Current;
            _returnPosition = _hero.Position;
            _inSanctuary = true;
            BuildRoom(_sanctuary, new HashSet<Direction>(), false, null);
            _room!.OpenChest(_sanctuary.Chests[0]);
            _hud.ShowBanner(Loc.T("SANCTUARY_BANNER", Loc.T(_sanctuary.Name)));
            _transitioning = false;
        });
    }

    private void LeaveSanctuary()
    {
        _transitioning = true;
        FadeOut(() =>
        {
            _inSanctuary = false;
            var planned = _run!.Plan[_returnCell];
            BuildRoom(planned.Template, planned.Doors, _run.ChestsOpened.Contains(_returnCell), _returnPosition);
            _transitioning = false;
        });
    }

    private void OpenLoadout()
    {
        var overlay = new LoadoutOverlay(_services.EquipAttack, _services.Content, _run!.Loadout, _run.Learned, _worldId);
        overlay.Closed += () =>
        {
            overlay.QueueFree();
            _overlay = null;
            _hero.Frozen = false;
        };
        _hero.Frozen = true;
        ShowOverlay(overlay);
    }

    // ---------------------------------------------------------------- muerte y pago

    private async Task HandleDeathAsync()
    {
        _hero.Frozen = true;
        var killer = _room!.Enemies.OrderBy(e => e.Position.DistanceTo(_hero.Position)).FirstOrDefault();
        var name = killer?.Model.Name ?? "WORLD_BOSQUE";
        var level = killer?.Model.Level ?? 1;
        try
        {
            var result = await _services.ResolveDeath.ExecuteAsync(_run!.Expedition, name, level);
            if (!result.IsSuccess) return;
            var hint = killer is null ? "" : HintFor(killer.Model.Form.BehaviourId, _runSeed, level);
            var overlay = new DeathOverlay(result.Value!, hint);
            var screen = result.Value!;
            overlay.PayRequested += async newSeed => await PayAndContinueAsync(overlay, screen.HasUnusedTicket, newSeed, screen.Seed);
            ShowOverlay(overlay);
        }
        catch (Exception e)
        {
            GD.PushError(e.ToString());
        }
    }

    /// <summary>
    /// Pago desde el menú de muerte. Con «Reiniciar semilla» se genera un mapa nuevo tras pagar;
    /// en los dos casos se vuelve a elegir Portador y se empieza desde cero.
    /// </summary>
    private async Task PayAndContinueAsync(PaymentOverlay overlay, bool hasTicket, bool newSeed, int seed)
    {
        overlay.Busy = true;
        overlay.Status = Loc.T("STATUS_STORE");
        if (!hasTicket)
        {
            var paid = await _services.PurchaseExpedition.ExecuteAsync();
            if (!paid.IsSuccess)
            {
                overlay.Status = Loc.T(paid.Error ?? "ERROR_PAYMENT_INCOMPLETE");
                overlay.Busy = false;
                return;
            }
        }
        if (newSeed)
        {
            var rerolled = await _services.RerollSeed.ExecuteAsync();
            if (!rerolled.IsSuccess)
            {
                overlay.Status = Loc.T(rerolled.Error ?? "");
                overlay.Busy = false;
                return;
            }
            seed = rerolled.Value;
        }
        ShowCharacterSelect(seed);
    }

    // Cada criatura tiene dos formas de vencerla (D-023); la pista enseña una u otra, según la semilla y el nivel.
    // Clave de las pistas de cada criatura: HINT_<CRIATURA>_1 y _2 (dos formas de vencerla, D-023).
    private static readonly Dictionary<string, string> Hints = new()
    {
        ["explota_al_morir"] = "HINT_FATUO",
        ["voltear_para_exponer"] = "HINT_ESCARABAJO",
        ["bloquea_de_frente"] = "HINT_CORTEZA",
        ["embiste"] = "HINT_JABALI",
        ["runa_refleja"] = "HINT_BUHO",
        ["regenera_en_moho"] = "HINT_OSO",
        ["rey_ciervo"] = "HINT_REY_CIERVO",
    };

    /// <summary>Clave de una de las dos pistas, elegida por la semilla y el nivel (siempre la misma para esa muerte).</summary>
    private static string HintFor(string behaviour, int seed, int level) =>
        Hints.TryGetValue(behaviour, out var prefix) ? $"{prefix}_{(uint)(seed * 31 + level) % 2 + 1}" : "";

    // ---------------------------------------------------------------- desarrollo

    /// <summary>Solo para pruebas: salta a la arena del jefe, al tesoro o al Santuario.</summary>
    public void DebugGoTo(string where)
    {
        if (_run is null || _transitioning) return;
        if (where.StartsWith("sala:"))
        {
            var template = _templates.First(t => t.Id == where[5..]);
            BuildRoom(template, template.DoorDirections, false, null);
            _room!.SetLocked(false);
            return;
        }
        if (where == "santuario")
        {
            _run.Cleared.Add(_run.Current);
            _room!.SetLocked(false);
            EnterSanctuary();
            return;
        }
        var type = where == "jefe" ? RoomType.Boss : RoomType.Treasure;
        var target = _run.Plan.Rooms.Values.First(r => r.Type == type);
        var dir = target.Doors.First();
        FadeOut(() => EnterRoom(target.Cell, dir.Opposite()));
    }

    /// <summary>Solo para pruebas: recupera la vida cada fotograma.</summary>
    public bool DebugGodMode { get; set; }

    public override void _PhysicsProcess(double delta)
    {
        if (DebugGodMode) _run?.Player.Heal(99);
    }

    public void DebugOpenLoadout() => OpenLoadout();

    /// <summary>Solo para pruebas: mata al Portador para probar la muerte y el pago.</summary>
    public void DebugKill()
    {
        DebugGodMode = false;
        _run?.Player.TakeHit(999);
    }

    // ---------------------------------------------------------------- utilidades

    private void ShowOverlay(Overlay overlay)
    {
        if (_overlay is not null && _overlay != overlay) _overlay.QueueFree();
        _overlay = overlay;
        _ui.AddChild(overlay);
        _ui.MoveChild(_fade, -1);
    }

    private void FadeOut(Action then)
    {
        _hero.Frozen = true;
        _fadeTween?.Kill();
        _fadeTween = CreateTween();
        _fadeTween.TweenProperty(_fade, "color:a", 1f, 0.18f);
        _fadeTween.TweenCallback(Callable.From(then));
    }

    private void FadeIn()
    {
        _hero.Frozen = false;
        _enteredAt = Time.GetTicksMsec() / 1000.0;
        // Se crea en el siguiente fotograma para no competir con el fundido que acaba de llamar a este método.
        Callable.From(() =>
        {
            _fadeTween?.Kill();
            _fadeTween = CreateTween();
            _fadeTween.TweenProperty(_fade, "color:a", 0f, 0.25f);
        }).CallDeferred();
    }

    /// <summary>Recién entrado en una sala no se puede salir: evita idas y venidas por la misma puerta.</summary>
    private bool JustEntered => Time.GetTicksMsec() / 1000.0 - _enteredAt < 0.5;
}

/// <summary>Atajo de lectura para los datos del mundo actual.</summary>
public sealed record WorldDefinitionView(WorldDefinition Definition);
