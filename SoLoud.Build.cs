using Kbt.Rules;

/* The SoLoud library, built by KBT.
 *
 * Kine still reads project.json in the same repository. KBT reads this file
 * instead, so the two tools describe the same library in the form each one
 * understands. */
public sealed class SoLoud : ModuleRules
{
	public SoLoud(TargetInfo target) : base(target)
	{
		Type = ModuleType.StaticLibrary;
		CppStandard = CppStandard.Cpp17;
		Name = "soloud";

		SourceDirectories.Add("src");
		PublicIncludeDirectories.Add("src");

		/* miniaudio for a real device, null for tests. Without one of these
		 * the backend selection fails at compile time. */
		PublicDefines.Add("WITH_MINIAUDIO");
		PublicDefines.Add("WITH_NULL");

		PublicDefines.Add(target.IsDebug ? "_DEBUG" : "NDEBUG");

		PrivateCompileOptions.Add("-Wall");
		PrivateCompileOptions.Add("-Wno-unused-parameter");

		if (target.Platform == TargetPlatform.Linux)
		{
			/* miniaudio reaches dlopen and the maths library on Linux. */
			SystemLibraries.AddRange(["m", "dl", "pthread"]);
		}
	}
}
