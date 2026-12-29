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
	/// RaceVehicleInteractionPointsData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleInteractionPointsData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// InteractionPointDescriptions: 'InteractionPointDescription[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IInteractionPointDescription> InteractionPointDescriptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
