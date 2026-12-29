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
	/// GameModeSettingOverrideCreationData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IGameModeSettingOverrideCreationData :
		IGameModeSettingOverride
	{
		/// <remarks>
		/// DefaultValues: 'GameModeSettingOverrideFieldValue[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGameModeSettingOverrideFieldValue> DefaultValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideTypeAsset: 'ClassInfoAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IClassInfoAsset? OverrideTypeAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideType: 'TypeRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		TypeRef OverrideType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
