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
	/// AITeamCustomizationAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAITeamCustomizationAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// OverrideSoldiers: 'AITeamSoldiersOverride[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAITeamSoldiersOverride> OverrideSoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSoldiers: 'CustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICustomizationAsset?> DefaultSoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
