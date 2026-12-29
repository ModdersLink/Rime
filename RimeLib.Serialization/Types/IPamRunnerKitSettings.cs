///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PamRunnerKitSettings, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// Default of SystemSettings.Name: "PamRunnerKits" in Pamplona.<br/>
	/// </remarks>
	public interface IPamRunnerKitSettings :
		ISystemSettings
	{
		/// <remarks>
		/// KitDefinitions: 'PamRunnerKitDefinitionsMeta' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamRunnerKitDefinitionsMeta? KitDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunnerKitMapping: 'PamLisenceRunnerKitGuidMappingAsset' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamLisenceRunnerKitGuidMappingAsset? RunnerKitMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
