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
	/// BTreeResultMapping, declared in FC25, FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBTreeResultMapping
	{
		/// <remarks>
		/// NodeId: 'UInt16' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		ushort NodeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Result: 'UInt8' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		byte Result
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
