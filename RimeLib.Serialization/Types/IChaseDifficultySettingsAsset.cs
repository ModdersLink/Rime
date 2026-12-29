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
	/// ChaseDifficultySettingsAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IChaseDifficultySettingsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DifficultySettings: 'ChaseDifficultySettings[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IChaseDifficultySettings> DifficultySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
