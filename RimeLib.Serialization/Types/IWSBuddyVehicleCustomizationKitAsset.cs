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
	/// WSBuddyVehicleCustomizationKitAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSBuddyVehicleCustomizationKitAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Gameplay: 'WSVehicleCustomizationGameplayAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSVehicleCustomizationGameplayAsset? Gameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'VehicleBlueprint' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IVehicleBlueprint? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
