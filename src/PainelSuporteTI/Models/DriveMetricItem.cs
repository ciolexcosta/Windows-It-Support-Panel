namespace PainelSuporteTI.Models;

/// <summary>
/// [PT-BR] Representa os dados de telemetria de uma unidade de disco/particao (ex.: C:, D:, G:).
/// [EN]    Represents telemetry metrics of a disk volume/partition (e.g., C:, D:, G:).
/// </summary>
public class DriveMetricItem
{
    /// <summary>
    /// [PT-BR] Letra da unidade (ex.: "C:", "D:").
    /// [EN]    Drive letter (e.g., "C:", "D:").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Nome/Rotulo do volume atribuido pelo usuario (ex.: "king", "Grande", "Windows").
    /// [EN]    Volume label assigned by user (e.g., "king", "Grande", "Windows").
    /// </summary>
    public string VolumeLabel { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Capacidade total da unidade em gigabytes (GB).
    /// [EN]    Total volume capacity in gigabytes (GB).
    /// </summary>
    public double TotalGb { get; set; }

    /// <summary>
    /// [PT-BR] Quantidade de espaco livre disponivel em gigabytes (GB).
    /// [EN]    Available free space in gigabytes (GB).
    /// </summary>
    public double FreeGb { get; set; }

    /// <summary>
    /// [PT-BR] Quantidade de espaco atualmente ocupado em gigabytes (GB).
    /// [EN]    Currently consumed storage space in gigabytes (GB).
    /// </summary>
    public double UsedGb { get; set; }

    /// <summary>
    /// [PT-BR] Percentual de espaco em disco ocupado (0 a 100).
    /// [EN]    Percentage of used disk space (0 to 100).
    /// </summary>
    public double UsedPercent { get; set; }

    /// <summary>
    /// [PT-BR] Resumo formatado com letra, rotulo e espaco (ex.: "C: [Windows] 240 GB / 500 GB").
    /// [EN]    Formatted display string containing drive letter, label, and storage figures.
    /// </summary>
    public string DisplaySummary => string.IsNullOrWhiteSpace(VolumeLabel)
        ? $"{Name}  {UsedGb:N0} GB / {TotalGb:N0} GB"
        : $"{Name} [{VolumeLabel}]  {UsedGb:N0} GB / {TotalGb:N0} GB";
}
