using Kbt.Rules;

/* The smoke test: the engine starts, plays a generated tone and shuts down
 * on the null backend, so it needs no audio hardware. */
public sealed class SoLoudSmokeTarget : TargetRules
{
	public SoLoudSmokeTarget(TargetInfo target) : base(target)
	{
		Type = TargetType.Test;
		OutputName = "soloud_smoke";
		Modules.Add("SoLoud");
		TestSources.Add("tests/smoke.cpp");
		TestGroup = "audio";
		LinkOptions.Add("-lm");
	}
}

/* The mix benchmark is a measurement, not a gate, so it is a program and not
 * a test. It never runs as part of a test matrix. */
public sealed class SoLoudMixBenchmarkTarget : TargetRules
{
	public SoLoudMixBenchmarkTarget(TargetInfo target) : base(target)
	{
		Type = TargetType.Benchmark;
		OutputName = "soloud_mix_benchmark";
		Modules.Add("SoLoud");
		TestSources.Add("benchmarks/mix.cpp");
		LinkOptions.Add("-lm");
	}
}

/* Device enumeration and recovery against a real output. It is a program
 * because it needs audio hardware and must never run unattended. */
public sealed class SoLoudDeviceSmokeTarget : TargetRules
{
	public SoLoudDeviceSmokeTarget(TargetInfo target) : base(target)
	{
		Type = TargetType.Program;
		OutputName = "soloud_miniaudio_device_smoke";
		Modules.Add("SoLoud");
		TestSources.Add("tests/miniaudio_device_smoke.cpp");
		LinkOptions.Add("-lm");
	}
}

/* Fallback order, exercised without hardware. A real test. */
public sealed class SoLoudRecoveryPolicyTarget : TargetRules
{
	public SoLoudRecoveryPolicyTarget(TargetInfo target) : base(target)
	{
		Type = TargetType.Test;
		OutputName = "soloud_miniaudio_recovery_policy";
		Modules.Add("SoLoud");
		TestSources.Add("tests/miniaudio_recovery_policy.cpp");
		TestGroup = "audio";
		LinkOptions.Add("-lm");
	}
}
