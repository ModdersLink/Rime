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
	/// UIDataKeysSettings, declared in Casablanca, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, PVZGW2.<br/>
	/// Default of SystemSettings.Name: "UIDataKeys" in PVZGW2.<br/>
	/// </remarks>
	public interface IUIDataKeysSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Bundles: 'UIBundlesAsset' in Casablanca, PVZGW2.<br/>
		/// Flags: none in Casablanca, PVZGW2.<br/>
		/// </remarks>
		IUIBundlesAsset? Bundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
