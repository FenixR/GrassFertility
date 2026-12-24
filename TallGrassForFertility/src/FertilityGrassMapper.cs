using System;

namespace TallGrassForFertility;

public static class FertilityGrassMapper
{
    private static readonly string[] StageOrder =
    [
        "veryshort",
        "short",
        "mediumshort",
        "medium",
        "tall",
        "verytall",
    ];

    public static bool TryGetTargetStage(string? soilBlockCode, Func<double> nextDouble, out string stage)
    {
        stage = string.Empty;

        if (!TryExtractSoilFertility(soilBlockCode, out string fertility))
        {
            return false;
        }

        switch (fertility)
        {
            case "verylow":
                stage = "veryshort";
                return true;
            case "low":
                stage = "short";
                return true;
            case "medium":
                stage = "medium";
                return true;
            case "compost":
                stage = nextDouble() < 0.5 ? "tall" : "verytall";
                return true;
            case "high":
                stage = "verytall";
                return true;
            default:
                return false;
        }
    }

    public static bool TryGetMaxStage(string? soilBlockCode, out string maxStage)
    {
        maxStage = string.Empty;

        if (!TryExtractSoilFertility(soilBlockCode, out string fertility))
        {
            return false;
        }

        switch (fertility)
        {
            case "verylow":
                maxStage = "veryshort";
                return true;
            case "low":
                maxStage = "short";
                return true;
            case "medium":
                maxStage = "medium";
                return true;
            case "compost":
            case "high":
                maxStage = "verytall";
                return true;
            default:
                return false;
        }
    }

    public static bool TryCapStage(string? soilBlockCode, string? currentStage, out string cappedStage)
    {
        cappedStage = string.Empty;

        if (string.IsNullOrEmpty(currentStage) || !TryGetMaxStage(soilBlockCode, out string maxStage))
        {
            return false;
        }

        int currentRank = GetStageRank(currentStage);
        int maxRank = GetStageRank(maxStage);

        if (currentRank < 0 || maxRank < 0 || currentRank <= maxRank)
        {
            return false;
        }

        cappedStage = maxStage;
        return true;
    }

    public static string BuildTallGrassCode(string domain, string stage, string cover)
    {
        string safeDomain = string.IsNullOrEmpty(domain) ? "game" : domain;
        string safeCover = string.IsNullOrEmpty(cover) ? "free" : cover;
        return $"{safeDomain}:tallgrass-{stage}-{safeCover}";
    }

    private static bool TryExtractSoilFertility(string? soilBlockCode, out string fertility)
    {
        fertility = string.Empty;

        if (string.IsNullOrEmpty(soilBlockCode))
        {
            return false;
        }

        // Strip optional domain prefix (e.g. "game:soil-low-normal" -> "soil-low-normal").
        int colonIndex = soilBlockCode.IndexOf(':');
        ReadOnlySpan<char> path = colonIndex >= 0
            ? soilBlockCode.AsSpan(colonIndex + 1)
            : soilBlockCode.AsSpan();

        if (!path.StartsWith("soil-", StringComparison.Ordinal))
        {
            return false;
        }

        ReadOnlySpan<char> remainder = path.Slice(5);
        int dashIndex = remainder.IndexOf('-');
        fertility = dashIndex >= 0
            ? remainder.Slice(0, dashIndex).ToString()
            : remainder.ToString();

        return fertility.Length > 0;
    }

    private static int GetStageRank(string stage)
    {
        for (int i = 0; i < StageOrder.Length; i++)
        {
            if (string.Equals(StageOrder[i], stage, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }
}
