using Godot;
using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.UseCases;
using LaUltimaLlama.Infrastructure.Content;
using LaUltimaLlama.Infrastructure.Events;
using LaUltimaLlama.Infrastructure.Persistence;
using LaUltimaLlama.Infrastructure.Purchases;

namespace LaUltimaLlama.Game.Composition;

/// <summary>Servicios ya montados que usa la capa de presentación.</summary>
public sealed record GameServices(
    IContentCatalog Content,
    IPurchaseService Purchases,
    IEventBus Events,
    EquipAttack EquipAttack,
    StartExpedition StartExpedition,
    ResumeExpedition ResumeExpedition,
    ResolveDeath ResolveDeath,
    PurchaseExpedition PurchaseExpedition);

/// <summary>
/// Raíz de composición: el único sitio que conoce las implementaciones concretas.
/// Elige la tienda según la plataforma y conecta todo al arrancar (autoload de Godot).
/// </summary>
public partial class CompositionRoot : Node
{
    public static GameServices Services { get; private set; } = null!;

    public override void _EnterTree()
    {
        var saves = new JsonSaveRepository(ProjectSettings.GlobalizePath("user://saves"));
        var purchases = CreatePurchaseService();
        var issuer = new FakeTicketIssuer(); // TODO: cliente HTTP del servidor de tickets
        var content = new PrototypeContent(); // TODO: GodotContentCatalog cuando estén los .tres
        var events = new InMemoryEventBus();
        var clock = new SystemClock();

        Services = new GameServices(
            content,
            purchases,
            events,
            new EquipAttack(content),
            new StartExpedition(saves, issuer, content, clock),
            new ResumeExpedition(saves),
            new ResolveDeath(saves, purchases, events, clock),
            new PurchaseExpedition(purchases, issuer, saves));
    }

    private static IPurchaseService CreatePurchaseService()
    {
        if (OS.HasFeature("editor") || OS.IsDebugBuild()) return new FakePurchaseService();
        return OS.GetName() switch
        {
            "Android" => new GooglePlayPurchaseService(),
            "iOS" => new AppStorePurchaseService(),
            _ => new SteamPurchaseService(),
        };
    }
}
