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
	/// InvestigateEndConditions, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IInvestigateEndConditions
	{
		/// <remarks>
		/// EndOnAreaCleared: 'InvestigateEndOnAreaCleared' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { TimeSinceAreaCleared: 1.0, Enable: false } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IInvestigateEndOnAreaCleared EndOnAreaCleared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
