// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class KeyRush : ModuleRules
{
	public KeyRush(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"KeyRush",
			"KeyRush/Variant_Platforming",
			"KeyRush/Variant_Platforming/Animation",
			"KeyRush/Variant_Combat",
			"KeyRush/Variant_Combat/AI",
			"KeyRush/Variant_Combat/Animation",
			"KeyRush/Variant_Combat/Gameplay",
			"KeyRush/Variant_Combat/Interfaces",
			"KeyRush/Variant_Combat/UI",
			"KeyRush/Variant_SideScrolling",
			"KeyRush/Variant_SideScrolling/AI",
			"KeyRush/Variant_SideScrolling/Gameplay",
			"KeyRush/Variant_SideScrolling/Interfaces",
			"KeyRush/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
