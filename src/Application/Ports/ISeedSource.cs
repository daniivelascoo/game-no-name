namespace LaUltimaLlama.Application.Ports;

/// <summary>De dónde salen las semillas nuevas del mapa. Las pruebas usan una fija.</summary>
public interface ISeedSource
{
    int NewSeed();
}
