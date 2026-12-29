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
	/// AlertnessData, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IAlertnessData
	{
		/// <remarks>
		/// AlertTransitionData: 'AlertTransitionsAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAlertTransitionsAsset? AlertTransitionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAlertnessStates: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableAlertnessStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAlertBySuppression: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool EnableAlertBySuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
