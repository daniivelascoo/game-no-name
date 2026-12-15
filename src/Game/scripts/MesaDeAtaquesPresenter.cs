using Godot;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Composition;

namespace LaUltimaLlama.Game.Scripts;

/// <summary>
/// Presentación de la Mesa de Ataques. Solo lee controles y pinta: las reglas (huecos, intercambio, avisos)
/// están en el dominio y en el caso de uso EquipAttack.
/// </summary>
public partial class MesaDeAtaquesPresenter : Control
{
    [Export] public Godot.Collections.Array<Button> SlotButtons { get; set; } = [];
    [Export] public Label? AdviceLabel { get; set; }

    private readonly Loadout _loadout = new();
    private int _selectedSlot;

    // TODO: leer de la Orden guardada (ataques aprendidos del Portador) y del mundo actual.
    private IReadOnlySet<AttackId> _learned = new HashSet<AttackId>();
    private WorldId _world = new("bosque");

    public override void _Ready()
    {
        for (var i = 0; i < SlotButtons.Count; i++)
        {
            var slot = i;
            SlotButtons[i].Pressed += () => _selectedSlot = slot;
        }
        Refresh();
    }

    /// <summary>Lo llama cada botón de la lista de ataques aprendidos.</summary>
    public void OnLearnedAttackPressed(string attackId)
    {
        var result = CompositionRoot.Services.EquipAttack.Execute(
            _loadout, _selectedSlot, new AttackId(attackId), _learned, _world);
        if (!result.IsSuccess)
        {
            if (AdviceLabel is not null) AdviceLabel.Text = result.Error ?? "";
            return;
        }
        Refresh();
    }

    private void Refresh()
    {
        var view = CompositionRoot.Services.EquipAttack.Describe(_loadout, _world);
        for (var i = 0; i < SlotButtons.Count && i < view.Active.Count; i++)
        {
            SlotButtons[i].Text = view.Active[i] is { } id
                ? CompositionRoot.Services.Content.GetAttack(id).Name
                : "Vacío";
        }
        if (AdviceLabel is not null)
        {
            AdviceLabel.Text = view.Advice.Count == 0
                ? "Tu configuración cubre las debilidades conocidas del mundo."
                : string.Join("\n", view.Advice.Select(a => "⚠ " + a.Message));
        }
    }
}
