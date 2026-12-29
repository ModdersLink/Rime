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
	/// IncomTeamData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomTeamData :
		ITeamData
	{
		/// <remarks>
		/// StarshipKits: 'StarshipKitAsset[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStarshipKitAsset?> StarshipKits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PilotKits: 'PilotKitAsset[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IPilotKitAsset?> PilotKits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlairCustomizationAsset: 'FlairCustomizationAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFlairCustomizationAsset? FlairCustomizationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPresetsPerShip: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 2 in Incom.<br/>
		/// </remarks>
		uint DefaultPresetsPerShip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
