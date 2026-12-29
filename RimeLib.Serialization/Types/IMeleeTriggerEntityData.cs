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
	/// MeleeTriggerEntityData, declared in Casablanca, Havana, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IMeleeTriggerEntityData :
		IEntityData
	{
		/// <remarks>
		/// MeleeType: 'AntEnumeration' in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IAntEnumeration? MeleeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectTransform: 'LinearTransform' in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ILinearTransform ConnectTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeEnabled: 'Boolean' in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool MeleeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
