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
	/// AISoundPropertyMapping, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAISoundPropertyMapping
	{
		/// <remarks>
		/// Properties: 'AISoundProperties' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { TeamFilter: 0, SoundPOIType: 7, Radius: 10.0, Priority: 5 } in Glacier, { TeamFilter: 0, Radius: 10.0, Priority: 5 } in Kingston.<br/>
		/// </remarks>
		IAISoundProperties Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundType: 'AISoundType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		AISoundType SoundType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
