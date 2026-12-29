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
	/// DiceUIFlowNodeReference, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIFlowNodeReference
	{
		/// <remarks>
		/// SubGraphPath: 'Guid[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<Guid> SubGraphPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeGuid: 'Guid' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Glacier, Kingston.<br/>
		/// </remarks>
		Guid NodeGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
