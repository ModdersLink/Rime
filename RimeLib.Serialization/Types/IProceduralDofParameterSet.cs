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
	/// ProceduralDofParameterSet, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IProceduralDofParameterSet
	{
		/// <remarks>
		/// Distance: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofParameters: 'DofParameters' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// Default: { FocusDistance: 2.0, Filter: 4, DofMaxBlur: 1.5, DofNearEnd: 2.0, DofNearStart: 1.0, DofFarStart: 1.0, DofFarEnd: 30.0, Aperture: null } in Contact, DAI.<br/>
		/// </remarks>
		IDofParameters DofParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
