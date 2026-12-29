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
	/// SubInfo, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25.<br/>
	/// </remarks>
	public interface ISubInfo
	{
		/// <remarks>
		/// ClockTime: 'HalfTypeAndSecsData' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { HalfType: 0, Seconds: 0 } in FC25.<br/>
		/// </remarks>
		IHalfTypeAndSecsData ClockTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSide: 'TeamSide' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: -1 in FC25.<br/>
		/// </remarks>
		TeamSide TeamSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubOnDbId: 'DatabaseId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Id: 0 } in FC25.<br/>
		/// </remarks>
		IDatabaseId SubOnDbId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubOffDbId: 'DatabaseId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Id: 0 } in FC25.<br/>
		/// </remarks>
		IDatabaseId SubOffDbId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Silent: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool Silent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
