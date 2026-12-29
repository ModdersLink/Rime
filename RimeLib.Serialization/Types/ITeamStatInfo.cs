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
	/// TeamStatInfo, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25.<br/>
	/// </remarks>
	public interface ITeamStatInfo
	{
		/// <remarks>
		/// CaptainDbId: 'OptionalDatabaseId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Value: { Id: 0 }, Engaged: false } in FC25.<br/>
		/// </remarks>
		IOptionalDatabaseId CaptainDbId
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
		/// PossessionPercentage: 'UInt32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		uint PossessionPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
