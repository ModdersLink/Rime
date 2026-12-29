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
	/// StarshipMouseSteeringInputConfigs, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipMouseSteeringInputConfigs :
		IDataContainer
	{
		/// <remarks>
		/// MouseSteeringScreenAreaInputLayers: 'StarshipMouseSteeringScreenInputLayer[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStarshipMouseSteeringScreenInputLayer?> MouseSteeringScreenAreaInputLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSteeringScreenAreaDampingCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? MouseSteeringScreenAreaDampingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSteeringCircleAreaInput: 'StarshipMouseSteeringInput' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMouseSteeringInput? MouseSteeringCircleAreaInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSteeringCircleAreaDampingCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? MouseSteeringCircleAreaDampingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
