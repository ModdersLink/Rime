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
	/// AIGotoPlaceOrderEntityData, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAIGotoPlaceOrderEntityData :
		IAIOrderEntityBaseData
	{
		/// <summary>
		/// The type of AIGotoPlaceOrderEntityData.MoveSettingsAlerted, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIMoveSettings?: 'AIMoveSettings' from Casablanca.<br/>
		/// IMoveSettings?: 'MoveSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union MoveSettingsAlertedUnion(IAIMoveSettings?, IMoveSettings?);

		/// <summary>
		/// The type of AIGotoPlaceOrderEntityData.MoveSettingsNotAlerted, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIMoveSettings?: 'AIMoveSettings' from Casablanca.<br/>
		/// IMoveSettings?: 'MoveSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union MoveSettingsNotAlertedUnion(IAIMoveSettings?, IMoveSettings?);

		/// <remarks>
		/// MaxDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoToPosition: 'LinearTransform' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ILinearTransform GoToPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.1 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChangeOfDestinationDistanceTolerance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float ChangeOfDestinationDistanceTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSettingsAlerted: 'AIMoveSettings' in Casablanca, 'MoveSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		MoveSettingsAlertedUnion MoveSettingsAlerted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSettingsNotAlerted: 'AIMoveSettings' in Casablanca, 'MoveSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		MoveSettingsNotAlertedUnion MoveSettingsNotAlerted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizeDestination: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool RandomizeDestination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
