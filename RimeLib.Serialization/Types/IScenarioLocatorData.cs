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
	/// ScenarioLocatorData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IScenarioLocatorData :
		ISpatialEntityData
	{
		/// <remarks>
		/// locatorType: 'EnvironmentLocatorType' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { AntAsset: { AssetRef: null }, Value: -1 } in Madden25, Madden26.<br/>
		/// </remarks>
		IEnvironmentLocatorType locatorType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocatorParamsAssetType: 'AntRef' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { AssetRef: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IAntRef LocatorParamsAssetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
