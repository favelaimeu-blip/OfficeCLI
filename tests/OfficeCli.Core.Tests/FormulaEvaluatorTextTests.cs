// Copyright 2026 OfficeCLI (https://OfficeCLI.AI)
// SPDX-License-Identifier: Apache-2.0

using OfficeCli.Core;

namespace OfficeCli.Core.Tests;

public sealed class FormulaEvaluatorTextTests
{
    [Theory]
    [InlineData("  alpha   beta  ", "alpha beta")]
    [InlineData("\talpha\t", "\talpha\t")]
    [InlineData("\r\nalpha\n\r", "\r\nalpha\n\r")]
    [InlineData("  alpha\t  beta\n  gamma  ", "alpha\t beta\n gamma")]
    [InlineData("\u00A0 alpha \u00A0", "\u00A0 alpha \u00A0")]
    public void TrimExcelText_OnlyNormalizesAsciiSpaces(string input, string expected)
    {
        Assert.Equal(expected, FormulaEvaluator.TrimExcelText(input));
    }
}
