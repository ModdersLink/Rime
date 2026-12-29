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
	/// PathFindingMaterialData, declared in Casablanca, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IPathFindingMaterialData
	{
		/// <remarks>
		/// Name: 'CString' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: "" in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'PathFindingModifiers' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Pamplona, Tunguska.<br/>
		/// Default: { PenaltyMultiplier: 1.0, AreaUsageFlags: 0 } in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IPathFindingModifiers Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
