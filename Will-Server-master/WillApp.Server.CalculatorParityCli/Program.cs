using System.Text.Json;
using System.Text.Json.Serialization;
using WillApp.Server.Calculator;
using WillApp.Server.DataAccess.Recovery;

// Offline parity CLI for Gate 5B2C. Reads one EstateCalculatorInput as JSON from stdin, runs it
// through the exact same EstateCalculatorEngine.Calculate the server uses, and writes the
// resulting EstateCalculatorOutput as JSON to stdout. The Excel-COM parity harness
// (RECOVERY_GATE5B2C/06_excel_com_parity_harness.ps1) shells out to this for each synthetic
// scenario and diffs its output against the live workbook's recalculated cell values. Uses the
// static EstateCalculatorRulesetV1Catalog directly (no database) -- it is the same data
// RecoveryDatabaseBootstrap seeds into Postgres, so this is a faithful, fast, offline comparison.

var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
{
    Converters = { new JsonStringEnumConverter() }
};

// PowerShell's pipe-to-native-process encoding can prepend a literal UTF-8 BOM character to
// stdin; strip it before parsing (System.Text.Json does not tolerate a leading BOM in a string).
var stdin = Console.In.ReadToEnd().TrimStart('﻿');
var input = JsonSerializer.Deserialize<EstateCalculatorInput>(stdin, options)
    ?? throw new InvalidOperationException("Could not deserialize EstateCalculatorInput from stdin.");

var ruleset = EstateCalculatorRulesetV1Catalog.ToSnapshot();
var output = EstateCalculatorEngine.Calculate(input, ruleset);

Console.WriteLine(JsonSerializer.Serialize(output, options));
