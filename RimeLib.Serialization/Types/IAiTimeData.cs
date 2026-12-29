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
	/// AiTimeData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IAiTimeData
	{
		/// <summary>
		/// The type of AiTimeData.Ticks, which differs between games.
		/// </summary>
		/// <remarks>
		/// ulong: 'UInt64' from FC25.<br/>
		/// long: 'Int64' from FC26.<br/>
		/// </remarks>
		public union TicksUnion(ulong, long);

		/// <remarks>
		/// Ticks: 'UInt64' in FC25, 'Int64' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1 in FC26.<br/>
		/// </remarks>
		TicksUnion Ticks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
